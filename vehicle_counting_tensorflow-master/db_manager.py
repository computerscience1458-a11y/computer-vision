import os
import time
from datetime import datetime

try:
    import pyodbc
    _HAS_PYODBC = True
except ImportError:
    pyodbc = None
    _HAS_PYODBC = False


class TrafficDatabaseManager:
    """
    Manages connections and transactions to TheTrafficDataBase on SQL Server.
    Supports Windows Integrated Authentication and SQL Server Authentication.
    """
    def __init__(self, server=None, database="TheTrafficDataBase", user=None, password=None):
        self.server = server or os.environ.get("TRAFFIC_DB_SERVER", r"localhost\SQL2019")
        self.database = database or os.environ.get("TRAFFIC_DB_NAME", "TheTrafficDataBase")
        self.user = user or os.environ.get("TRAFFIC_DB_USER", "")
        self.password = password or os.environ.get("TRAFFIC_DB_PASSWORD", "")
        self.conn = None
        self._connected = False
        self.cached_vehicles = {}   # Plate/ID -> Vehicle_Id
        self.default_violation_id = None
        self.default_province_id = None
        self.default_device_id = None
        self._connect()

    def _connect(self):
        if not _HAS_PYODBC:
            print("[DB] pyodbc is not installed. Database logging will be disabled.")
            return

        conn_candidates = []
        # Try configured server first, then local fallbacks
        servers = [self.server, r"localhost\SQL2019", r".\SQL2019", "localhost", "."]
        drivers = ["{ODBC Driver 17 for SQL Server}", "{SQL Server}"]

        for s in servers:
            for d in drivers:
                if self.user and self.password:
                    conn_candidates.append(
                        f"Driver={d};Server={s};Database={self.database};Uid={self.user};Pwd={self.password};TrustServerCertificate=yes;"
                    )
                else:
                    conn_candidates.append(
                        f"Driver={d};Server={s};Database={self.database};Trusted_Connection=yes;TrustServerCertificate=yes;"
                    )

        for cs in conn_candidates:
            try:
                self.conn = pyodbc.connect(cs, timeout=3)
                self.conn.autocommit = False
                self._connected = True
                print(f"[DB] Successfully connected to database: {self.database}")
                self._load_metadata()
                return
            except Exception:
                continue

        print("[DB] Warning: Could not connect to SQL Server. Detections will still be logged to CSV.")
        self._connected = False

    def is_connected(self):
        return self._connected and self.conn is not None

    def _load_metadata(self):
        if not self.is_connected():
            return
        try:
            cur = self.conn.cursor()
            # 1. Load Speed Violation Id
            cur.execute("SELECT TOP 1 Violation_Id FROM Violation WHERE Violation LIKE N'%سرعة%' OR Violation LIKE '%Speed%' ORDER BY Violation_Id")
            row = cur.fetchone()
            if row:
                self.default_violation_id = int(row[0])
            else:
                cur.execute("SELECT TOP 1 Violation_Id FROM Violation ORDER BY Violation_Id")
                row = cur.fetchone()
                self.default_violation_id = int(row[0]) if row else 8

            # 2. Load Default Province Id
            cur.execute("SELECT TOP 1 Province_Id FROM Province ORDER BY Province_Id")
            row = cur.fetchone()
            self.default_province_id = int(row[0]) if row else 1

            # 3. Load Active Device Id from LoginData
            cur.execute(
                """
                SELECT TOP 1 Device_Id FROM LoginData
                WHERE (Device_Stop = 0 OR Device_Stop IS NULL) AND (IsDeleted = 0 OR IsDeleted IS NULL)
                ORDER BY CASE WHEN DeviceType LIKE N'%مرور%' OR DeviceType LIKE N'%traffic%' THEN 0 ELSE 1 END, Device_Id
                """
            )
            row = cur.fetchone()
            if row:
                self.default_device_id = str(row[0])
            else:
                self.default_device_id = "10006"

            # 4. Cache existing Vehicles
            cur.execute("SELECT Vehicle_Id, VehicleName FROM Vehicle")
            for vid, name in cur.fetchall():
                self.cached_vehicles[str(vid)] = vid
                if name:
                    self.cached_vehicles[name.strip().upper()] = vid

            print(f"[DB] Initialized: Violation_Id={self.default_violation_id}, Province_Id={self.default_province_id}, Device_Id={self.default_device_id}")
        except Exception as e:
            print(f"[DB] Error loading metadata: {e}")

    def match_vehicle_id(self, plate_text):
        if not plate_text or not self.is_connected():
            return None
        clean_text = str(plate_text).strip().upper()
        if clean_text in self.cached_vehicles:
            return self.cached_vehicles[clean_text]
        digits = "".join(ch for ch in clean_text if ch.isdigit())
        if digits and digits in self.cached_vehicles:
            return self.cached_vehicles[digits]
        try:
            cur = self.conn.cursor()
            if digits:
                cur.execute("SELECT TOP 1 Vehicle_Id FROM Vehicle WHERE Vehicle_Id = ?", int(digits))
                row = cur.fetchone()
                if row:
                    vid = int(row[0])
                    self.cached_vehicles[clean_text] = vid
                    return vid
            cur.execute("SELECT TOP 1 Vehicle_Id FROM Vehicle WHERE VehicleName LIKE ?", f"%{clean_text}%")
            row = cur.fetchone()
            if row:
                vid = int(row[0])
                self.cached_vehicles[clean_text] = vid
                return vid
        except Exception:
            pass
        return None

    def log_detection(self, *, frame, track_id, vehicle_type, color, speed_kmh,
                      plate_text=None, plate_conf=0.0, direction="forward",
                      confidence=0.85, source="video", is_violation=False, place="Main Road"):
        if not self.is_connected():
            return None, None

        vehicle_id = self.match_vehicle_id(plate_text)
        violation_id = None
        vv_id = None

        try:
            cur = self.conn.cursor()
            capture_time = datetime.now()

            # If speeding or explicit violation, record in VehicleViolation
            if is_violation:
                violation_id = self.default_violation_id
                # Only insert VehicleViolation if we have a vehicle_id or default to 4 (valid Vehicle_Id in DB)
                v_target = vehicle_id if vehicle_id is not None else 4
                cur.execute(
                    """
                    INSERT INTO VehicleViolation
                        (Violation_Id, Vehicle_Id, ViolationDateTime, ViolationPlace,
                         Province_Id, Device_Id, Violation_Stop)
                    VALUES (?, ?, ?, ?, ?, ?, 0)
                    """,
                    violation_id,
                    v_target,
                    capture_time,
                    place,
                    self.default_province_id,
                    self.default_device_id
                )
                cur.execute("SELECT CAST(SCOPE_IDENTITY() AS BIGINT)")
                res = cur.fetchone()
                if res and res[0] is not None:
                    vv_id = int(res[0])
                    # Audit log
                    try:
                        cur.execute(
                            "INSERT INTO Log (Device_Id, CreatedRecord, TableName, Province_Id, LogDateTime) VALUES (?, ?, ?, ?, ?)",
                            self.default_device_id,
                            str(vv_id),
                            "VehicleViolation",
                            str(self.default_province_id),
                            capture_time.strftime("%Y-%m-%d")
                        )
                    except Exception:
                        pass

            # Log to VehicleDetectionLog
            detection_log_id = None
            cur.execute(
                """
                IF OBJECT_ID('dbo.VehicleDetectionLog','U') IS NOT NULL
                INSERT INTO VehicleDetectionLog
                    (VehicleViolation_Id, Frame, CaptureTime, TrackId, Vehicle_Id,
                     PlateText, PlateConfidence, VehicleType, Color, SpeedKmh,
                     Direction, Confidence, Source, IsViolation)
                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
                """,
                vv_id,
                int(frame) if frame is not None else None,
                capture_time,
                int(track_id) if track_id is not None else None,
                vehicle_id,
                str(plate_text) if plate_text else None,
                float(plate_conf) if plate_conf else 0.0,
                str(vehicle_type) if vehicle_type else None,
                str(color) if color else None,
                float(speed_kmh) if speed_kmh is not None else None,
                str(direction) if direction else None,
                float(confidence) if confidence is not None else None,
                str(source) if source else None,
                1 if is_violation else 0
            )

            cur.execute("SELECT CAST(SCOPE_IDENTITY() AS BIGINT)")
            log_res = cur.fetchone()
            if log_res and log_res[0] is not None:
                detection_log_id = int(log_res[0])

            self.conn.commit()
            return vv_id, vehicle_id, detection_log_id
        except Exception as e:
            try:
                self.conn.rollback()
            except Exception:
                pass
            print(f"[DB] Error logging detection for track #{track_id}: {e}")
            return None, None, None

    def update_detection_plate(self, log_id, plate_text, plate_conf):
        if not self.is_connected() or not log_id or not plate_text:
            return
        try:
            vehicle_id = self.match_vehicle_id(plate_text)
            cur = self.conn.cursor()
            cur.execute(
                """
                UPDATE VehicleDetectionLog
                SET PlateText = ?, PlateConfidence = ?, Vehicle_Id = COALESCE(?, Vehicle_Id)
                WHERE Id = ?
                """,
                str(plate_text),
                float(plate_conf),
                vehicle_id,
                int(log_id)
            )
            self.conn.commit()
        except Exception as e:
            try:
                self.conn.rollback()
            except Exception:
                pass

    def close(self):
        if self.conn:
            try:
                self.conn.close()
            except Exception:
                pass
            self.conn = None
            self._connected = False
