import os
import cv2
import numpy as np


class ImageEnhancer:
    def __init__(self):
        self._sr = None
        self._sr_scale = None
        self._init_sr()

    def _init_sr(self):
        # Try OpenCV dnn_superres if model available
        try:
            from cv2 import dnn_superres
        except Exception:
            return
        # Look for common models in models/
        root = os.path.dirname(os.path.dirname(__file__))
        models_dir = os.path.join(root, "models")
        candidates = [
            ("edsr", 2, os.path.join(models_dir, "EDSR_x2.pb")),
            ("espcn", 2, os.path.join(models_dir, "ESPCN_x2.pb")),
            ("fsrcnn", 2, os.path.join(models_dir, "FSRCNN_x2.pb")),
        ]
        for name, scale, path in candidates:
            if os.path.exists(path):
                try:
                    sr = dnn_superres.DnnSuperResImpl_create()
                    sr.readModel(path)
                    sr.setModel(name, scale)
                    self._sr = sr
                    self._sr_scale = scale
                    return
                except Exception:
                    continue

    def is_blurry(self, image_bgr, threshold=100.0):
        if image_bgr is None or image_bgr.size == 0:
            return False, 0.0
        gray = cv2.cvtColor(image_bgr, cv2.COLOR_BGR2GRAY)
        fm = float(cv2.Laplacian(gray, cv2.CV_64F).var())
        return fm < threshold, fm

    def denoise(self, image_bgr):
        if image_bgr is None or image_bgr.size == 0:
            return image_bgr
        return cv2.fastNlMeansDenoisingColored(image_bgr, None, 5, 5, 7, 21)

    def deblur(self, image_bgr):
        # Simple unsharp masking + Wiener-like sharpening via kernel
        if image_bgr is None or image_bgr.size == 0:
            return image_bgr
        gaussian = cv2.GaussianBlur(image_bgr, (0, 0), 3)
        sharpened = cv2.addWeighted(image_bgr, 1.5, gaussian, -0.5, 0)
        # Laplacian sharpening
        kernel = np.array([[0, -1, 0], [-1, 5, -1], [0, -1, 0]], dtype=np.float32)
        return cv2.filter2D(sharpened, -1, kernel)

    def clahe_contrast(self, image_bgr, clip=2.0, tile=(8, 8)):
        if image_bgr is None or image_bgr.size == 0:
            return image_bgr
        lab = cv2.cvtColor(image_bgr, cv2.COLOR_BGR2LAB)
        l, a, b = cv2.split(lab)
        clahe = cv2.createCLAHE(clipLimit=clip, tileGridSize=tile)
        cl = clahe.apply(l)
        merged = cv2.merge((cl, a, b))
        return cv2.cvtColor(merged, cv2.COLOR_LAB2BGR)

    def gamma_correct(self, image_bgr, gamma=1.2):
        if image_bgr is None or image_bgr.size == 0:
            return image_bgr
        inv = 1.0 / max(gamma, 1e-6)
        table = np.array([((i / 255.0) ** inv) * 255 for i in range(256)]).astype("uint8")
        return cv2.LUT(image_bgr, table)

    def super_resolve(self, image_bgr):
        if image_bgr is None or image_bgr.size == 0:
            return image_bgr
        h, w = image_bgr.shape[:2]
        if self._sr is not None:
            try:
                return self._sr.upsample(image_bgr)
            except Exception:
                pass
        # Fallback: upscale with INTER_CUBIC then sharpen
        up = cv2.resize(image_bgr, (w * 2, h * 2), interpolation=cv2.INTER_CUBIC)
        return self.deblur(up)

    def enhance_plate(self, plate_bgr):
        if plate_bgr is None or plate_bgr.size == 0:
            return plate_bgr
        img = plate_bgr.copy()
        blurry, fm = self.is_blurry(img, threshold=80.0)
        img = self.denoise(img)
        img = self.clahe_contrast(img, clip=2.5)
        if blurry or max(img.shape[:2]) < 120:
            img = self.super_resolve(img)
        img = self.deblur(img)
        # Normalize size
        h, w = img.shape[:2]
        target_h = 120
        if h != target_h:
            scale = target_h / float(h)
            img = cv2.resize(img, (int(w * scale), target_h), interpolation=cv2.INTER_CUBIC)
        return img

    def enhance_frame(self, frame_bgr):
        if frame_bgr is None or frame_bgr.size == 0:
            return frame_bgr
        img = self.clahe_contrast(frame_bgr, clip=1.8)
        blurry, _ = self.is_blurry(img, threshold=60.0)
        if blurry:
            img = self.deblur(img)
        return img
