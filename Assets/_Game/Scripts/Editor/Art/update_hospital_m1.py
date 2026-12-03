"""Idempotent M1 hospital layout correction; never touches Home or Unity assets."""
import json
import math
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
PATH = ROOT / "Assets/_Art/Layouts/hospital_layout.json"
layout = json.loads(PATH.read_text(encoding="utf-8-sig"))
removed = {
    "medical_station_wall_sink_91",
    "elena_room_wheelchair_73",
    "elena_room_SM_LPI_Seat_Armchair_01_76",
    "elena_room_SM_LPI_Plant_Succulent_01_81",
    "corridor_SM_LPI_Plant_Succulent_01_112",  # no support on this wall
}
layout["elements"] = [e for e in layout["elements"] if e["id"] not in removed]
items = {e["id"]: e for e in layout["elements"]}


def edit(key, **values):
    items[key].update(values)


def face(key, x, z):
    e = items[key]
    e["faceTarget"] = {"x": x, "z": z}
    e["yaw"] = math.degrees(math.atan2(x - e["x"], z - e["z"])) % 360


face("office_SM_LPI_Office_ChairTask_01_47", 7.3, 4.25)
face("office_SM_LPI_Seat_Chair_01_59", 10.9, 2.95)
face("office_SM_LPI_Seat_Chair_01_60", 10.9, 2.95)
edit("medical_station_SM_LPI_Office_ChairTask_01_89", z=4.94)
face("medical_station_SM_LPI_Office_ChairTask_01_89", 16.7, 4.25)
edit("medical_station_ecg_cart_86", x=17.58, z=5.5, yaw=270)
edit("medical_station_defibrillator_87", x=17.58, z=5.5, yaw=270,
     supportId="medical_station_ecg_cart_86")
edit("corridor_waiting_bench_109", yaw=270)
edit("elena_room_Character 01_82", yaw=90)
edit("elena_room_hospital_bed_68", scale={"x": 1, "y": 0.97, "z": 1})
edit("elena_room_waiting_chair_74", x=8.0, z=-4.8)
edit("elena_room_waiting_chair_75", x=9.05, z=-4.8)
face("elena_room_waiting_chair_74", 7.35, -3)
face("elena_room_waiting_chair_75", 7.35, -3)
edit("elena_room_bedside_table_69", x=6.78, z=-4.0, yaw=0)
# Monitor footprint becomes smaller than the nightstand surface, retaining plausible height.
edit("elena_room_heart_monitor_70", x=6.78, z=-4.0, y=0.64, yaw=0,
     scale={"x": 0.8, "y": 0.8, "z": 0.8}, supportId="elena_room_bedside_table_69")
edit("elena_room_oxygen_tank_72", x=6.4, z=-5.55, yaw=0)
edit("elena_room_medicine_cabinet_77", yaw=270)
edit("medical_station_medicine_cabinet_84", yaw=180)
edit("medical_station_medicine_cabinet_85", yaw=180)
edit("office_File Cabinet (Large)_61", yaw=180)
edit("office_File Cabinet (Small)_62", yaw=180)
# Separate cupboard and chair at the back of the office.
edit("office_File Cabinet (Small)_62", x=8.05, z=5.65)
edit("office_SM_LPI_Plant_SnakePlant_01_67", x=11.5, z=5.5)
# Bin and indoor plant were intersecting the desk / waiting chair.
edit("office_SM_LPI_Office_Wastebasket_01_65", x=6.55, z=3.85)
edit("reception_SM_LPI_Plant_FiddleLeaf_01_104", x=5.55, z=3.9)
face("reception_wheelchair_106", 3.7, 4.6)
for key in ("reception_waiting_bench_99", "reception_waiting_bench_100"):
    edit(key, yaw=90)
for key in ("reception_waiting_chair_101", "reception_waiting_chair_102", "reception_waiting_chair_103"):
    edit(key, yaw=0)

supports = {
    "office_SM_LPI_Office_Desk_01_46": ["office_Phone_48", "office_SM_LPI_Light_Desk_01_49",
        "office_SM_LPI_Ware_Mug_01_50", "office_Paper Stack_51", "office_k6_documents"],
    "office_SM_LPI_Table_Dining_01_52": ["office_Folder_53", "office_Clipboard_54",
        "office_Binder (Blue)_55", "office_Paper Stack_56"],
    "office_Paper Stack_56": ["office_Folder_57"],
    "medical_station_SM_LPI_Office_Desk_01_88": ["medical_station_Clipboard_90"],
    "reception_reception_desk_98": ["reception_k6_phone", "reception_k6_clipboard"],
    "office_k6_shelf": ["office_k6_binder_0", "office_k6_binder_1"],
}
for support, children in supports.items():
    for child in children:
        edit(child, supportId=support)

# Corkboard native thickness lies on X: +90 asset offset, +90 wall-facing yaw.
edit("office_Corkboard_63", yaw=90)
wall_tokens = ("hand_sanitizer", "first_aid_kit", "eye_chart", "sharps_bin", "wall_sink",
               "Extinguisher", "Corkboard", "Whiteboard", "Pinboard")
rooms = {r["id"]: r for r in layout["rooms"]}
for e in layout["elements"]:
    if e["type"] != "prop" or not any(t in e["id"] for t in wall_tokens):
        continue
    e["wallMounted"] = True
    r = rooms[e["room"]]
    distances = [abs(e["x"]-r["x0"]), abs(e["x"]-r["x1"]),
                 abs(e["z"]-r["z0"]), abs(e["z"]-r["z1"])]
    wall = distances.index(min(distances))
    e["yaw"] = [90, 270, 0, 180][wall]
    if "hand_sanitizer" in e["id"]: e["y"] = 1.2
    if "sharps_bin" in e["id"]: e["y"] = 1.1
    if "first_aid_kit" in e["id"]: e["y"] = 1.4
    if "Extinguisher" in e["id"]: e["scale"] = dict.fromkeys("xyz", 0.9)
    yaw = e["yaw"] + (90 if "Corkboard" in e["id"] else 0)
    x, y, z = [e["assetSize"][a]*e["scale"][a] for a in "xyz"]
    angle = math.radians(yaw)
    sx = abs(math.cos(angle))*x + abs(math.sin(angle))*z
    sz = abs(math.sin(angle))*x + abs(math.cos(angle))*z
    inset = layout["wallThickness"]/2 + 0.005
    if wall == 0: e["x"] = r["x0"] + inset + sx/2
    if wall == 1: e["x"] = r["x1"] - inset - sx/2
    if wall == 2: e["z"] = r["z0"] + inset + sz/2
    if wall == 3: e["z"] = r["z1"] - inset - sz/2

note = " M1: yaw denotes functional front; faceTarget overrides yaw; supportId uses real top bounds."
if note not in layout["notes"]:
    layout["notes"] += note
PATH.write_text(json.dumps(layout, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print(f"M1: {len(items)} elements; {len(removed)} removed; only hospital layout written.")
