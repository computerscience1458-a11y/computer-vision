#!/usr/bin/env python
# -*- coding: utf-8 -*-
"""
Vehicle Detection Main Entry Point.
Directs execution to the modernized, high-performance SmartTrafficEngine.
Supports full detection, ByteTrack tracking, FastALPR plate recognition,
video annotation, CSV export, and SQL Server database logging.
"""

import sys
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
if ROOT not in sys.path:
    sys.path.insert(0, ROOT)

from vehicle_detection_v2 import main

if __name__ == "__main__":
    main()
