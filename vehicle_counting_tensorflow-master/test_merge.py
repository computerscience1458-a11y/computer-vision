import os
import sys
import cv2
import numpy as np

ROOT = os.path.dirname(os.path.abspath(__file__))
if ROOT not in sys.path:
    sys.path.insert(0, ROOT)

from detectors.vehicle_detector import VehicleDetector
from vehicle_detection_v2 import merge_overlapping_detections, iou

video = sys.argv[1] if len(sys.argv) > 1 else "video.MOV"
model = os.path.join(ROOT, "models", "yolo11n.pt")
cap = cv2.VideoCapture(video)
detector = VehicleDetector(model_path=model, conf_threshold=0.35)

frames_wanted = {40, 80, 160, 400}
frame_idx = 0
while True:
    ret, frame = cap.read()
    if not ret:
        break
    frame_idx += 1
    if frame_idx not in frames_wanted:
        continue
    h, w = frame.shape[:2]
    scale = 960 / float(w)
    proc = cv2.resize(frame, (960, max(32, int(h * scale))), interpolation=cv2.INTER_AREA)
    raw = detector.detect(proc)
    inv = 1.0 / scale
    for d in raw:
        x1, y1, x2, y2 = d["bbox"]
        d["bbox"] = [x1 * inv, y1 * inv, x2 * inv, y2 * inv]

    merged = merge_overlapping_detections(raw, iou_threshold=0.3)
    print(f"FRAME {frame_idx}: raw={len(raw)} merged={len(merged)} (reduction: {len(raw)-len(merged)})")
    for i, d in enumerate(merged):
        x1, y1, x2, y2 = d["bbox"]
        print(f"  merged[{i}] cls={d.get('class_id')} {d.get('label'):10s} conf={d.get('confidence'):.2f} "
              f"bbox=({x1:5.0f},{y1:5.0f},{x2:5.0f},{y2:5.0f})")

cap.release()
print("DONE")