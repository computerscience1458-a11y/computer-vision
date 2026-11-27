import os
import sys
import cv2
import numpy as np

ROOT = os.path.dirname(os.path.abspath(__file__))
if ROOT not in sys.path:
    sys.path.insert(0, ROOT)

from detectors.vehicle_detector import VehicleDetector
from vehicle_detection_v2 import iou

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
    dets = detector.detect(proc)
    inv = 1.0 / scale
    for d in dets:
        x1, y1, x2, y2 = d["bbox"]
        d["bbox"] = [x1 * inv, y1 * inv, x2 * inv, y2 * inv]

    print(f"\n===== FRAME {frame_idx} : {len(dets)} raw detections =====")
    for i, d in enumerate(dets):
        x1, y1, x2, y2 = d["bbox"]
        area = max(1, (x2 - x1) * (y2 - y1))
        print(f"  [{i}] cls={d.get('class_id')} {d.get('label'):10s} conf={d.get('confidence'):.2f} "
              f"bbox=({x1:5.0f},{y1:5.0f},{x2:5.0f},{y2:5.0f}) area={area}")

    print("  pairwise IoU:")
    for i in range(len(dets)):
        for j in range(i + 1, len(dets)):
            v = iou(dets[i]["bbox"], dets[j]["bbox"])
            if v > 0.05:
                same = dets[i].get("class_id") == dets[j].get("class_id")
                print(f"    ({i},{j}) IoU={v:.3f} same_class={same} "
                      f"{dets[i].get('label')} vs {dets[j].get('label')}")

    # containment analysis
    print("  containment (inter/min(area)):")
    for i in range(len(dets)):
        for j in range(i + 1, len(dets)):
            a = dets[i]["bbox"]; b = dets[j]["bbox"]
            ix1, iy1 = max(a[0], b[0]), max(a[1], b[1])
            ix2, iy2 = min(a[2], b[2]), min(a[3], b[3])
            iw, ih = max(0, ix2 - ix1), max(0, iy2 - iy1)
            inter = iw * ih
            aa = max(1, (a[2]-a[0])*(a[3]-a[1])); bb = max(1, (b[2]-b[0])*(b[3]-b[1]))
            r = inter / min(aa, bb)
            if r > 0.3:
                print(f"    ({i},{j}) containment={r:.3f} {dets[i].get('label')} vs {dets[j].get('label')}")

cap.release()
print("\nDONE")
