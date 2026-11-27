import os
import sys
import time
import math
import csv
import re
import cv2
import numpy as np
from collections import defaultdict, deque
from datetime import datetime

# Local imports
ROOT = os.path.dirname(os.path.abspath(__file__))
if ROOT not in sys.path:
    sys.path.insert(0, ROOT)

from db_manager import TrafficDatabaseManager

try:
    from ultralytics import YOLO
    _HAS_YOLO = True
except ImportError:
    YOLO = None
    _HAS_YOLO = False

try:
    from fast_alpr import ALPR
    _HAS_FAST_ALPR = True
except ImportError:
    ALPR = None
    _HAS_FAST_ALPR = False


# Class Names and Translations
VEHICLE_CLASS_MAP = {
    2: {"en": "Car", "ar": "سيارة"},
    3: {"en": "Motorcycle", "ar": "دراجة نارية"},
    5: {"en": "Bus", "ar": "باص"},
    7: {"en": "Truck", "ar": "شاحنة"},
    1: {"en": "Bicycle", "ar": "دراجة هوائية"}
}

COLOR_NAMES = {
    "white": {"en": "White", "ar": "أبيض"},
    "black": {"en": "Black", "ar": "أسود"},
    "silver": {"en": "Silver", "ar": "فضي"},
    "gray": {"en": "Gray", "ar": "رمادي"},
    "red": {"en": "Red", "ar": "أحمر"},
    "blue": {"en": "Blue", "ar": "أزرق"},
    "green": {"en": "Green", "ar": "أخضر"},
    "yellow": {"en": "Yellow", "ar": "أصفر"},
    "brown": {"en": "Brown", "ar": "بني"},
    "orange": {"en": "Orange", "ar": "برتقالي"},
    "unknown": {"en": "Unknown", "ar": "غير محدد"}
}

COLOR_HSV_RANGES = {
    "white":  [(np.array([0, 0, 180]), np.array([180, 40, 255]))],
    "black":  [(np.array([0, 0, 0]), np.array([180, 255, 60]))],
    "gray":   [(np.array([0, 0, 60]), np.array([180, 45, 175]))],
    "silver": [(np.array([0, 0, 140]), np.array([180, 35, 215]))],
    "red":    [(np.array([0, 70, 60]), np.array([10, 255, 255])),
               (np.array([168, 70, 60]), np.array([180, 255, 255]))],
    "blue":   [(np.array([95, 60, 50]), np.array([130, 255, 255]))],
    "green":  [(np.array([35, 50, 50]), np.array([85, 255, 255]))],
    "yellow": [(np.array([18, 70, 70]), np.array([35, 255, 255]))],
    "brown":  [(np.array([8, 60, 40]), np.array([20, 200, 160]))],
    "orange": [(np.array([10, 110, 110]), np.array([18, 255, 255]))],
}


def levenshtein_dist(s1, s2):
    """Calculates Levenshtein edit distance between two strings."""
    if len(s1) < len(s2):
        return levenshtein_dist(s2, s1)
    if len(s2) == 0:
        return len(s1)
    prev = range(len(s2) + 1)
    for i, c1 in enumerate(s1):
        curr = [i + 1]
        for j, c2 in enumerate(s2):
            ins = prev[j + 1] + 1
            delete = curr[j] + 1
            sub = prev[j] + (c1 != c2)
            curr.append(min(ins, delete, sub))
        prev = curr
    return prev[-1]


def deduplicate_boxes(boxes_xyxy, scores, class_ids, iou_thresh=0.35, contain_thresh=0.55):
    """
    Class-Agnostic Non-Maximum Suppression and Containment Deduplication.
    Ensures EXACTLY ONE bounding box per physical vehicle.
    """
    if len(boxes_xyxy) == 0:
        return np.array([]), np.array([]), np.array([])

    boxes = np.array(boxes_xyxy, dtype=np.float32)
    scs = np.array(scores, dtype=np.float32)
    cls = np.array(class_ids, dtype=np.int32)

    order = scs.argsort()[::-1]
    keep = []

    while len(order) > 0:
        idx = order[0]
        keep.append(idx)
        if len(order) == 1:
            break

        b_best = boxes[idx]
        b_others = boxes[order[1:]]

        xx1 = np.maximum(b_best[0], b_others[:, 0])
        yy1 = np.maximum(b_best[1], b_others[:, 1])
        xx2 = np.minimum(b_best[2], b_others[:, 2])
        yy2 = np.minimum(b_best[3], b_others[:, 3])

        w = np.maximum(0.0, xx2 - xx1)
        h = np.maximum(0.0, yy2 - yy1)
        inter = w * h

        area_best = max(1.0, (b_best[2] - b_best[0]) * (b_best[3] - b_best[1]))
        area_others = np.maximum(1.0, (b_others[:, 2] - b_others[:, 0]) * (b_others[:, 3] - b_others[:, 1]))

        union = area_best + area_others - inter
        iou = inter / np.maximum(union, 1e-6)

        min_areas = np.minimum(area_best, area_others)
        containment = inter / np.maximum(min_areas, 1e-6)

        suppress_mask = (iou > iou_thresh) | (containment > contain_thresh)
        remaining = np.where(~suppress_mask)[0]
        order = order[1:][remaining]

    return boxes[keep], scs[keep], cls[keep]


