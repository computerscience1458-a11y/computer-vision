import os
import cv2
import numpy as np

try:
    from ultralytics import YOLO
    _HAS_ULTRALYTICS = True
except Exception:
    YOLO = None
    _HAS_ULTRALYTICS = False

try:
    import tensorflow as tf
    _HAS_TF = True
except Exception:
    tf = None
    _HAS_TF = False


COCO_VEHICLE_CLASSES = {
    1: "bicycle",
    2: "car",
    3: "motorcycle",
    5: "bus",
    7: "truck",
}


class VehicleDetector:
    def __init__(self, model_path=None, conf_threshold=0.35, iou_threshold=0.45):
        self.conf_threshold = conf_threshold
        self.iou_threshold = iou_threshold
        self.backend = None
        self.model = None
        self.model_path = model_path
        self._load()

    def _load(self):
        # Prefer YOLO if available and model_path is .pt or default
        if _HAS_ULTRALYTICS:
            path = self.model_path
            if path and os.path.exists(path) and path.endswith(".pt"):
                self.model = YOLO(path)
                self.backend = "yolo"
                return
            # Try local yolo11n/yolov8n in models/
            root = os.path.dirname(os.path.dirname(__file__))
            for name in ["yolo11n.pt", "yolov8n.pt", "yolo11s.pt", "yolov8s.pt"]:
                p = os.path.join(root, "models", name)
                if os.path.exists(p):
                    self.model = YOLO(p)
                    self.model_path = p
                    self.backend = "yolo"
                    return
            # Fallback to downloading yolo11n by name (ultralytics will resolve)
            try:
                self.model = YOLO("yolo11n.pt")
                self.backend = "yolo"
                self.model_path = "yolo11n.pt"
                return
            except Exception:
                self.model = None
        # Fallback: TF saved model SSD
        if _HAS_TF:
            root = os.path.dirname(os.path.dirname(__file__))
            saved = os.path.join(root, "ssd_mobilenet_v1_coco_2018_01_28", "saved_model")
            if os.path.isdir(saved):
                try:
                    self.model = tf.saved_model.load(saved)
                    self.backend = "tf"
                    return
                except Exception:
                    self.model = None
        self.backend = None

    def detect(self, frame_bgr):
        if frame_bgr is None or frame_bgr.size == 0:
            return []
        if self.backend == "yolo":
            return self._detect_yolo(frame_bgr)
        if self.backend == "tf":
            return self._detect_tf(frame_bgr)
        return []

    def _detect_yolo(self, frame_bgr):
        results = self.model.predict(
            source=frame_bgr,
            conf=self.conf_threshold,
            iou=self.iou_threshold,
            verbose=False,
            classes=[1, 2, 3, 5, 7],  # bicycle, car, motorcycle, bus, truck
        )
        detections = []
        if not results:
            return detections
        r = results[0]
        names = r.names if hasattr(r, "names") else {}
        boxes = r.boxes
        if boxes is None:
            return detections
        for b in boxes:
            cls_id = int(b.cls[0].item())
            conf = float(b.conf[0].item())
            x1, y1, x2, y2 = b.xyxy[0].cpu().numpy().astype(int).tolist()
            label = names.get(cls_id, COCO_VEHICLE_CLASSES.get(cls_id, "vehicle"))
            detections.append({
                "bbox": [x1, y1, x2, y2],
                "confidence": conf,
                "class_id": cls_id,
                "label": label,
            })
        return detections

    def _detect_tf(self, frame_bgr):
        # Minimal TF saved_model inference (SSD mobilenet v1 coco)
        image_rgb = cv2.cvtColor(frame_bgr, cv2.COLOR_BGR2RGB)
        input_tensor = tf.convert_to_tensor(image_rgb)[tf.newaxis, ...]
        # Try common signatures
        fn = None
        if hasattr(self.model, "signatures") and "serving_default" in self.model.signatures:
            fn = self.model.signatures["serving_default"]
        elif callable(self.model):
            fn = self.model
        if fn is None:
            return []
        try:
            outputs = fn(input_tensor)
        except Exception:
            try:
                outputs = fn(tf.cast(input_tensor, tf.uint8))
            except Exception:
                return []
        # Normalize outputs
        boxes = None
        scores = None
        classes = None
        for k, v in outputs.items():
            lk = k.lower()
            if "detection_boxes" in lk:
                boxes = v.numpy()[0]
            elif "detection_scores" in lk:
                scores = v.numpy()[0]
            elif "detection_classes" in lk:
                classes = v.numpy()[0].astype(int)
        if boxes is None or scores is None or classes is None:
            return []
        h, w = frame_bgr.shape[:2]
        detections = []
        for box, score, cls_id in zip(boxes, scores, classes):
            if score < self.conf_threshold:
                continue
            if cls_id not in COCO_VEHICLE_CLASSES:
                continue
            ymin, xmin, ymax, xmax = box
            x1, y1, x2, y2 = int(xmin * w), int(ymin * h), int(xmax * w), int(ymax * h)
            detections.append({
                "bbox": [max(0, x1), max(0, y1), min(w - 1, x2), min(h - 1, y2)],
                "confidence": float(score),
                "class_id": int(cls_id),
                "label": COCO_VEHICLE_CLASSES.get(int(cls_id), "vehicle"),
            })
        return detections
