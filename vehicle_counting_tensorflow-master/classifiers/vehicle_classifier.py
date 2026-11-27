import os
import cv2
import numpy as np

try:
    import torch
    import torch.nn as nn
    import torch.nn.functional as F
    from torchvision import models, transforms
    _HAS_TORCH = True
except Exception:
    torch = None
    nn = None
    F = None
    models = None
    transforms = None
    _HAS_TORCH = False


VEHICLE_TYPES = [
    "sedan", "suv", "pickup", "microbus", "bus", "truck",
    "motorcycle", "tuk_tuk", "van", "other"
]

COLORS = [
    "white", "black", "silver", "gray", "red", "blue",
    "green", "yellow", "brown", "orange"
]

COLOR_HSV_RANGES = {
    "white":  [(np.array([0, 0, 180]), np.array([180, 45, 255]))],
    "black":  [(np.array([0, 0, 0]), np.array([180, 255, 55]))],
    "gray":   [(np.array([0, 0, 56]), np.array([180, 45, 179]))],
    "silver": [(np.array([0, 0, 140]), np.array([180, 35, 210]))],
    "red":    [(np.array([0, 60, 60]), np.array([10, 255, 255])),
               (np.array([170, 60, 60]), np.array([180, 255, 255]))],
    "blue":   [(np.array([100, 60, 50]), np.array([130, 255, 255]))],
    "green":  [(np.array([35, 50, 50]), np.array([85, 255, 255]))],
    "yellow": [(np.array([20, 80, 80]), np.array([35, 255, 255]))],
    "brown":  [(np.array([10, 60, 40]), np.array([20, 200, 170]))],
    "orange": [(np.array([10, 120, 120]), np.array([20, 255, 255]))],
}


class SimpleAttrNet(nn.Module if _HAS_TORCH else object):
    def __init__(self, num_types=len(VEHICLE_TYPES), num_colors=len(COLORS)):
        if not _HAS_TORCH:
            return
        super().__init__()
        base = models.mobilenet_v3_small(weights=None)
        in_feats = base.classifier[0].in_features
        base.classifier = nn.Identity()
        self.backbone = base
        self.type_head = nn.Sequential(nn.Linear(in_feats, 128), nn.ReLU(), nn.Dropout(0.2), nn.Linear(128, num_types))
        self.color_head = nn.Sequential(nn.Linear(in_feats, 64), nn.ReLU(), nn.Dropout(0.2), nn.Linear(64, num_colors))

    def forward(self, x):
        feat = self.backbone(x)
        return self.type_head(feat), self.color_head(feat)


class VehicleClassifier:
    def __init__(self, model_path=None, device=None):
        self.model_path = model_path
        self.device = device or ("cuda" if _HAS_TORCH and torch.cuda.is_available() else "cpu")
        self.model = None
        self.transform = None
        self.nn_loaded = False
        if _HAS_TORCH and model_path and os.path.exists(model_path):
            self.transform = transforms.Compose([
                transforms.ToPILImage(),
                transforms.Resize((224, 224)),
                transforms.ToTensor(),
                transforms.Normalize(mean=[0.485, 0.456, 0.406], std=[0.229, 0.224, 0.225]),
            ])
            try:
                self.model = SimpleAttrNet().to(self.device)
                state = torch.load(model_path, map_location=self.device)
                if isinstance(state, dict) and "state_dict" in state:
                    state = state["state_dict"]
                self.model.load_state_dict(state, strict=False)
                self.model.eval()
                self.nn_loaded = True
            except Exception:
                self.model = None
                self.nn_loaded = False

    def classify_color_hsv(self, crop_bgr):
        if crop_bgr is None or crop_bgr.size == 0:
            return "unknown", 0.0
        h, w = crop_bgr.shape[:2]
        # focus on center body, avoid windshield/road
        y1, y2 = int(h * 0.25), int(h * 0.85)
        x1, x2 = int(w * 0.15), int(w * 0.85)
        roi = crop_bgr[max(0, y1):max(1, y2), max(0, x1):max(1, x2)]
        if roi.size == 0:
            roi = crop_bgr
        hsv = cv2.cvtColor(roi, cv2.COLOR_BGR2HSV)
        total = roi.shape[0] * roi.shape[1]
        if total <= 0:
            return "unknown", 0.0
        scores = {}
        for name, ranges in COLOR_HSV_RANGES.items():
            mask = None
            for lo, hi in ranges:
                m = cv2.inRange(hsv, lo, hi)
                mask = m if mask is None else cv2.bitwise_or(mask, m)
            scores[name] = float(np.count_nonzero(mask)) / total
        # penalize gray/silver confusion based on saturation
        sat_mean = float(hsv[:, :, 1].mean())
        val_mean = float(hsv[:, :, 2].mean())
        if sat_mean > 60:
            scores["gray"] *= 0.6
            scores["silver"] *= 0.6
            scores["white"] *= 0.7
            scores["black"] *= 0.7
        if val_mean < 60:
            scores["white"] *= 0.2
            scores["silver"] *= 0.4
            scores["yellow"] *= 0.5
        best = max(scores.items(), key=lambda kv: kv[1])
        conf = min(1.0, best[1] * 2.2)
        if conf < 0.12:
            return "unknown", conf
        return best[0], conf

    def classify(self, crop_bgr):
        color, color_conf = self.classify_color_hsv(crop_bgr)
        vtype = "unknown"
        vtype_conf = 0.0
        if _HAS_TORCH and self.nn_loaded and self.model is not None and crop_bgr is not None and crop_bgr.size > 0:
            try:
                rgb = cv2.cvtColor(crop_bgr, cv2.COLOR_BGR2RGB)
                x = self.transform(rgb).unsqueeze(0).to(self.device)
                with torch.no_grad():
                    type_logits, color_logits = self.model(x)
                    tprob = F.softmax(type_logits, dim=1)[0]
                    cprob = F.softmax(color_logits, dim=1)[0]
                ti = int(torch.argmax(tprob).item())
                ci = int(torch.argmax(cprob).item())
                vtype = VEHICLE_TYPES[ti] if 0 <= ti < len(VEHICLE_TYPES) else "unknown"
                vtype_conf = float(tprob[ti].item())
                # Use NN color if more confident
                nn_color = COLORS[ci] if 0 <= ci < len(COLORS) else color
                nn_color_conf = float(cprob[ci].item())
                if nn_color_conf > color_conf + 0.15:
                    color, color_conf = nn_color, nn_color_conf
            except Exception:
                pass
        return {
            "vehicle_type": vtype,
            "vehicle_type_confidence": round(vtype_conf, 3),
            "color": color,
            "color_confidence": round(color_conf, 3),
        }
