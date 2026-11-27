import os
import sys
import cv2

ROOT = os.path.dirname(os.path.abspath(__file__))
if ROOT not in sys.path:
    sys.path.insert(0, ROOT)

from detectors.vehicle_detector import VehicleDetector
from vehicle_detection_v2 import merge_overlapping_detections

CLASS_COLORS = {
    1: (255, 0, 255),   # bicycle    - magenta
    2: (0, 200, 0),     # car        - green
    3: (0, 165, 255),   # motorcycle - orange
    5: (255, 128, 0),   # bus        - blue-ish
    7: (0, 0, 255),     # truck      - red
}


def put_text(img, text, x, y, color):
    font = cv2.FONT_HERSHEY_SIMPLEX
    scale = 0.6
    thickness = 1
    (tw, th), _ = cv2.getTextSize(text, font, scale, thickness)
    y = max(th + 6, y)
    cv2.rectangle(img, (x, y - th - 6), (x + tw + 4, y + 2), (0, 0, 0), -1)
    cv2.putText(img, text, (x + 2, y - 3), font, scale, color, thickness, cv2.LINE_AA)


def main():
    video = sys.argv[1] if len(sys.argv) > 1 else "video.MOV"
    model = sys.argv[2] if len(sys.argv) > 2 else os.path.join(ROOT, "models", "yolo11n.pt")
    outdir = os.path.join(ROOT, "diagnostics")
    os.makedirs(outdir, exist_ok=True)

    cap = cv2.VideoCapture(video)
    if not cap.isOpened():
        print(f"[ERR] cannot open {video}")
        return
    fps = cap.get(cv2.CAP_PROP_FPS) or 30.0
    detector = VehicleDetector(model_path=model, conf_threshold=0.35)

    save_every = 40
    max_frames = 1200
    resize_w = 960

    frame_idx = 0
    saved = 0
    while True:
        ret, frame = cap.read()
        if not ret:
            break
        frame_idx += 1
        if frame_idx > max_frames:
            break
        if frame_idx % save_every != 0:
            continue

        scale = 1.0
        proc = frame
        if frame.shape[1] > resize_w:
            scale = resize_w / float(frame.shape[1])
            new_h = max(32, int(frame.shape[0] * scale))
            proc = cv2.resize(frame, (resize_w, new_h), interpolation=cv2.INTER_AREA)

        raw = detector.detect(proc)
        if scale != 1.0:
            inv = 1.0 / scale
            for d in raw:
                x1, y1, x2, y2 = d["bbox"]
                d["bbox"] = [x1 * inv, y1 * inv, x2 * inv, y2 * inv]

        merged = merge_overlapping_detections(raw, iou_threshold=0.5)

        canvas = frame.copy()
        for d in merged:
            x1, y1, x2, y2 = [int(v) for v in d["bbox"]]
            cid = d.get("class_id", -1)
            col = CLASS_COLORS.get(cid, (200, 200, 200))
            cv2.rectangle(canvas, (x1, y1), (x2, y2), col, 2)
            txt = f"{d.get('label', 'vehicle')} c{cid} {float(d.get('confidence', 0.0)):.2f}"
            put_text(canvas, txt, x1, y1 - 4, col)

        counts = {}
        for d in merged:
            lab = d.get("label", "vehicle")
            counts[lab] = counts.get(lab, 0) + 1
        summary = " ".join(f"{k}:{v}" for k, v in sorted(counts.items()))
        header = f"frame {frame_idx} t={frame_idx/fps:.1f}s | raw={len(raw)} merged={len(merged)} | {summary}"
        put_text(canvas, header, 10, 30, (255, 255, 255))

        out_path = os.path.join(outdir, f"diag_{frame_idx:05d}.jpg")
        cv2.imwrite(out_path, canvas)
        saved += 1
        print(f"[DIAG] frame={frame_idx} raw={len(raw)} merged={len(merged)} -> {os.path.basename(out_path)}")

    cap.release()
    print(f"[DONE] saved {saved} diagnostic frames to {outdir}")


if __name__ == "__main__":
    main()
