# Vehicle Detection System - Upgrade Plan

## Current State & Environment Diagnosis (Why Testing the Old Script Fails Today)

1. **We Are in Plan Mode**: Source code files have not been modified yet because we are currently in Native Plan Mode. Once this plan is approved (`plan_exit`), implementation can begin.
2. **Old Script (`vehicle_detection_main.py`) Runtime Blockers**:
   - **Missing `pyodbc` & Remote DB Dependency**: Line 72 of `vehicle_detection_main.py` immediately executes `pyodbc.connect("Server=SQL5102.site4now.net;...")` at import time. `pyodbc` is not installed in the local Python 3.12 environment, and the remote host `SQL5102.site4now.net` is unreliable/unreachable. (Meanwhile, the local Graduation Project database `TheTrafficDataBase` runs locally on `localhost,1435` / `SQL2019`, as used by `TrafficWebsite` and the C# WinForms app).
   - **Protobuf 5.x Incompatibility**: Importing `utils.label_map_util` fails with `TypeError: Descriptors cannot be created directly` because `protos/string_int_label_map_pb2.py` was generated for Protobuf 3.x, whereas the environment has `protobuf 5.29.3`.
   - **Pillow 10.x API Removal**: `utils/visualization_utils.py` (lines 193 and 205) calls `font.getsize(...)`, which was removed in Pillow 10+ (installed: `pillow 10.4.0`).
   - **Blocking UI Call**: `utils/speed_and_direction_prediction_module/speed_prediction.py` (line 148) calls `cv2.waitKey(0)`, blocking video processing until a manual keypress for every frame.

### Existing Assets & Available Data
- **Videos**:
  - `input_video.mp4` (2.4MB) — Primary test video used by the original script
  - `traffic.mp4` (7.8MB)
  - `training_video.mp4` (9MB)
  - `video.MOV` (58.7MB) — 1920x1080 second video (`isSecondVidio=True`)
  - `Mov.mp4` (272MB) — Large traffic video, excellent source for extracting more vehicle samples
- **Images**:
  - `detected_vehicles/vehicle0.png` .. `vehicle52.png` (52 cropped vehicle images saved by `image_saver.py`)
  - `LicPlateImages/1.png` .. `16.png` and 9 Arabic-named screenshots (`Screenshot_٢٠٢١-...png`)
  - `utils/color_recognition_module/training_dataset/` (80 images across 8 colors: black, blue, green, orange, red, violet, white, yellow)
- **Already Installed Python 3.12 Libraries**:
  - `ultralytics 8.4.215`, `torch 2.15.0`, `torchvision 0.29.2` (YOLOv8 / YOLO11)
  - `opencv-python 4.11.0.86`, `numpy 2.1.3`, `scipy 1.17.0`, `scikit-learn 1.8.0`, `pillow 10.4.0`
  - `pytesseract 0.3.13`, `transformers 5.2.0`
  - `dynamsoft_capture_vision_bundle 3.4.2000`, `pyrxing 0.5.0`, `pyzbar 0.1.9` (Barcode/Matrix/MICR/Plate recognition engines)

---

## Proposed Solution Architecture

### Phase 1: Environment & Core Pipeline Modernization
1. **Upgrade Detection Engine**:
   - Replace old 2018 SSD MobileNet V1 (`ssd_mobilenet_v1_coco_2018_01_28`) with **Ultralytics YOLO11 / YOLOv8** (`yolo11n.pt` / `yolo11s.pt` + custom fine-tuning).
   - Support COCO vehicle classes (car, motorcycle, bus, truck) out-of-the-box immediately, plus custom Egyptian vehicle classes (taxi, microbus, pickup, tuk-tuk, sedan, etc.).
2. **Fix Runtime & Database Layer**:
   - Remove hardcoded connection to dead remote server `SQL5102.site4now.net` at module import time (make database connection optional via `.env` or CLI flag `--db`, defaulting to standalone mode writing `traffic_measurement.csv`).
   - Replace deprecated `font.getsize()` in visualization utilities with `font.getbbox()`.
   - Replace blocking `cv2.waitKey(0)` in `predict_Plate` with non-blocking frame overlay.

### Phase 2: Vehicle Color, Type & Attribute Recognition
1. **Vehicle Color Recognition**:
   - Combine HSV/LAB color histogram analysis with a lightweight PyTorch CNN classifier (`torchvision` ResNet18/MobileNetV3) trained on augmented crops from `detected_vehicles/` and `utils/color_recognition_module/training_dataset/`.
   - Classes: `white`, `black`, `silver/gray`, `red`, `blue`, `green`, `yellow`, `orange`, `brown`, `violet`.
2. **Vehicle Type & Specification Classification**:
   - Classify vehicles into Egyptian context categories: `sedan`, `taxi`, `microbus`, `pickup`, `truck`, `bus`, `motorcycle`, `tuk-tuk`, `nissan/4x4`, `other`.

### Phase 3: Multilingual License Plate Recognition (Arabic + Latin)
1. **Plate Detection & Preprocessing**:
   - Use contour + sliding-window / YOLO fallback combined with perspective transformation and CLAHE contrast enhancement.
2. **Multilingual OCR Engine**:
   - Integrate **EasyOCR** (with Arabic `['ar', 'en']` support) as primary reader, with fallback to **Tesseract** (`ara+eng` via `pytesseract`) or **Dynamsoft/PyRxing** if installed and licensed.
   - Evaluate directly on existing `LicPlateImages/1.png..16.png` and screenshots.

### Phase 4: Image Enhancement for Blurry & Low-Quality Footage
1. **Adaptive Image Restoration Pipeline** (`enhancers/image_enhancer.py`):
   - **Blur & Noise Detection**: Compute Laplacian variance (`cv2.Laplacian(gray, cv2.CV_64F).var()`) to automatically detect motion-blurred or out-of-focus frames.
   - **Sharpening & Deblurring**: Apply unsharp masking and Wiener/Richardson-Lucy deconvolution (`skimage.restoration`) when blur is detected.
   - **Super-Resolution**: Upscale small/low-res vehicle and license plate crops (2x) using Real-ESRGAN (if installed) or Lanczos + detail-enhancement / CNN super-resolution.
   - **Low-Light & Contrast Restoration**: Apply CLAHE (`cv2.createCLAHE`) in LAB color space and Non-Local Means denoising (`cv2.fastNlMeansDenoisingColored`).

---

## Testing & Execution Strategy (How & Where to Test)

Once implemented, the upgraded system can be tested across 4 levels:

### 1. Component & Static Image Tests (Fastest Verification)
- **Vehicle & Color Test on Saved Crops**:
  - Run detector & classifiers on `detected_vehicles/vehicle*.png` (52 images) and `utils/color_recognition_module/training_dataset/*`.
  - Command: `python tests/test_static_images.py` (or `pytest tests/`)
- **License Plate OCR Test on Saved Plates**:
  - Run plate detector + Arabic/English OCR on `LicPlateImages/*.png`.
  - Command: `python tests/test_ocr.py`

### 2. End-to-End Video Processing (CLI)
- **Short Video Test (`traffic.mp4` / `input_video.mp4`)**:
  - Run with live OpenCV window (`imshow`) or write annotated output video (`imwrite`):
    ```powershell
    python vehicle_detection_v2.py traffic.mp4 --mode show
    python vehicle_detection_v2.py traffic.mp4 --mode write --enhance
    ```
- **Full Resolution / Long Video Test (`video.MOV` / `Mov.mp4`)**:
  - Test 1920x1080 dual-ROI configuration and vehicle speed/direction estimation:
    ```powershell
    python vehicle_detection_v2.py video.MOV --mode write --roi-y 500 --enhance
    ```
- **Inspect Output**:
  - Check generated `traffic_measurement.csv` (columns: `Vehicle Type/Size, Vehicle Color, Vehicle Movement Direction, Vehicle Speed (km/h), License Plate, Make/Model`).
  - Inspect saved vehicle and plate crops in `detected_vehicles_v2/` and `detected_plates_v2/`.

### 3. Integration with Graduation Project Ecosystem (Optional)
- **Database Sync Test**: Run with `--db` flag to write detected vehicles/violations to local SQL Server `TheTrafficDataBase` (`localhost,1435`).
- **Website / Desktop App Verification**: View logged data via the C# WinForms application (`النظام المركزي للمرور`) or the Node.js web portal (`http://localhost:3000`).

---

## Implementation Timeline

| Phase | Key Tasks | Deliverable |
|-------|-----------|-------------|
| Phase 1: Core Modernization | Replace SSD MobileNet with YOLO11/YOLOv8, fix Pillow/Protobuf/DB blockers | Working `vehicle_detection_v2.py` running on `traffic.mp4` |
| Phase 2: Attribute Classification | Vehicle type & color classifiers trained/evaluated on 52 crops + 80 color images | Accurate vehicle type & color overlay |
| Phase 3: Multilingual OCR | Arabic + English license plate detection & recognition on `LicPlateImages/` | Robust plate text extraction (Arabic + Latin) |
| Phase 4: Image Enhancement | Laplacian blur detection, deconvolution, CLAHE, denoising, super-resolution | Crystal-clear crops on blurry/dark footage |
| Phase 5: Testing & Validation | Run `pytest` unit tests + full video tests on `input_video.mp4`, `traffic.mp4`, `video.MOV` | Verified metrics & sample output videos/CSV |

---

## File Structure Changes

```
vehicle_counting_tensorflow-master/
├── vehicle_detection_v2.py          # NEW: Main upgraded script (YOLO11 + OCR + Color + Enhancement)
├── requirements_v2.txt              # NEW: Clean dependencies for Python 3.12
├── tests/                           # NEW: Testing suite
│   ├── test_detector.py             # Tests vehicle detection on detected_vehicles/*.png
│   ├── test_color.py                # Tests color classifier on training_dataset/
│   ├── test_ocr.py                  # Tests Arabic + English OCR on LicPlateImages/*.png
│   └── test_enhancer.py             # Tests image enhancement on blurry/low-light frames
├── detectors/                       # NEW: Detection modules
│   ├── __init__.py
│   ├── vehicle_detector.py          # YOLO11/YOLOv8 wrapper
│   └── plate_detector.py            # License plate localizer
├── recognizers/                     # NEW: Recognition modules
│   ├── __init__.py
│   └── plate_recognizer.py          # EasyOCR / Tesseract wrapper (Arabic + Latin)
├── classifiers/                     # NEW: Classification modules
│   ├── __init__.py
│   ├── color_classifier.py          # Color recognition (HSV + CNN)
│   └── type_classifier.py           # Vehicle type/make classifier
├── enhancers/                       # NEW: Image quality enhancement
│   ├── __init__.py
│   └── image_enhancer.py            # Blur detection, CLAHE, sharpening, denoising
├── models/                          # NEW: Trained weights directory
└── utils/                           # EXISTING (refactored for Python 3.12 / Pillow 10+)
```