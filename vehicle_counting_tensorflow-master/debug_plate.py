import os, sys, cv2, numpy as np
ROOT = os.path.dirname(os.path.abspath(__file__))
if ROOT not in sys.path:
    sys.path.insert(0, ROOT)

from detectors.plate_detector import EgyptianPlateDetector, detect_and_enhance_license_plate, enhance_for_ocr
from recognizers.plate_recognizer import PlateRecognizer

crop_path = os.path.join(ROOT, 'detected_vehicles_v2', 'vehicle_32_68.jpg')
img = cv2.imread(crop_path)
print('crop', crop_path, img.shape if img is not None else None)
if img is None:
    sys.exit(1)

det = EgyptianPlateDetector()
rects = det.detect_plates(img)
print('rects', rects)

rec = PlateRecognizer(tessdata_dir=os.path.join(ROOT, 'models', 'tessdata'))
# try full crop
r = rec.recognize(img)
print('full', r.get('text'), r.get('confidence'), r.get('rect'))

# try each rect
for i, rect in enumerate(rects[:5]):
    c = det.crop_and_rectify(img, rect)
    e = enhance_for_ocr(c)
    cv2.imwrite(os.path.join(ROOT, f'debug_rect_{i}.png'), c)
    cv2.imwrite(os.path.join(ROOT, f'debug_rect_{i}_enh.png'), e)
    rr = rec.recognize(img, rect=rect)
    print('rect', i, rect, '->', rr.get('text'), rr.get('confidence'))

# try upscaled full crop
h,w = img.shape[:2]
up = cv2.resize(img, (w*2, h*2), interpolation=cv2.INTER_CUBIC)
r2 = rec.recognize(up)
print('upscaled full', r2.get('text'), r2.get('confidence'))

# brute force: whole image as rect
h,w = img.shape[:2]
rr = rec.recognize(img, rect=(0,0,w,h))
print('whole rect', rr.get('text'), rr.get('confidence'))
