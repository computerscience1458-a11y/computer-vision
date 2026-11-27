import cv2
import numpy as np


def enhance_for_ocr(crop_bgr):
    if crop_bgr is None or crop_bgr.size == 0:
        return crop_bgr

    gray = cv2.cvtColor(crop_bgr, cv2.COLOR_BGR2GRAY)
    # Denoise while keeping edges sharp
    denoised = cv2.bilateralFilter(gray, 5, 50, 50)
    # CLAHE contrast enhancement
    clahe = cv2.createCLAHE(clipLimit=2.5, tileGridSize=(8, 8))
    cl_enh = clahe.apply(denoised)
    # Unsharp mask
    blur = cv2.GaussianBlur(cl_enh, (0, 0), 1.5)
    sharp = cv2.addWeighted(cl_enh, 1.6, blur, -0.6, 0)

    # Adaptive threshold for clear character separation on Egyptian plates
    th_adapt = cv2.adaptiveThreshold(
        sharp, 255.0, cv2.ADAPTIVE_THRESH_GAUSSIAN_C, cv2.THRESH_BINARY, 25, 10
    )
    _, th_otsu = cv2.threshold(sharp, 0, 255, cv2.THRESH_BINARY | cv2.THRESH_OTSU)

    return th_adapt


class EgyptianPlateDetector:
    def __init__(self, min_plate_width=60, min_plate_height=20, max_plate_width=400, max_plate_height=100,
                 min_aspect_ratio=0.10, max_aspect_ratio=8.0, padding=0.1):
        """
        Parameters
        ----------
        min_plate_width, min_plate_height : int
            Minimum plate pixel dimensions (after any resize/resize_factor).
        max_plate_width, max_plate_height : int
            Maximum plate pixel dimensions.
        min_aspect_ratio, max_aspect_ratio : float
            Valid license plate aspect ratios. Typical car plates: 1.5–6.0;
            motorcycle plates can be wider or taller, so we keep a broad range.
        padding : float
            Fraction of the vehicle crop to use as the plate ROI search area.
            E.g. 0.1 means take the lower middle 10%–20% of the vehicle height.
        """
        self.min_plate_width = min_plate_width
        self.min_plate_height = min_plate_height
        self.max_plate_width = max_plate_width
        self.max_plate_height = max_plate_height
        self.min_aspect_ratio = min_aspect_ratio
        self.max_aspect_ratio = max_aspect_ratio
        self.padding = padding

    def _plate_roi_from_vehicle_crop(self, vehicle_crop):
        """
        Extract a region-of-interest that is likely to contain a license plate,
        given a vehicle crop (the bounding-box-cropped vehicle image).

        Strategy: take the lower ~15%–25% of the crop's height (where plates
        normally sit) and the central ~30%–70% of the width.  Adjust padding
        to suit different vehicle types.

        Returns a tuple (roi_x, roi_y, roi_w, roi_h) in vehicle_crop coordinates,
        or None if the crop is too small to search.
        """
        h, w = vehicle_crop.shape[:2]
        if h < self.min_plate_height * 3 or w < self.min_plate_width * 3:
            return None

        # Decide the search zone: lower fraction of the crop
        search_h = int(h * 0.30)  # lower 30% of vehicle height where plates sit
        search_h = max(self.min_plate_height, min(search_h, h // 2))

        # Width: central portion covering most of the vehicle width
        search_w = int(w * 0.70)  # central 70% to cover off-center plates
        search_w = max(self.min_plate_width, min(search_w, w))

        # Position: centered horizontally, at the lower fraction vertically
        roi_x = (w - search_w) // 2
        roi_y = h - search_h - 2  # just above the very bottom margin

        # Clamp
        roi_x = max(0, min(roi_x, w - search_w))
        roi_y = max(0, min(roi_y, h - search_h))

        return (roi_x, roi_y, search_w, search_h)

    def detect_plates(self, image_bgr, vehicle_bbox=None):
        """
        Detect license plates in an image.

        Parameters
        ----------
        image_bgr : np.ndarray
            BGR image (or vehicle crop).
        vehicle_bbox : tuple | None
            If given, (x, y, w, h) of the vehicle in the original image coordinates.
            Used only for logging; the plate-detection logic works on `image_bgr`
            regardless.

        Returns
        -------
        list of (x, y, w, h) rectangles in the *same* coordinate space as
        `image_bgr`.  Returns [] if no plate candidate passes all filters.
        """
        if image_bgr is None or image_bgr.size == 0:
            return []

        gray = cv2.cvtColor(image_bgr, cv2.COLOR_BGR2GRAY)

        # ---- 1. Initial candidate rectangles via edge/morph pipeline ----
        # (kept from the original routine; it still produces good candidates)
        h, w = gray.shape[:2]
        if h < 30 or w < 30:
            return []

        img_area = float(w * h)
        candidates = {}

        # Edge & Adaptive Threshold Rectangles
        blur = cv2.GaussianBlur(gray, (5, 5), 0)
        th_adapt = cv2.adaptiveThreshold(
            blur, 255.0, cv2.ADAPTIVE_THRESH_GAUSSIAN_C, cv2.THRESH_BINARY, 25, 8
        )
        edges = cv2.Canny(gray, 50, 150)
        edges = cv2.bitwise_or(edges, cv2.bitwise_not(th_adapt))
        closed = cv2.morphologyEx(edges, cv2.MORPH_CLOSE, np.ones((5, 5), np.uint8))

        contours, _ = cv2.findContours(closed, cv2.RETR_LIST, cv2.CHAIN_APPROX_SIMPLE)
        for c in contours:
            x, y, rw, rh = cv2.boundingRect(c)
            if rw < 15 or rh < 15 or rw > w or rh > h:
                continue
            area = rw * rh
            # plate-like area relative to *whole image* (conservative)
            if not (0.008 * img_area < area < 0.65 * img_area):
                continue
            ar = rw / float(rh)
            # Broad aspect-ratio window for plates of all kinds
            if not (0.065 <= ar <= 15.0 or 0.065 <= ar <= 0.60):
                continue
            roi_th = th_adapt[y:y + rh, x:x + rw]
            fill = float(np.sum(roi_th < 128)) / float(area)
            if 0.12 <= fill <= 0.72:
                self._add_candidate(candidates, (x, y, rw, rh), fill, 1.0)

        # ---- 2. Morphological gradient detector ----
        self._detect_by_morph_gradient(image_bgr, gray, candidates)

        # ---- 3. Color-strip detector (Egyptian plates) ----
        self._detect_by_color_strip(image_bgr, candidates)

        # ---- 4. FILTER: keep only candidates that satisfy plate constraints ----
        scored = sorted(candidates.values(), key=lambda item: item[0], reverse=True)
        results = []
        for score, rect in scored[:10]:  # look at top candidates
            x, y, rw, rh = rect
            ar = rw / float(max(rh, 1))
            # --- Plate-specific filters (NOT vehicle filters) ---
            if rw < self.min_plate_width or rh < self.min_plate_height:
                continue
            if rw > self.max_plate_width or rh > self.max_plate_height:
                continue
            if not (self.min_aspect_ratio <= ar <= self.max_aspect_ratio):
                continue
            # Additional sanity: aspect ratio that is extreme for a *vehicle*
            # but acceptable for a plate is allowed; conversely, aspect ratios
            # that are clearly vehicle-shape are rejected.
            results.append(rect)

        return results

    def _add_candidate(self, candidates, rect, fill_ratio, weight=1.0):
        if len(candidates) > 40:
            return
        x, y, rw, rh = rect
        ar = rw / float(max(rh, 1))
        ar_score = ar if 2.5 <= ar <= 8.0 else (8.0 / ar if ar > 8.0 else ar / 2.5)
        score = ar_score * (0.3 + fill_ratio * 3.0) * weight
        key = (x, y, rw, rh)
        if key not in candidates or candidates[key][0] < score:
            candidates[key] = (round(score, 4), rect)

    # ---- unchanged morph & color-strip helpers ----
    def _detect_by_morph_gradient(self, image_bgr, gray_clahe, candidates):
        h, w = gray_clahe.shape[:2]
        img_area = float(w * h)

        k_w = max(9, w // 25)
        k_h = max(3, h // 60)
        kernel = cv2.getStructuringElement(cv2.MORPH_RECT, (k_w, k_h))
        tophat = cv2.morphologyEx(gray_clahe, cv2.MORPH_TOPHAT, kernel)
        blackhat = cv2.morphologyEx(gray_clahe, cv2.MORPH_BLACKHAT, kernel)
        grad = cv2.add(tophat, blackhat)
        _, th = cv2.threshold(grad, 0, 255, cv2.THRESH_BINARY | cv2.THRESH_OTSU)
        th_inv = cv2.bitwise_not(th)

        cnts, _ = cv2.findContours(th_inv, cv2.RETR_LIST, cv2.CHAIN_APPROX_SIMPLE)
        for c in cnts:
            x, y, rw, rh = cv2.boundingRect(c)
            if rw < 20 or rh < 15 or rw > w or rh > h:
                continue
            area = rw * rh
            if not (0.008 * img_area < area < 0.60 * img_area):
                continue
            ar = rw / float(rh)
            if not (1.8 <= ar <= 14.0 or 0.075 <= ar <= 0.55):
                continue
            roi_th = th[y:y + rh, x:x + rw]
            fill = float(np.sum(roi_th > 0)) / float(area)
            if 0.10 <= fill <= 0.78:
                edge_touch_penalty = 0.65 if (x <= 2 or y <= 2) else 1.0
                self._add_candidate(candidates, (x, y, rw, rh), fill, weight=edge_touch_penalty)

    def _detect_by_color_strip(self, image_bgr, candidates):
        h, w = image_bgr.shape[:2]
        if h < 30 or w < 30:
            return
        hsv = cv2.cvtColor(image_bgr, cv2.COLOR_BGR2HSV)
        masks = [
            cv2.bitwise_or(cv2.inRange(hsv, (0, 70, 70), (12, 255, 255)), cv2.inRange(hsv, (168, 70, 70), (180, 255, 255))),
            cv2.inRange(hsv, (85, 60, 60), (135, 255, 255)),
            cv2.inRange(hsv, (35, 60, 60), (85, 255, 255)),
            cv2.inRange(hsv, (15, 60, 60), (35, 255, 255)),
        ]
        combined = cv2.bitwise_or(cv2.bitwise_or(masks[0], masks[1]), cv2.bitwise_or(masks[2], masks[3]))
        combined = cv2.morphologyEx(combined, cv2.MORPH_CLOSE, np.ones((5, 5), np.uint8))
        cnts, _ = cv2.findContours(combined, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)
        for c in cnts:
            x, y, rw, rh = cv2.boundingRect(c)
            ar = float(rh) / float(rw) if rw > 0 else 0.0
            if 0.12 * h < rh < 0.85 * h and 0.02 < ar < 0.65:
                pad_x = int(rh * 1.8)
                pad_y = int(rw * 0.35)
                x1 = max(0, x - (pad_x if x > w // 2 else 0))
                x2 = min(w, (x + rw + pad_x) if x <= w // 2 else x + rw)
                y1 = max(0, y - pad_y)
                y2 = min(h, y + rh + pad_y)
                ew, eh = x2 - x1, y2 - y1
                if ew >= 30 and eh >= 18:
                    ear = ew / float(eh)
                    if 1.6 <= ear <= 14.0 or 0.07 <= ear <= 0.55:
                        self._add_candidate(candidates, (x1, y1, ew, eh), 0.35, weight=1.15)

    def crop_and_rectify(self, image_bgr, rect):
        x, y, rw, rh = rect
        h, w = image_bgr.shape[:2]
        pad = 6
        x1 = max(0, x - pad)
        y1 = max(0, y - pad)
        x2 = min(w, x + rw + pad)
        y2 = min(h, y + rh + pad)
        crop = image_bgr[y1:y2, x1:x2].copy()
        ch, cw = crop.shape[:2]
        if cw >= 30 and ch >= 15:
            crop = cv2.resize(crop, (max(160, cw * 2), max(60, ch * 2)), interpolation=cv2.INTER_CUBIC)
        return crop


def detect_and_enhance_license_plate(image_bgr):
    detector = EgyptianPlateDetector()
    rects = detector.detect_plates(image_bgr)
    if not rects:
        h, w = image_bgr.shape[:2]
        return None, None, (0, 0, w, h)

    best = rects[0]
    crop = detector.crop_and_rectify(image_bgr, best)
    enhanced = enhance_for_ocr(crop)
    return crop, enhanced, best