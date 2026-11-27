import argparse
import json
import os
import time

import cv2

from recognizers.plate_recognizer import (
    PlateRecognizer,
    _HAS_EASYOCR,
    _HAS_FASTALPR,
    _HAS_TESSERACT,
)


def levenshtein(a, b):
    if not a:
        return len(b)
    if not b:
        return len(a)
    prev = list(range(len(b) + 1))
    for i, ca in enumerate(a, start=1):
        cur = [i]
        for j, cb in enumerate(b, start=1):
            cur.append(min(prev[j] + 1, cur[j - 1] + 1, prev[j - 1] + (ca != cb)))
        prev = cur
    return prev[-1]


def load_manifest(path):
    with open(path, "r", encoding="utf-8") as f:
        data = json.load(f)
    plates = data.get("plates") or data.get("items") or data.get("data") or []
    base = os.path.dirname(os.path.abspath(path))
    out = []
    for p in plates:
        img_path = p.get("image") or p.get("img") or p.get("path")
        if img_path and not os.path.isabs(img_path):
            img_path = os.path.join(base, img_path)
        expected = p.get("text") or p.get("expected") or p.get("gt") or ""
        out.append(
            {
                "id": p.get("id") or os.path.splitext(os.path.basename(img_path))[0],
                "image": img_path,
                "text": expected,
            }
        )
    return out


def run_engine(recognizer, engine, img):
    start = time.perf_counter()
    failed = False
    text = ""
    conf = 0.0
    if engine == "fastalpr":
        if not _HAS_FASTALPR:
            return "", 0.0, True, 0.0
        text, conf = recognizer._fastalpr_read(img)
    elif engine == "easyocr":
        if not _HAS_EASYOCR:
            return "", 0.0, True, 0.0
        text, conf = recognizer._easyocr_read(img)
    elif engine == "tesseract":
        if not _HAS_TESSERACT:
            return "", 0.0, True, 0.0
        variants = recognizer._prep_variants(img, plate_variant="original")
        var_img = variants[0] if variants else img
        text, conf = recognizer._ocr_image(var_img, lang="ara+eng", psm=7)
    elapsed = time.perf_counter() - start
    return (text or "").strip(), float(conf or 0.0), False, elapsed


def evaluate_engine(recognizer, engine, plates):
    n = len(plates)
    if n == 0:
        return {
            "engine": engine,
            "plates": 0,
            "exact_match": 0.0,
            "cer": 0.0,
            "non_empty_rate": 0.0,
            "avg_latency": 0.0,
            "failure_rate": 0.0,
        }

    exact_sum = 0.0
    cer_sum = 0.0
    non_empty_sum = 0.0
    latency_sum = 0.0
    failure_sum = 0

    for p in plates:
        img = cv2.imread(p["image"])
        text, conf, failed, elapsed = run_engine(recognizer, engine, img)
        norm_actual = recognizer._normalize(text)
        norm_expected = recognizer._normalize(p["text"])
        exact_sum += 1.0 if (not failed and norm_actual == norm_expected) else 0.0
        cer_sum += levenshtein(norm_actual, norm_expected) / max(len(norm_expected.replace(" ", "")) or 1, 1)
        non_empty_sum += 1.0 if norm_actual else 0.0
        latency_sum += elapsed
        if failed or not norm_actual:
            failure_sum += 1.0

    return {
        "engine": engine,
        "plates": n,
        "exact_match": exact_sum / n,
        "cer": cer_sum / n,
        "non_empty_rate": non_empty_sum / n,
        "avg_latency": latency_sum / n,
        "failure_rate": failure_sum / n,
    }


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--manifest", default="benchmark/plates/manifest.json")
    ap.add_argument("--limit", type=int, default=0)
    args = ap.parse_args()

    plates = load_manifest(args.manifest)
    if args.limit > 0:
        plates = plates[: args.limit]

    recognizer = PlateRecognizer()

    engines = []
    if _HAS_FASTALPR:
        engines.append("fastalpr")
    if _HAS_EASYOCR:
        engines.append("easyocr")
    if _HAS_TESSERACT:
        engines.append("tesseract")

    results = []
    for engine in engines:
        results.append(evaluate_engine(recognizer, engine, plates))

    lines = []
    for r in results:
        lines.append(
            "ENGINE={engine} plates={plates} exact_match={exact:.4f} cer={cer:.4f} non_empty_rate={ne:.4f} avg_latency={lat:.4f} failure_rate={fail:.4f}".format(
                engine=r["engine"],
                plates=r["plates"],
                exact=r["exact_match"],
                cer=r["cer"],
                ne=r["non_empty_rate"],
                lat=r["avg_latency"],
                fail=r["failure_rate"],
            )
        )
    print("\n".join(lines))


if __name__ == "__main__":
    main()
