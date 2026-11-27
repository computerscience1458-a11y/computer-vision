import cv2, os, sys
ROOT = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, ROOT)
from detectors.vehicle_detector import VehicleDetector
from detectors.plate_detector import EgyptianPlateDetector
from recognizers.plate_recognizer import PlateRecognizer
from classifiers.vehicle_classifier import VehicleClassifier

cap = cv2.VideoCapture(os.path.join(ROOT,'video.MOV'))
det = VehicleDetector(model_path=os.path.join(ROOT,'models/yolo11n.pt'), conf_threshold=0.25)
pd = EgyptianPlateDetector()
pr = PlateRecognizer(tessdata_dir=os.path.join(ROOT,'models/tessdata'))
cl = VehicleClassifier()

for fi in range(1, 120):
    ret, frame = cap.read()
    if not ret: break
    if fi % 10 != 0 and fi not in (60,68,70,80,90,100): continue
    dets = det.detect(frame)
    for d in dets:
        x1,y1,x2,y2 = [int(v) for v in d['bbox']]
        crop = frame[max(0,y1):max(0,y2), max(0,x1):max(0,x2)]
        if crop.size == 0: continue
        attrs = cl.classify(crop)
        rects = pd.detect_plates(crop)
        best = {'text':'','confidence':0}
        for r in rects[:3]:
            rr = pr.recognize(crop, rect=r)
            if rr.get('confidence',0) > best.get('confidence',0) or (rr.get('text') and not best.get('text')):
                best = rr
        if not best.get('text'):
            rr = pr.recognize(crop)
            if rr.get('text'): best = rr
        print(f'f{fi} {d["label"]} {d["confidence"]:.2f} bbox={d["bbox"]} color={attrs["color"]} type={attrs["vehicle_type"]} rects={len(rects)} plate={best.get("text")!r} pc={best.get("confidence")}')
        if best.get('text') or fi in (68,70):
            cv2.imwrite(os.path.join(ROOT,f'debug_mov_f{fi}_{x1}.jpg'), crop)
cap.release()