def classify_dominant_color(vehicle_crop):
    """
    Determines vehicle dominant color using HSV analysis on center body region.
    """
    if vehicle_crop is None or vehicle_crop.size == 0:
        return "unknown"
    h, w = vehicle_crop.shape[:2]
    if h < 10 or w < 10:
        return "unknown"

    # Crop vehicle center body: ignore top 20% (sky/roof), bottom 18% (shadows/wheels)
    y1, y2 = int(h * 0.20), int(h * 0.82)
    x1, x2 = int(w * 0.15), int(w * 0.85)
    roi = vehicle_crop[max(0, y1):max(1, y2), max(0, x1):max(1, x2)]
    if roi.size == 0:
        roi = vehicle_crop

    hsv = cv2.cvtColor(roi, cv2.COLOR_BGR2HSV)
    total_pixels = max(1, roi.shape[0] * roi.shape[1])

    scores = {}
    for cname, ranges in COLOR_HSV_RANGES.items():
        mask = None
        for lo, hi in ranges:
            m = cv2.inRange(hsv, lo, hi)
            mask = m if mask is None else cv2.bitwise_or(mask, m)
        scores[cname] = float(np.count_nonzero(mask)) / total_pixels

    sat_mean = float(hsv[:, :, 1].mean())
    val_mean = float(hsv[:, :, 2].mean())

    if sat_mean > 55:
        scores["gray"] *= 0.5
        scores["silver"] *= 0.5
        scores["white"] *= 0.6
        scores["black"] *= 0.6
    if val_mean < 55:
        scores["white"] *= 0.2
        scores["silver"] *= 0.3

    best_color = max(scores.items(), key=lambda x: x[1])
    if best_color[1] < 0.12:
        return "unknown"
    return best_color[0]


class VehicleTrackProfile:
    """
    State container for a tracked vehicle.
    Maintains history, smoothed speed, persistent ID, class voting, color voting,
    and fuzzy clustering for high-accuracy license plate recognition.
    """
    def __init__(self, track_id, class_id, bbox, frame_idx):
        self.track_id = track_id
        self.class_id = class_id
        self.class_votes = defaultdict(int)
        self.class_votes[class_id] += 1
        info = VEHICLE_CLASS_MAP.get(class_id, {"en": "Vehicle", "ar": "مركبة"})
        self.class_en = info["en"]
        self.class_ar = info["ar"]

        self.bbox = bbox  # [x1, y1, x2, y2]
        self.centroids = deque(maxlen=35)
        cx = (bbox[0] + bbox[2]) / 2.0
        cy = (bbox[1] + bbox[3]) / 2.0
        self.centroids.append((frame_idx, cx, cy))

        self.first_frame = frame_idx
        self.last_frame = frame_idx
        self.disappeared = 0

        self.color_votes = defaultdict(int)
        self.dominant_color = "unknown"

        self.speed_kmh = None
        self.speeds_history = deque(maxlen=15)
        self.direction = "down"

        # Fuzzy Plate Clusters
        # Each cluster: {'leader': str, 'votes': int, 'max_conf': float, 'best_score': float}
        self.plate_clusters = []
        self.plate_text = ""
        self.plate_conf = 0.0
        self.best_plate_score = -10.0

        self.is_counted = False
        self.is_violation = False
        self.logged_to_db = False
        self.db_vv_id = None
        self.db_vehicle_id = None
        self.db_log_id = None

    def update_position(self, bbox, frame_idx, fps, ppm):
        self.bbox = bbox
        self.last_frame = frame_idx
        self.disappeared = 0

        cx = (bbox[0] + bbox[2]) / 2.0
        cy = (bbox[1] + bbox[3]) / 2.0
        prev_cy = self.centroids[-1][2] if self.centroids else cy
        self.centroids.append((frame_idx, cx, cy))

        if cy > prev_cy + 0.8:
            self.direction = "down"
        elif cy < prev_cy - 0.8:
            self.direction = "up"

        if len(self.centroids) >= 4 and fps > 0 and ppm > 0:
            f0, x0, y0 = self.centroids[0]
            f1, x1, y1 = self.centroids[-1]
            df = f1 - f0
            if df >= 3:
                dist_px = math.hypot(x1 - x0, y1 - y0)
                dist_m = dist_px / float(ppm)
                dt_s = df / float(fps)
                if dt_s > 0:
                    raw_kmh = (dist_m / dt_s) * 3.6
                    if 3.0 <= raw_kmh <= 220.0:
                        self.speeds_history.append(raw_kmh)
                        median_speed = float(np.median(list(self.speeds_history)))
                        if self.speed_kmh is None:
                            self.speed_kmh = median_speed
                        else:
                            self.speed_kmh = 0.65 * self.speed_kmh + 0.35 * median_speed

    def vote_class(self, class_id):
        self.class_votes[class_id] += 1
        best_cid = max(self.class_votes.items(), key=lambda kv: kv[1])[0]
        if best_cid != self.class_id:
            self.class_id = best_cid
            info = VEHICLE_CLASS_MAP.get(best_cid, {"en": "Vehicle", "ar": "مركبة"})
            self.class_en = info["en"]
            self.class_ar = info["ar"]

    def vote_color(self, detected_color):
        if detected_color and detected_color != "unknown":
            self.color_votes[detected_color] += 1
            self.dominant_color = max(self.color_votes.items(), key=lambda kv: kv[1])[0]

    def add_plate_candidate(self, raw_text, conf, crop_w, crop_h):
        clean = re.sub(r"[^A-Za-z0-9]", "", raw_text).upper()
        # Reject invalid plate lengths or repetitive noise (e.g. 1111, 4444)
        if len(clean) < 4 or len(clean) > 11 or len(set(clean)) < 3:
            return False

        digits = sum(c.isdigit() for c in clean)
        letters = sum(c.isalpha() for c in clean)

        base_score = conf * 12.0
        if 6 <= len(clean) <= 9:
            base_score += 6.0
        elif 4 <= len(clean) <= 5:
            base_score += 2.0
        if digits >= 2 and letters >= 1:
            base_score += 5.0
        elif digits >= 3:
            base_score += 2.5

        res_factor = min(2.2, max(0.6, (crop_w * crop_h) / (180.0 * 180.0)))
        sample_score = base_score * res_factor

        # Fuzzy Clustering with Levenshtein Distance <= 2
        matched_cluster = None
        for cl in self.plate_clusters:
            if levenshtein_dist(clean, cl["leader"]) <= 2:
                matched_cluster = cl
                break

        if matched_cluster:
            matched_cluster["votes"] += 1
            # If this sample has higher confidence and higher resolution, it becomes cluster leader!
            if sample_score > matched_cluster["best_score"] or conf > matched_cluster["max_conf"]:
                matched_cluster["leader"] = clean
                matched_cluster["max_conf"] = max(matched_cluster["max_conf"], conf)
                matched_cluster["best_score"] = max(matched_cluster["best_score"], sample_score)
        else:
            self.plate_clusters.append({
                "leader": clean,
                "votes": 1,
                "max_conf": conf,
                "best_score": sample_score
            })

        # Select winning cluster (highest votes with confidence)
        best_cl = max(self.plate_clusters, key=lambda c: (c["votes"] * 10.0 + c["best_score"]))
        changed = False

        if best_cl["leader"] != self.plate_text:
            # Upgrade to new consensus plate
            self.plate_text = best_cl["leader"]
            self.plate_conf = best_cl["max_conf"]
            self.best_plate_score = best_cl["best_score"]
            changed = True
        else:
            if best_cl["max_conf"] > self.plate_conf:
                self.plate_conf = best_cl["max_conf"]

        return changed


