import cv2
import os
import sys
from collections import deque

ROOT = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ROOT)

from detectors.vehicle_detector import VehicleDetector
from detectors.plate_detector import EgyptianPlateDetector
from recognizers.plate_recognizer import PlateRecognizer
from classifiers.vehicle_classifier import VehicleClassifier

# Open video
video_path = os.path.join(ROOT, 'video.MOV')
cap = cv2.VideoCapture(video_path)

# Set to frame 68 (1-indexed, so seek to frame 67)
cap.set(cv2.CAP_PROP_POS_FRAMES, 67)

ret, frame = cap.read()
if not ret:
    print("Failed to read frame 68")
    sys.exit(1)

print(f"Frame 68 shape: {frame.shape}")

# Detect vehicles
detector = VehicleDetector(model_path=os.path.join(ROOT, 'models/yolo11n.pt'), conf_threshold=0.25)
dets = detector.detect(frame)

print(f"Number of detections: {len(dets)}")
for i, d in enumerate(dets):
    x1, y1, x2, y2 = [int(v) for v in d['bbox']]
    label = d.get('label', 'vehicle')
    conf = d.get('confidence', 0.0)
    print(f"  Detection {i}: label={label}, conf={conf:.2f}, bbox=({x1},{y1})-({x2},{y2})")
    print(f"    Size: w={x2-x1}, h={y2-y1}, aspect={ (x2-x1)/(y2-y1+0.001):.2f}")
    # Crop the vehicle
    crop = frame[max(0,y1):max(0,y2), max(0,x1):max(0,x2)]
    print(f"    Crop shape: {crop.shape}")

# Also check tracker if we have it from previous run
# Actually, let's just show the frame with boxes
cap.release()

# Save the frame with boxes for visual inspection
cap2 = cv2.VideoCapture(video_path)
cap2.set(cv2.CAP_PROP_POS_FRAMES, 67)
ret2, frame2 = cap2.read()
if ret2:
    for d in dets:
        x1, y1, x2, y2 = [int(v) for v in d['bbox']]
        cv2.rectangle(frame2, (x1, y1), (x2, y2), (0, 255, 0), 2)
        cv2.putText(frame2, f"#{i} {d.get('label', 'v')}", (x1, y1-10), 
                    cv2.FONT_HERSHEY_SIMPLEX, 0.5, (0,255,0), 2)
    
    # Save for visual inspection
    out_path = os.path.join(ROOT, 'frame68_boxes.jpg')
    cv2.imwrite(out_path, frame2)
    print(f"Saved frame with boxes to: {out_path}")

cap2.release()
PYEOF