#!/usr/bin/env python
# -*- coding: utf-8 -*-
"""
Smart Vehicle Detection, Tracking, Counting, ALPR & Traffic Monitoring System V2.
Upgraded with:
- State-of-the-Art YOLO Detection & Class-Agnostic NMS / Deduplication (strictly 1 box per vehicle)
- ByteTrack with Kalman Filtering for persistent ID tracking across overlapping and occlusions
- FastALPR End-to-End License Plate Detection & OCR
- HSV Dominant Color Classification
- Calibrated Speed Estimation and Violation Detection
- Dynamic Video HUD Overlay & Video Recording (.mp4)
- CSV Telemetry Logging
- Direct Local Database Logging (TheTrafficDataBase on SQL Server)
"""

import os
import sys
import argparse
import time

# Ensure project root is in sys.path
ROOT = os.path.dirname(os.path.abspath(__file__))
if ROOT not in sys.path:
    sys.path.insert(0, ROOT)

from traffic_engine import SmartTrafficEngine


def parse_args():
    parser = argparse.ArgumentParser(description="Smart Vehicle Detection, Tracking, and ALPR System V2")
    parser.add_argument("source", nargs="?", default="video.MOV", help="Path to video file or camera index (default: video.MOV)")
    parser.add_argument("--mode", choices=["show", "write", "headless"], default="headless", help="Running mode (default: headless)")
    parser.add_argument("--output", default=None, help="Output annotated video path")
    parser.add_argument("--csv", default="outputs/traffic_measurement.csv", help="CSV export path")
    parser.add_argument("--model", default=None, help="YOLO model path (default: models/yolo11n.pt)")
    parser.add_argument("--conf", type=float, default=0.30, help="Detection confidence threshold (default: 0.30)")
    parser.add_argument("--speed-limit", type=float, default=60.0, help="Speed limit in km/h (default: 60)")
    parser.add_argument("--ppm", type=float, default=8.0, help="Pixels-per-meter for speed estimation (default: 8.0)")
    parser.add_argument("--roi-ratio", type=float, default=0.60, help="ROI line Y ratio (default: 0.60)")
    parser.add_argument("--roi-y", type=float, default=None, help="ROI line Y position in pixels (overrides --roi-ratio)")
    parser.add_argument("--save-video", action="store_true", default=True, help="Save annotated video (default: True)")
    parser.add_argument("--no-video", dest="save_video", action="store_false", help="Disable saving annotated video")
    parser.add_argument("--db", action="store_true", default=True, help="Enable logging to local SQL Server TheTrafficDataBase (default: True)")
    parser.add_argument("--no-db", dest="db", action="store_false", help="Disable database logging")
    parser.add_argument("--max-frames", type=int, default=0, help="Maximum frames to process (0 = all)")
    parser.add_argument("--plate-every", type=int, default=5, help="Plate OCR attempt every N frames (0 = disabled)")
    parser.add_argument("--resize-width", type=int, default=None, help="Resize frame width for processing")
    parser.add_argument("--plate-variant", choices=["auto", "original", "enhanced", "clean", "otsu", "sharp", "gray"], default="original", help="Plate preprocessing variant")
    parser.add_argument("--profile", action="store_true", help="Print performance summary")
    return parser.parse_args()


def main():
    args = parse_args()

    # Resolve source path
    source = args.source
    if isinstance(source, str) and not os.path.isabs(source):
        local_cand = os.path.join(ROOT, source)
        if os.path.exists(local_cand):
            source = local_cand

    # Resolve output path
    output_path = args.output
    if not output_path:
        base_name = os.path.splitext(os.path.basename(str(source)))[0]
        output_path = os.path.join(ROOT, "outputs", f"{base_name}_annotated.mp4")

    # Resolve CSV path
    csv_path = args.csv
    if not os.path.isabs(csv_path):
        csv_path = os.path.join(ROOT, csv_path)

    display = (args.mode == "show")

    print("=" * 65)
    print("   SMART VEHICLE MONITORING, TRACKING & ALPR SYSTEM (V2)")
    print("=" * 65)
    print(f" Source Video:   {source}")
    print(f" Output Video:   {output_path if args.save_video else 'Disabled'}")
    print(f" CSV Telemetry:  {csv_path}")
    print(f" DB Logging:     {'Enabled (TheTrafficDataBase)' if args.db else 'Disabled'}")
    print(f" Speed Limit:    {args.speed_limit} km/h")
    print(f" Max Frames:     {args.max_frames if args.max_frames > 0 else 'All'}")
    print("=" * 65)

    engine = SmartTrafficEngine(
        model_path=args.model,
        speed_limit=args.speed_limit,
        ppm=args.ppm,
        roi_ratio=args.roi_ratio,
        roi_y_override=args.roi_y,
        db_logging=args.db,
        save_output_video=args.save_video,
        output_video_path=output_path,
        csv_path=csv_path,
        plate_every=args.plate_every,
        resize_width=args.resize_width,
        plate_variant=args.plate_variant,
        profile=args.profile
    )

    engine.process_video(
        video_source=source,
        max_frames=args.max_frames,
        display=display
    )


if __name__ == "__main__":
    main()