class SmartTrafficEngine:
    """
    Main High-Performance Smart Vehicle Detection, Tracking, ALPR, and Traffic Engine.
    """
    def __init__(self,
                 model_path=None,
                 speed_limit=60.0,
                 ppm=8.0,
                 roi_ratio=0.60,
                 roi_y_override=None,
                 db_logging=True,
                 save_output_video=True,
                 output_video_path="outputs/output_annotated.mp4",
                 csv_path="outputs/traffic_measurement.csv",
                 plate_every=5,
                 resize_width=None,
                 plate_variant="original",
                 profile=False):

        self.speed_limit = speed_limit
        self.ppm = ppm
        self.roi_ratio = roi_ratio
        self.roi_y_override = roi_y_override
        self.db_logging = db_logging
        self.save_output_video = save_output_video
        self.output_video_path = output_video_path
        self.csv_path = csv_path
        self.plate_every = plate_every
        self.resize_width = resize_width
        self.plate_variant = plate_variant
        self.profile = profile

        # 1. Initialize YOLO
        print("[ENGINE] Loading YOLO detector...")
        if not model_path:
            cand = os.path.join(ROOT, "models", "yolo11n.pt")
            model_path = cand if os.path.exists(cand) else "yolo11n.pt"
        self.model = YOLO(model_path)
        print(f"[ENGINE] YOLO loaded from {model_path}")

        # 2. Initialize FastALPR
        self.alpr = None
        if _HAS_FAST_ALPR:
            try:
                print("[ENGINE] Initializing FastALPR ONNX OCR pipeline...")
                self.alpr = ALPR(
                    detector_model="yolo-v9-t-384-license-plate-end2end",
                    ocr_model="cct-xs-v2-global-model",
                )
                print("[ENGINE] FastALPR initialized successfully.")
            except Exception as e:
                print(f"[ENGINE] FastALPR init warning: {e}")

        # 3. Initialize Database Manager
        self.db = None
        if self.db_logging:
            print("[ENGINE] Connecting to Traffic Database...")
            self.db = TrafficDatabaseManager()

        # 4. State Tracking & ID Mapping
        self.tracks = {}             # canonical_id -> VehicleTrackProfile
        self.id_remap = {}           # byte_id -> canonical_id
        self.lost_tracks = {}        # canonical_id -> VehicleTrackProfile
        self.counted_ids = set()
        self.total_counted = 0
        self.total_violations = 0
        self.frame_idx = 0

        # Master record archive for all vehicles
        self.archived_vehicles = []

        # Safe CSV file opening
        os.makedirs(os.path.dirname(os.path.abspath(self.csv_path)) or ".", exist_ok=True)
        try:
            self.csv_file = open(self.csv_path, "w", newline="", encoding="utf-8")
        except PermissionError:
            ts = datetime.now().strftime("%Y%m%d_%H%M%S")
            base, ext = os.path.splitext(self.csv_path)
            alt_path = f"{base}_{ts}{ext or '.csv'}"
            print(f"[CSV] Notice: {self.csv_path} is locked by another program. Writing to {alt_path}")
            self.csv_path = alt_path
            self.csv_file = open(self.csv_path, "w", newline="", encoding="utf-8")

        self.csv_writer = csv.writer(self.csv_file)
        self.csv_writer.writerow([
            "frame", "timestamp_sec", "track_id", "vehicle_type", "vehicle_type_ar",
            "color", "color_ar", "speed_kmh", "plate_text", "plate_conf",
            "direction", "is_violation"
        ])

    def process_video(self, video_source, max_frames=0, display=False):
        cap = cv2.VideoCapture(video_source)
        if not cap.isOpened():
            raise RuntimeError(f"Could not open video source: {video_source}")

        fps = cap.get(cv2.CAP_PROP_FPS) or 25.0
        width = int(cap.get(cv2.CAP_PROP_FRAME_WIDTH) or 1280)
        height = int(cap.get(cv2.CAP_PROP_FRAME_HEIGHT) or 720)
        total_video_frames = int(cap.get(cv2.CAP_PROP_FRAME_COUNT) or 0)
        roi_y = int(self.roi_y_override) if self.roi_y_override else int(height * self.roi_ratio)

        print(f"[ENGINE] Video: {width}x{height} @ {fps:.2f}fps, Total Frames: {total_video_frames}, ROI Y={roi_y}")

        # Setup Video Writer
        writer = None
        if self.save_output_video:
            out_dir = os.path.dirname(os.path.abspath(self.output_video_path))
            os.makedirs(out_dir, exist_ok=True)
            fourcc = cv2.VideoWriter_fourcc(*"mp4v")
            writer = cv2.VideoWriter(self.output_video_path, fourcc, fps, (width, height))
            print(f"[ENGINE] Saving annotated video to: {self.output_video_path}")

        t_start = time.time()
        fps_meter = deque(maxlen=20)
        stage_times = {
            "yolo_detect": 0.0,
            "plate_ocr": 0.0,
            "writing": 0.0,
        }

        try:
            while True:
                f_t0 = time.time()
                ret, frame = cap.read()
                if not ret:
                    break

                proc_frame = frame
                if self.resize_width and frame is not None and frame.shape[1] > self.resize_width:
                    h = int(frame.shape[0] * (float(self.resize_width) / float(frame.shape[1])))
                    proc_frame = cv2.resize(frame, (self.resize_width, h), interpolation=cv2.INTER_CUBIC)

                self.frame_idx += 1
                if max_frames > 0 and self.frame_idx >= max_frames:
                    break

                # -------------------------------------------------------------
                # Step 1: Detect & Track with YOLO + ByteTrack
                # -------------------------------------------------------------
                results = self.model.track(
                    source=proc_frame,
                    persist=True,
                    tracker="bytetrack.yaml",
                    classes=[2, 3, 5, 7],  # Car, Motorcycle, Bus, Truck
                    conf=0.28,
                    iou=0.45,
                    verbose=False
                )

                active_detections = []
                if results and results[0].boxes is not None and len(results[0].boxes) > 0:
                    boxes = results[0].boxes.xyxy.cpu().numpy()
                    scores = results[0].boxes.conf.cpu().numpy()
                    classes = results[0].boxes.cls.int().cpu().numpy()
                    ids = results[0].boxes.id.int().cpu().numpy() if results[0].boxes.id is not None else None

                    # Rescale detections back to original frame coordinates when proc_frame was resized
                    if proc_frame is not frame and proc_frame.shape[1] != frame.shape[1]:
                        sx = float(frame.shape[1]) / float(proc_frame.shape[1])
                        sy = float(frame.shape[0]) / float(proc_frame.shape[0])
                        boxes = boxes * np.array([sx, sy, sx, sy], dtype=np.float32)

                    # Strict Deduplication: Class-Agnostic NMS & Containment Suppression
                    boxes, scores, classes = deduplicate_boxes(boxes, scores, classes, iou_thresh=0.35, contain_thresh=0.55)

                    for i, box in enumerate(boxes):
                        tid = int(ids[i]) if ids is not None and i < len(ids) else None
                        active_detections.append({
                            "raw_track_id": tid,
                            "bbox": box,
                            "class_id": int(classes[i]),
                            "score": float(scores[i])
                        })

                stage_times["yolo_detect"] += time.time() - f_t0

                # -------------------------------------------------------------
                # Step 2: Global ALPR on Full Frame (every 3 frames)
                # -------------------------------------------------------------
                global_plates = []
                if self.alpr is not None and (self.frame_idx % self.plate_every == 0 or self.frame_idx <= 10):
                    try:
                        alpr_img = frame
                        if self.plate_variant in ("enhanced", "clean", "otsu", "sharp", "gray"):
                            g = cv2.cvtColor(frame, cv2.COLOR_BGR2GRAY)
                            clahe = cv2.createCLAHE(clipLimit=2.5, tileGridSize=(8, 8))
                            g2 = clahe.apply(g)
                            blr = cv2.GaussianBlur(g2, (0, 0), 1.2)
                            g3 = cv2.addWeighted(g2, 1.7, blr, -0.7, 1)
                            if self.plate_variant in ("clean", "otsu"):
                                _, alpr_img = cv2.threshold(g3, 0, 255, cv2.THRESH_BINARY | cv2.THRESH_OTSU)
                            elif self.plate_variant == "sharp":
                                alpr_img = g3
                            else:
                                alpr_img = g
                        alpr_res = self.alpr.predict(proc_frame)
                        for r in alpr_res or []:
                            bb = r.detection.bounding_box
                            txt = getattr(r.ocr, "text", "")
                            c_list = getattr(r.ocr, "confidence", [])
                            p_conf = float(np.mean(c_list)) if c_list else 0.0
                            clean_txt = re.sub(r"[^A-Za-z0-9]", "", txt).upper()
                            if len(clean_txt) >= 4 and len(set(clean_txt)) >= 3 and p_conf > 0.40:
                                global_plates.append({
                                    "center": ((bb.x1 + bb.x2) / 2.0, (bb.y1 + bb.y2) / 2.0),
                                    "text": clean_txt,
                                    "conf": p_conf,
                                    "w": bb.x2 - bb.x1,
                                    "h": bb.y2 - bb.y1
                                })
                    except Exception:
                        pass

                stage_times["plate_ocr"] += time.time() - f_t0

                # -------------------------------------------------------------
                # Step 3: Match & Update Tracks with Occlusion & Merging Support
                # -------------------------------------------------------------
                current_active_ids = set()

                for det in active_detections:
                    raw_tid = det["raw_track_id"]
                    bbox = det["bbox"]
                    cid = det["class_id"]

                    if raw_tid is None:
                        continue

                    # Canonical ID mapping (preserves identity across tracking anomalies)
                    canonical_id = self.id_remap.get(raw_tid)
                    profile = self.tracks.get(canonical_id) if canonical_id is not None else None

                    if profile is None:
                        # Check occlusion memory
                        matched = self._match_or_merge_track(bbox, cid, self.frame_idx)
                        if matched is not None:
                            profile = matched
                            canonical_id = profile.track_id
                            self.id_remap[raw_tid] = canonical_id
                            self.tracks[canonical_id] = profile
                        else:
                            canonical_id = raw_tid
                            self.id_remap[raw_tid] = canonical_id
                            profile = VehicleTrackProfile(canonical_id, cid, bbox, self.frame_idx)
                            self.tracks[canonical_id] = profile

                    current_active_ids.add(canonical_id)
                    profile.update_position(bbox, self.frame_idx, fps, self.ppm)
                    profile.vote_class(cid)

                    # Speed Violation Flagging
                    if profile.speed_kmh is not None and profile.speed_kmh > self.speed_limit:
                        profile.is_violation = True

                    # Counting Logic: triggered when crossing line or when well-tracked (>= 12 frames)
                    prev_y = profile.centroids[-2][2] if len(profile.centroids) >= 2 else profile.centroids[-1][2]
                    curr_y = profile.centroids[-1][2]

                    crossed_line = False
                    if (prev_y < roi_y <= curr_y) or (prev_y > roi_y >= curr_y):
                        crossed_line = True

                    # Count and log when vehicle reaches optimal viewing position (crossing ROI or established)
                    if (crossed_line or len(profile.centroids) >= 12) and canonical_id not in self.counted_ids:
                        self.counted_ids.add(canonical_id)
                        profile.is_counted = True
                        self.total_counted += 1
                        if profile.is_violation:
                            self.total_violations += 1

                        # Log to CSV
                        self._log_csv(profile, fps)

                        # Log to SQL Server Database
                        if self.db and self.db.is_connected() and not profile.logged_to_db:
                            vv_id, vid, log_id = self.db.log_detection(
                                frame=self.frame_idx,
                                track_id=profile.track_id,
                                vehicle_type=profile.class_en,
                                color=profile.dominant_color,
                                speed_kmh=profile.speed_kmh,
                                plate_text=profile.plate_text,
                                plate_conf=profile.plate_conf,
                                direction=profile.direction,
                                confidence=det["score"],
                                source=os.path.basename(str(video_source)),
                                is_violation=profile.is_violation
                            )
                            profile.db_vv_id = vv_id
                            profile.db_vehicle_id = vid
                            profile.db_log_id = log_id
                            profile.logged_to_db = True

                    # Crop vehicle body for Color & High-Resolution ALPR
                    x1, y1, x2, y2 = [int(v) for v in bbox]
                    x1, y1 = max(0, x1), max(0, y1)
                    x2, y2 = min(width - 1, x2), min(height - 1, y2)
                    crop_w, crop_h = x2 - x1, y2 - y1

                    if crop_w > 15 and crop_h > 15:
                        crop = frame[y1:y2, x1:x2]

                        # Color extraction
                        if self.frame_idx % 4 == 0 and crop.size > 0:
                            c = classify_dominant_color(crop)
                            profile.vote_color(c)

                        # High-Resolution Crop ALPR (runs every 2 frames for active four-wheeled vehicles)
                        plate_updated = False
                        if self.alpr is not None and crop_w >= 90 and crop_h >= 80:
                            # Only run plate detection on Cars, Trucks, Buses (not motorcycles)
                            if profile.class_id in (2, 5, 7) and (self.frame_idx % 2 == 0 or not profile.plate_text):
                                try:
                                    crop_alpr = self.alpr.predict(crop)
                                    for r in crop_alpr or []:
                                        txt = getattr(r.ocr, "text", "")
                                        c_list = getattr(r.ocr, "confidence", [])
                                        p_conf = float(np.mean(c_list)) if c_list else 0.0
                                        clean_txt = re.sub(r"[^A-Za-z0-9]", "", txt).upper()
                                        if len(clean_txt) >= 4:
                                            up = profile.add_plate_candidate(clean_txt, p_conf, crop_w, crop_h)
                                            if up:
                                                plate_updated = True
                                except Exception:
                                    pass

                        # If plate improved and vehicle is already in DB, immediately update DB record!
                        if plate_updated and profile.logged_to_db and profile.db_log_id and self.db:
                            self.db.update_detection_plate(profile.db_log_id, profile.plate_text, profile.plate_conf)

                # Associate Global Plates to the single best four-wheeled vehicle
                if global_plates and active_detections:
                    active_profiles = [self.tracks[self.id_remap.get(d["raw_track_id"])] 
                                       for d in active_detections 
                                       if d["raw_track_id"] is not None and self.id_remap.get(d["raw_track_id"]) in self.tracks]
                    for gp in global_plates:
                        pcx, pcy = gp["center"]
                        best_v = None
                        best_score = -10.0
                        for prof in active_profiles:
                            vx1, vy1, vx2, vy2 = [int(v) for v in prof.bbox]
                            if vx1 <= pcx <= vx2 and vy1 <= pcy <= vy2:
                                v_w, v_h = vx2 - vx1, vy2 - vy1
                                rel_y = (pcy - vy1) / max(1.0, float(v_h))
                                sc = 10.0
                                if prof.class_id in (2, 5, 7): # Car, Bus, Truck
                                    sc += 25.0
                                elif prof.class_id == 3: # Motorcycle
                                    sc -= 20.0
                                if rel_y >= 0.35: # plate in lower portion
                                    sc += 10.0
                                sc += min(10.0, (v_w * v_h) / 30000.0)
                                if sc > best_score:
                                    best_score = sc
                                    best_v = prof
                        if best_v is not None and best_score > 15.0:
                            vw = int(best_v.bbox[2] - best_v.bbox[0])
                            vh = int(best_v.bbox[3] - best_v.bbox[1])
                            up = best_v.add_plate_candidate(gp["text"], gp["conf"], vw, vh)
                            if up and best_v.logged_to_db and best_v.db_log_id and self.db:
                                self.db.update_detection_plate(best_v.db_log_id, best_v.plate_text, best_v.plate_conf)

                # Manage disappeared tracks and retire exited vehicles
                for cid, tr in list(self.tracks.items()):
                    if cid not in current_active_ids:
                        tr.disappeared += 1
                        if tr.disappeared > 45:
                            # Archive to master list
                            self.archived_vehicles.append(tr)
                            self.lost_tracks[cid] = tr
                            del self.tracks[cid]

                # -------------------------------------------------------------
                # Step 4: Render High-End Traffic Overlay
                # -------------------------------------------------------------
                self._draw_overlay(frame, current_active_ids, roi_y, width, height, fps)

                # Write output video frame
                if writer is not None:
                    writer.write(frame)

                f_dt = time.time() - f_t0
                stage_times["writing"] += f_dt
                fps_meter.append(1.0 / max(f_dt, 1e-4))

                if display:
                    cv2.imshow("Smart Traffic Monitoring", frame)
                    if cv2.waitKey(1) & 0xFF == 27:
                        break

                if self.frame_idx % 30 == 0:
                    curr_fps = np.mean(list(fps_meter)) if fps_meter else 0
                    print(f"[ENGINE] Frame {self.frame_idx}/{total_video_frames} | Counted: {self.total_counted} | Violations: {self.total_violations} | Speed: {curr_fps:.1f} FPS")

        finally:
            cap.release()
            if writer is not None:
                writer.release()
            if display:
                cv2.destroyAllWindows()

            # Archive any remaining active tracks
            for tr in self.tracks.values():
                self.archived_vehicles.append(tr)

            # Export Final Master Summary CSV with optimal verified plates
            self._write_master_summary_csv(fps)

            if self.csv_file:
                self.csv_file.close()
            if self.db:
                self.db.close()

        total_time = time.time() - t_start
        eff_fps = self.frame_idx / max(total_time, 1e-4)
        print("\n" + "=" * 65)
        if self.profile:
            print("[PERFORMANCE SUMMARY]")
            print(f"  YOLO detect:   {stage_times.get('yolo_detect', 0.0):.3f} sec")
            print(f"  Plate OCR:     {stage_times.get('plate_ocr', 0.0):.3f} sec")
            print(f"  Writing:       {stage_times.get('writing', 0.0):.3f} sec")
            print(f"  Total:         {time.time() - t_start:.3f} sec")
        print(f"[SUCCESS] Finished processing {self.frame_idx} frames in {total_time:.2f}s ({eff_fps:.1f} FPS)")
        print(f"[SUCCESS] Total Unique Vehicles Detected: {self.total_counted}")
        print(f"[SUCCESS] Total Speed Violations: {self.total_violations}")
        print(f"[SUCCESS] Output Video: {self.output_video_path}")
        print(f"[SUCCESS] Output CSV: {self.csv_path}")
        print("=" * 65)

    def _match_or_merge_track(self, bbox, class_id, frame_idx):
        """
        Re-associates a temporarily occluded or split track with its existing track ID.
        """
        cx = (bbox[0] + bbox[2]) / 2.0
        cy = (bbox[1] + bbox[3]) / 2.0

        best_match = None
        best_dist = 150.0

        for cid, lost in list(self.lost_tracks.items()):
            if lost.class_id != class_id:
                continue
            if frame_idx - lost.last_frame > 50:
                continue
            last_cx, last_cy = lost.centroids[-1][1], lost.centroids[-1][2]
            dist = math.hypot(cx - last_cx, cy - last_cy)
            if dist < best_dist:
                best_dist = dist
                best_match = lost

        if best_match is not None:
            del self.lost_tracks[best_match.track_id]
            return best_match
        return None

    def _log_csv(self, profile, fps):
        if not self.csv_writer:
            return
        ts = self.frame_idx / fps
        c_info = COLOR_NAMES.get(profile.dominant_color, {"en": profile.dominant_color, "ar": profile.dominant_color})
        sp_str = f"{profile.speed_kmh:.1f}" if profile.speed_kmh is not None else ""
        self.csv_writer.writerow([
            self.frame_idx,
            f"{ts:.2f}",
            profile.track_id,
            profile.class_en,
            profile.class_ar,
            c_info["en"],
            c_info["ar"],
            sp_str,
            profile.plate_text,
            f"{profile.plate_conf:.2f}",
            profile.direction,
            1 if profile.is_violation else 0
        ])
        self.csv_file.flush()

    def _write_master_summary_csv(self, fps):
        """
        Writes a consolidated master CSV containing the single best verified reading
        for every vehicle that passed through the camera.
        """
        master_csv_path = os.path.join(os.path.dirname(self.csv_path), "vehicles_summary.csv")
        try:
            with open(master_csv_path, "w", newline="", encoding="utf-8") as f:
                w = csv.writer(f)
                w.writerow([
                    "track_id", "vehicle_type", "vehicle_type_ar",
                    "color", "color_ar", "speed_kmh", "plate_text",
                    "plate_conf", "direction", "is_violation",
                    "first_frame", "last_frame"
                ])
                seen_ids = set()
                for tr in self.archived_vehicles:
                    if tr.track_id in seen_ids or len(tr.centroids) < 5:
                        continue
                    seen_ids.add(tr.track_id)
                    c_info = COLOR_NAMES.get(tr.dominant_color, {"en": tr.dominant_color, "ar": tr.dominant_color})
                    sp_str = f"{tr.speed_kmh:.1f}" if tr.speed_kmh is not None else ""
                    w.writerow([
                        tr.track_id,
                        tr.class_en,
                        tr.class_ar,
                        c_info["en"],
                        c_info["ar"],
                        sp_str,
                        tr.plate_text,
                        f"{tr.plate_conf:.2f}",
                        tr.direction,
                        1 if tr.is_violation else 0,
                        tr.first_frame,
                        tr.last_frame
                    ])
            print(f"[CSV] Master summary exported to: {master_csv_path}")
        except Exception as e:
            print(f"[CSV] Error writing master summary: {e}")

    def _draw_overlay(self, frame, active_ids, roi_y, width, height, fps):
        """
        Renders crystal-clear modern traffic monitoring annotations on the video.
        """
        # 1. ROI Line (Virtual Counting Line)
        cv2.line(frame, (0, roi_y), (width, roi_y), (0, 215, 255), 2)
        cv2.putText(frame, "TRAFFIC COUNTING & VIOLATION LINE", (20, roi_y - 8),
                    cv2.FONT_HERSHEY_SIMPLEX, 0.55, (0, 215, 255), 2, cv2.LINE_AA)

        # 2. Render each active vehicle
        for tid in active_ids:
            profile = self.tracks.get(tid)
            if not profile:
                continue

            x1, y1, x2, y2 = [int(v) for v in profile.bbox]
            x1, y1 = max(0, x1), max(0, y1)
            x2, y2 = min(width - 1, x2), min(height - 1, y2)

            is_speeding = profile.is_violation
            box_color = (0, 0, 255) if is_speeding else ((0, 230, 255) if profile.is_counted else (0, 220, 0))

            # Draw sleek bounding box
            cv2.rectangle(frame, (x1, y1), (x2, y2), box_color, 2)

            # Corner accents
            corner_len = min(20, (x2 - x1) // 4, (y2 - y1) // 4)
            cv2.line(frame, (x1, y1), (x1 + corner_len, y1), box_color, 4)
            cv2.line(frame, (x1, y1), (x1, y1 + corner_len), box_color, 4)
            cv2.line(frame, (x2, y1), (x2 - corner_len, y1), box_color, 4)
            cv2.line(frame, (x2, y1), (x2, y1 + corner_len), box_color, 4)
            cv2.line(frame, (x1, y2), (x1 + corner_len, y2), box_color, 4)
            cv2.line(frame, (x1, y2), (x1, y1 - corner_len), box_color, 4)
            cv2.line(frame, (x2, y2), (x2 - corner_len, y2), box_color, 4)
            cv2.line(frame, (x2, y2), (x2, y2 - corner_len), box_color, 4)

            # Prepare telemetry lines
            c_info = COLOR_NAMES.get(profile.dominant_color, {"en": profile.dominant_color, "ar": profile.dominant_color})
            speed_txt = f"{profile.speed_kmh:.0f} km/h" if profile.speed_kmh is not None else "-- km/h"
            plate_txt = profile.plate_text if profile.plate_text else "NO PLATE"

            line1 = f"#{profile.track_id} {profile.class_en} ({c_info['en']})"
            line2 = f"Speed: {speed_txt}"
            if is_speeding:
                line2 += " [OVER SPEED!]"
            line3 = f"Plate: {plate_txt}"

            # Draw HUD card beside the vehicle
            card_x = min(width - 240, max(10, x1))
            card_y = max(70, y1 - 10)

            # Background card
            card_w = 230
            card_h = 62
            bg_y = card_y - card_h
            sub_roi = frame[max(0, bg_y):card_y, card_x:card_x + card_w]
            if sub_roi.shape[0] == card_h and sub_roi.shape[1] == card_w:
                card_bg = np.zeros_like(sub_roi)
                if is_speeding:
                    card_bg[:] = (20, 20, 100)
                else:
                    card_bg[:] = (25, 25, 25)
                frame[max(0, bg_y):card_y, card_x:card_x + card_w] = cv2.addWeighted(sub_roi, 0.35, card_bg, 0.65, 0)
                cv2.rectangle(frame, (card_x, bg_y), (card_x + card_w, card_y), box_color, 1)

            cv2.putText(frame, line1, (card_x + 6, bg_y + 18), cv2.FONT_HERSHEY_SIMPLEX, 0.48, (255, 255, 255), 1, cv2.LINE_AA)
            cv2.putText(frame, line2, (card_x + 6, bg_y + 36), cv2.FONT_HERSHEY_SIMPLEX, 0.46, (0, 0, 255) if is_speeding else (0, 255, 180), 1, cv2.LINE_AA)
            cv2.putText(frame, line3, (card_x + 6, bg_y + 54), cv2.FONT_HERSHEY_SIMPLEX, 0.48, (0, 240, 255) if profile.plate_text else (160, 160, 160), 1, cv2.LINE_AA)

        # 3. Top Master HUD Bar
        hud_h = 48
        hud_roi = frame[0:hud_h, 0:width]
        hud_bg = np.zeros_like(hud_roi)
        hud_bg[:] = (20, 20, 20)
        frame[0:hud_h, 0:width] = cv2.addWeighted(hud_roi, 0.3, hud_bg, 0.7, 0)
        cv2.line(frame, (0, hud_h), (width, hud_h), (0, 180, 255), 2)

        title = "SMART TRAFFIC MONITORING & ALPR SYSTEM"
        stats = f"Vehicles Counted: {self.total_counted}  |  Active: {len(active_ids)}  |  Violations: {self.total_violations}  |  Limit: {self.speed_limit:.0f} km/h"
        cv2.putText(frame, title, (20, 20), cv2.FONT_HERSHEY_SIMPLEX, 0.58, (0, 220, 255), 2, cv2.LINE_AA)
        cv2.putText(frame, stats, (20, 40), cv2.FONT_HERSHEY_SIMPLEX, 0.52, (255, 255, 255), 1, cv2.LINE_AA)

        time_str = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
        cv2.putText(frame, time_str, (width - 220, 30), cv2.FONT_HERSHEY_SIMPLEX, 0.52, (200, 200, 200), 1, cv2.LINE_AA)
