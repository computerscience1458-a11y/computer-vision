import cv2
import os

def extract_frames(path, outdir, count=6):
    os.makedirs(outdir, exist_ok=True)
    cap = cv2.VideoCapture(path)
    if not cap.isOpened():
        print(f"Cannot open {path}"); return
    nframes = int(cap.get(cv2.CAP_PROP_FRAME_COUNT))
    idxs = [int(i * nframes / count) for i in range(count)]
    saved = 0; fi = 0
    while True:
        ret, frame = cap.read()
        if not ret: break
        if fi in idxs and saved < count:
            cv2.imwrite(os.path.join(outdir, f"full_f{fi:04d}.jpg"), frame)
            saved += 1
        fi += 1
    cap.release()
    print(f"Extracted {saved} frames to {outdir}")

extract_frames("video_output.avi", "_full_frames")
