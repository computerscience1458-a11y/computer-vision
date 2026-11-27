import os, sys, cv2, numpy as np
ROOT = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ROOT)
from detectors.vehicle_detector import VehicleDetector
from vehicle_detection_v2 import merge_overlapping_detections

video = "video.MOV"
model = os.path.join(ROOT, "models", "yolo11n.pt")
cap = cv2.VideoCapture(video)
detector = VehicleDetector(model_path=model, conf_threshold=0.35)

fps = cap.get(cv2.CAP_PROP_FPS) or 30
height = cap.get(cv2.CAP_PROP_FRAME_HEIGHT)
roi_y = int(height * 0.6)
print(f"Video size: {cap.get(cv2.CAP_PROP_FRAME_WIDTH)}x{height} @ {fps:.1f}fps")
print(f"Default ROI line Y: {roi_y} ({roi_y/height*100:.1f}% of height)")
print()

frame_idx = 0
crossed_count = 0
plate_detected_frames = 0
total_dets = 0
total_merged = 0

from detectors.plate_detector import EgyptianPlateDetector
plate_det = EgyptianPlateDetector()

while True:
    ret, frame = cap.read()
    if not ret:
        break
    frame_idx += 1
    if frame_idx > 50:
        break

    h, w = frame.shape[:2]
    scale_w = 960.0 / w
    proc = cv2.resize(frame, (960, max(32, int(h * scale_w))), interpolation=cv2.INTER_AREA)
    detections = detector.detect(proc)
    inv = 1.0 / scale_w
    for d in detections:
        x1, y1, x2, y2 = d["bbox"]
        d["bbox"] = [x1 * inv, y1 * inv, x2 * inv, y2 * inv]

    merged = merge_overlapping_detections(detections, iou_threshold=0.3)
    total_dets += len(detections)
    total_merged += len(merged)

    # check ROI crossing
    crossed_now = 0
    for d in merged:
        x1, y1, x2, y2 = d["bbox"]
        cy = (y1 + y2) / 2.0
        # check if centroid crossed roi_y (approximation)
        if y1 < roi_y <= y2 or y2 > roi_y >= y1:
            crossed_now += 1
            crossed_count += 1

    # check plate detection on largest merged detection
    plate_rects = 0
    if merged:
        best = max(merged, key=lambda d: d.get("confidence", 0.0))
        x1, y1, x2, y2 = [int(v) for v in best["bbox"]]
        x1, y1 = max(0, x1), max(0, y1)
        x2, y2 = min(w - 1, x2), min(h - 1, y2)
        crop = proc[y1:y2, x1:x2]
        if crop.size > 0:
            rects = plate_det.detect_plates(crop)
            if rects:
                plate_rects = len(rects)
                plate_detected_frames += 1

    print(f"Frame {frame_idx:3d} | raw={len(detections):2d} | merged={len(merged):2d} | "
          f"crossed={crossed_now} | plate_rects={plate_rects}")

cap.release()
print()
print(f"Summary over {frame_idx} frames:")
print(f"  Total raw detections: {total_dets}")
print(f"  Total merged: {total_merged}")
print(f"  Frames with ROI crossing: {crossed_count}")
print(f"  Frames with plate rects: {plate_detected_frames}")