import os
import re
import cv2
import numpy as np

try:
    import pytesseract
    _HAS_TESSERACT = True
except Exception:
    pytesseract = None
    _HAS_TESSERACT = False

try:
    import easyocr
    _HAS_EASYOCR = True
except Exception:
    easyocr = None
    _HAS_EASYOCR = False

try:
    from fast_alpr import ALPR as _FastALPR
    _HAS_FASTALPR = True
except Exception:
    _FastALPR = None
    _HAS_FASTALPR = False

from detectors.plate_detector import EgyptianPlateDetector, enhance_for_ocr


ARABIC_TO_LATIN = str.maketrans("٠١٢٣٤٥٦٧٨٩", "0123456789")
ARABIC_LETTERS = set("أابتثجحخدذرزسشصضطظعغفقكلمنهوىيءئؤة")
LATIN_LETTERS = set("ABCDEFGHIJKLMNOPQRSTUVWXYZ")


class PlateRecognizer:
    def __init__(self, tessdata_dir=None, tesseract_cmd=None):
        self.detector = EgyptianPlateDetector()
        self.tessdata_dir = tessdata_dir
        self.tesseract_cmd = tesseract_cmd
        self._configure_tesseract()
        self.easyocr_reader = None
        self.alpr = None
        self.stats = {
            "fastalpr_calls": 0,
            "fastalpr_non_empty": 0,
            "fastalpr_accepted": 0,
            "easyocr_calls": 0,
            "easyocr_non_empty": 0,
            "easyocr_accepted": 0,
            "tesseract_calls": 0,
            "tesseract_non_empty": 0,
            "tesseract_accepted": 0,
        }

    def _configure_tesseract(self):
        if not _HAS_TESSERACT:
            return
        cmd = self.tesseract_cmd
        if not cmd:
            candidates = [
                r"C:\Program Files\Tesseract-OCR\tesseract.exe",
                r"C:\Program Files (x86)\Tesseract-OCR\tesseract.exe",
            ]
            for c in candidates:
                if os.path.exists(c):
                    cmd = c
                    break
        if cmd:
            pytesseract.pytesseract.tesseract_cmd = cmd

    def detect(self, image_bgr):
        return self.detector.detect_plates(image_bgr)

    def _ocr_image(self, img, lang="ara+eng", psm=6, whitelist=None):
        if not _HAS_TESSERACT:
            return "", 0.0
        config_parts = [f"--psm {psm}"]
        if self.tessdata_dir and os.path.isdir(self.tessdata_dir):
            # Use forward slashes and no quotes — Tesseract on Windows fails
            # with quoted backslash paths.
            tdir = self.tessdata_dir.replace("\\", "/")
            config_parts.append(f"--tessdata-dir {tdir}")
        if whitelist:
            config_parts.append(f"-c tessedit_char_whitelist={whitelist}")
        config = " ".join(config_parts)
        try:
            data = pytesseract.image_to_data(img, lang=lang, config=config, output_type=pytesseract.Output.DICT)
        except Exception:
            try:
                text = pytesseract.image_to_string(img, lang=lang, config=config)
                return text.strip(), 0.0
            except Exception:
                return "", 0.0
        texts = []
        confs = []
        for t, c in zip(data.get("text", []), data.get("conf", [])):
            t = (t or "").strip()
            if not t:
                continue
            try:
                cf = float(c)
            except Exception:
                cf = -1
            if cf >= 0:
                texts.append(t)
                confs.append(cf)
        text = " ".join(texts).strip()
        conf = float(np.mean(confs)) if confs else 0.0
        return text, conf

    def _easyocr_read(self, img):
        if not _HAS_EASYOCR:
            return "", 0.0
        if self.easyocr_reader is None:
            self.easyocr_reader = easyocr.Reader(["en", "ar"], gpu=False, verbose=False)
        try:
            rgb = cv2.cvtColor(img, cv2.COLOR_BGR2RGB) if img is not None and img.ndim == 3 else img
            results = self.easyocr_reader.readtext(rgb, detail=1, paragraph=False)
            texts = [r[1] for r in results if r[1] and len(r[1].strip()) > 0]
            text = " ".join(texts).strip()
            if text:
                return text, 50.0
        except Exception:
            return "", 0.0
        return "", 0.0

    def _fastalpr_read(self, img):
        if not _HAS_FASTALPR:
            return "", 0.0
        if self.alpr is None:
            self.alpr = _FastALPR(
                detector_model="yolo-v9-t-384-license-plate-end2end",
                ocr_model="cct-xs-v2-global-model",
            )
        try:
            res = self.alpr.predict(img)
            best_text = ""
            best_conf = 0.0
            for r in res or []:
                ocr = getattr(r, "ocr", None)
                if ocr is None:
                    continue
                t = self._normalize(ocr.text)
                if t:
                    best_text = t
                    conf = ocr.confidence
                    if isinstance(conf, list):
                        best_conf = float(np.mean(conf))
                    else:
                        best_conf = float(conf)
                    break
            if best_text:
                print(f"[DIAG] FastALPR read: text={best_text!r} conf={best_conf}")
            return best_text, best_conf
        except Exception:
            return "", 0.0

    def _normalize(self, text):
        if not text:
            return ""
        text = text.translate(ARABIC_TO_LATIN)
        text = text.replace("|", " ").replace("\n", " ")
        text = re.sub(r"\s+", " ", text).strip()
        # Keep Arabic letters, latin letters, digits, space, dash
        cleaned = []
        for ch in text:
            if ch.isdigit() or ch in ARABIC_LETTERS or ch.upper() in LATIN_LETTERS or ch in " -":
                cleaned.append(ch.upper() if ch.upper() in LATIN_LETTERS else ch)
        return re.sub(r"\s+", " ", "".join(cleaned)).strip()

    def _score_text(self, text):
        if not text:
            return -1.0
        t = self._normalize(text)
        if not t:
            return -1.0
        digits = sum(ch.isdigit() for ch in t)
        ar_letters = sum(ch in ARABIC_LETTERS for ch in t)
        en_letters = sum(ch.upper() in LATIN_LETTERS for ch in t)
        letters = ar_letters + en_letters
        total = max(len(t.replace(" ", "")), 1)
        score = 0.0
        score += min(digits, 6) * 1.5
        score += min(letters, 4) * 1.2
        if 2 <= digits <= 6:
            score += 2.0
        if 1 <= letters <= 4:
            score += 1.5
        if digits == 0 and letters == 0:
            score -= 5
        # Penalize garbage-heavy strings
        ratio = (digits + letters) / total
        score += ratio * 2.0
        return score

    def _split_two_lines(self, img_bin):
        # img_bin: white background, dark text expected or vice versa
        if img_bin is None or img_bin.size == 0:
            return [img_bin]
        h, w = img_bin.shape[:2]
        if h < 30 or w < 30:
            return [img_bin]
        # Ensure dark text on white
        if np.mean(img_bin) < 127:
            inv = img_bin
        else:
            inv = 255 - img_bin
        arr = inv
        if arr.ndim == 3:
            arr = cv2.cvtColor(arr, cv2.COLOR_BGR2GRAY)
        proj = np.sum(arr > 0, axis=1).astype(np.float32)
        if proj.max() <= 0:
            return [img_bin]
        # Smooth
        k = max(3, h // 20)
        kernel = np.ones(k, dtype=np.float32) / k
        smooth = np.convolve(proj, kernel, mode="same")
        # Look for valley in middle band
        y1 = int(h * 0.25)
        y2 = int(h * 0.75)
        if y2 <= y1 + 2:
            return [img_bin]
        band = smooth[y1:y2]
        min_idx = int(np.argmin(band)) + y1
        min_val = smooth[min_idx]
        peak = smooth.max()
        if peak > 0 and min_val < peak * 0.35 and h / max(w, 1) > 0.35:
            split = min_idx
            top = img_bin[: max(1, split), :]
            bot = img_bin[min(h - 1, split):, :]
            if top.shape[0] >= 10 and bot.shape[0] >= 10:
                return [top, bot]
        return [img_bin]

    def _prep_variants(self, crop_bgr, plate_variant=None):
        if crop_bgr is None or crop_bgr.size == 0:
            return []
        if plate_variant is not None and plate_variant in ("original", "enhanced", "clean", "otsu", "sharp", "gray"):
            src = crop_bgr
            if plate_variant == "enhanced":
                src = enhance_for_ocr(crop_bgr)
            elif plate_variant == "gray":
                src = cv2.cvtColor(crop_bgr, cv2.COLOR_BGR2GRAY)
            elif plate_variant == "clean" or plate_variant == "otsu" or plate_variant == "sharp":
                gray = cv2.cvtColor(crop_bgr, cv2.COLOR_BGR2GRAY)
                clahe = cv2.createCLAHE(clipLimit=2.5, tileGridSize=(8, 8))
                g2 = clahe.apply(gray)
                blur = cv2.GaussianBlur(g2, (0, 0), 1.2)
                g3 = cv2.addWeighted(g2, 1.7, blur, -0.7, 1)
                if plate_variant == "clean":
                    _, otsu = cv2.threshold(g3, 0, 255, cv2.THRESH_BINARY | cv2.THRESH_OTSU)
                    src = otsu.astype(np.uint8)
                elif plate_variant == "otsu":
                    src = cv2.threshold(g3, 0, 255, cv2.THRESH_BINARY | cv2.THRESH_OTSU)[1].astype(np.uint8)
                else:
                    src = g3
            return [src]
        enhanced = enhance_for_ocr(crop_bgr)
        gray = cv2.cvtColor(crop_bgr, cv2.COLOR_BGR2GRAY)
        clahe = cv2.createCLAHE(clipLimit=2.5, tileGridSize=(8, 8))
        g2 = clahe.apply(gray)
        blur = cv2.GaussianBlur(g2, (0, 0), 1.2)
        sharp = cv2.addWeighted(g2, 1.7, blur, -0.7, 0)
        _, otsu = cv2.threshold(sharp, 0, 255, cv2.THRESH_BINARY | cv2.THRESH_OTSU)
        # clean binary: Otsu on enhanced -> black text on white
        _, otsu2 = cv2.threshold(enhanced, 0, 255, cv2.THRESH_BINARY | cv2.THRESH_OTSU)
        clean = otsu2 if otsu2 is not None else otsu
        clean = clean.astype(np.uint8)
        # upscale clean variant to a comfortable min width (~1000px)
        ch, cw = clean.shape[:2]
        if cw < 1000:
            new_w = 1000
            new_h = max(1, int(ch * (new_w / max(cw, 1))))
            clean = cv2.resize(clean, (new_w, new_h), interpolation=cv2.INTER_CUBIC)
        variants = [enhanced, clean, otsu, 255 - otsu, sharp]
        uniq = []
        seen = set()
        for v in variants:
            if v is None or v.size == 0:
                continue
            ih, iw = v.shape[:2]
            scale = 2 if max(ih, iw) < 180 else 1
            if scale != 1:
                v = cv2.resize(v, (iw * scale, ih * scale), interpolation=cv2.INTER_CUBIC)
            key = (v.shape[0], v.shape[1], int(v.mean() // 10))
            if key in seen:
                continue
            seen.add(key)
            uniq.append(v)
        return uniq

    def _plate_quality(self, img):
        if img is None or img.size == 0:
            return -1.0
        gray = cv2.cvtColor(img, cv2.COLOR_BGR2GRAY) if img.ndim == 3 else img
        h, w = gray.shape[:2]
        sharpness = float(cv2.Laplacian(gray, cv2.CV_64F).var())
        norm_sharp = min(1.0, sharpness / 200.0)
        size_norm = min(1.0, w / 800.0) * min(1.0, h / 400.0)
        ar = w / float(max(h, 1))
        ar_ok = 1.0 if (0.15 <= ar <= 8.0) else 0.0
        return float(norm_sharp * 0.4 + size_norm * 0.2 + ar_ok * 0.4)

    def recognize(self, image_bgr, rect=None, plate_variant=None):
        if image_bgr is None or image_bgr.size == 0:
            return {"text": "", "confidence": 0.0, "rect": None, "score": -1.0, "source": None}

        rects = [rect] if rect is not None else self.detector.detect_plates(image_bgr)
        if not rects:
            # fallback: try whole image
            rects = [(0, 0, image_bgr.shape[1], image_bgr.shape[0])]

        best = {"text": "", "confidence": 0.0, "rect": None, "score": -1.0, "source": None}
        best_source_rank = -1
        for r in rects[:5]:
            crop = self.detector.crop_and_rectify(image_bgr, r)
            # FastALPR is the primary recognizer; EasyOCR and Tesseract are fallbacks.
            if _HAS_FASTALPR:
                self.stats["fastalpr_calls"] += 1
                fa_text, fa_conf = self._fastalpr_read(crop)
                fa_tn = self._normalize(fa_text)
                if fa_tn:
                    self.stats["fastalpr_non_empty"] += 1
                    self.stats["fastalpr_accepted"] += 1
                    blended = self._score_text(fa_tn) + (fa_conf / 100.0)
                    if 3 > best_source_rank and blended > best["score"]:
                        best = {"text": fa_tn, "confidence": float(fa_conf), "rect": r, "score": blended, "source": "fastalpr"}
                        best_source_rank = 3
                    print(f"[DIAG] FastALPR accepted: tn={fa_tn!r} score={blended}")
                    continue
            # EasyOCR is the secondary recognizer; Tesseract remains fallback.
            if _HAS_EASYOCR:
                self.stats["easyocr_calls"] += 1
                eo_text, eo_conf = self._easyocr_read(crop)
                eo_tn = self._normalize(eo_text)
                if eo_tn:
                    self.stats["easyocr_non_empty"] += 1
                    blended = self._score_text(eo_tn) + (eo_conf / 100.0)
                    if 2 > best_source_rank and blended > best["score"]:
                        best = {"text": eo_tn, "confidence": float(eo_conf), "rect": r, "score": blended, "source": "easyocr"}
                        best_source_rank = 2
                    self.stats["easyocr_accepted"] += 1
                    continue
            self.stats["tesseract_calls"] += 1
            candidates_text = []
            confs = []
            variants = self._prep_variants(crop, plate_variant=plate_variant)
            for var in variants:
                print(f"[DIAG] Tesseract variant: shape={var.shape[1]}x{var.shape[0]} mean={float(var.mean())}")
                line_imgs = self._split_two_lines(var)
                cand_texts = []
                cand_confs = []
                # full
                for lang, psm, wl in [
                    ("ara+eng", 6, None),
                    ("ara+eng", 7, None),
                    ("eng", 7, "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"),
                    ("ara", 7, None),
                ]:
                    t, c = self._ocr_image(var, lang=lang, psm=psm, whitelist=wl)
                    tn = self._normalize(t)
                    if tn:
                        cand_texts.append(tn)
                        cand_confs.append(c)
                        self.stats["tesseract_non_empty"] += 1
                # split lines
                if len(line_imgs) == 2:
                    parts = []
                    part_confs = []
                    for li in line_imgs:
                        best_line = ""
                        best_line_s = -1
                        best_line_c = 0
                        for lang, psm, wl in [
                            ("ara+eng", 7, None),
                            ("eng", 7, "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"),
                            ("ara", 7, None),
                        ]:
                            t, c = self._ocr_image(li, lang=lang, psm=psm, whitelist=wl)
                            tn = self._normalize(t)
                            s = self._score_text(tn)
                            if s > best_line_s:
                                best_line_s = s
                                best_line = tn
                                best_line_c = c
                        if best_line:
                            parts.append(best_line)
                            part_confs.append(best_line_c)
                    if parts:
                        joined = " ".join(parts)
                        cand_texts.append(joined)
                        cand_confs.append(float(np.mean(part_confs)) if part_confs else 0.0)
                for txt, cf in zip(cand_texts, cand_confs + [0.0] * max(0, len(cand_texts) - len(cand_confs))):
                    s = self._score_text(txt)
                    # blend confidence
                    blended = s + (cf / 100.0)
                    print(f"[DIAG] Tesseract cand: txt={txt!r} conf={cf} score={s} blended={blended} accepted={blended > best['score'] and 1 > best_source_rank}")
                    if blended > best["score"] and 1 > best_source_rank:
                        best = {"text": self._normalize(txt), "confidence": float(cf), "rect": r, "score": blended, "source": "tesseract"}
                        self.stats["tesseract_accepted"] += 1
                        break

        print(f"[DIAG] recognize final: text={best['text']!r} conf={best['confidence']} score={best['score']} source={best.get('source')}")
        return {"text": best["text"], "confidence": best["confidence"], "rect": best["rect"], "score": best.get("score", -1.0), "source": best.get("source")}

    def recognize_from_crop(self, crop_bgr):
        h, w = crop_bgr.shape[:2]
        return self.recognize(crop_bgr, rect=(0, 0, w, h))
