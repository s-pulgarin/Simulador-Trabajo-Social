"""Reapply L2 support/facing metadata without changing the L1 floor plan or case content."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
path = ROOT / "Assets/_Art/Layouts/home_layout.json"
layout = json.loads(path.read_text(encoding="utf-8-sig"))
items = {item["id"]: item for item in layout["elements"]}
for child, support in {
    "television": "tv_unit",
    "family_photo": "side_table",
    "bread_basket": "dining_table",
    "coffee_mug": "dining_table",
    "kettle": "dining_table",
    "worktop": "counter",
    "hob": "worktop",
}.items():
    items[child]["supportId"] = support
for name in ("living_picture", "clock", "bed_picture", "bath_mirror"):
    items[name]["wallMounted"] = True
items["Npc_joaquin"]["faceTarget"] = {"x": 6.25, "z": 3.1}
items["Npc_neighbor"]["faceTarget"] = {"x": 2.5, "z": -1.4}
path.write_text(json.dumps(layout, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print("Home L2: supports and facing metadata applied; positions/routes unchanged.")
