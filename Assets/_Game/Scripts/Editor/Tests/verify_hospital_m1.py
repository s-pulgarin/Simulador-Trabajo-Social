"""Static inventory-bounds check. This does not replace Unity EditMode/mesh verification."""
import json
import math
from pathlib import Path

root = Path(__file__).resolve().parents[5]
d = json.loads((root / "Assets/_Art/Layouts/hospital_layout.json").read_text(encoding="utf-8-sig"))
rooms = {r["id"]: r for r in d["rooms"]}
errors = []


def size(e):
    x, y, z = [e["assetSize"][a]*e["scale"][a] for a in "xyz"]
    pitch = math.radians(e.get("rotation", {}).get("x", 0))
    y, z = abs(math.cos(pitch))*y+abs(math.sin(pitch))*z, abs(math.sin(pitch))*y+abs(math.cos(pitch))*z
    yaw = e["yaw"] + e.get("rotation", {}).get("y", 0)
    if e.get("wallMounted") and "Corkboard" in e["id"]: yaw += 90
    a = math.radians(yaw)
    return abs(math.cos(a))*x+abs(math.sin(a))*z, y, abs(math.sin(a))*x+abs(math.cos(a))*z


def rect(e, interaction=False):
    sx, sy, sz = size(e)
    if interaction:
        if e["type"] == "character":
            sx, sz = (1.4, 1) if e.get("anchorKey") == "Npc_elena" else (1, 1)
        else: sx, sz = sx+0.1, sz+0.1
    return e["x"]-sx/2, e["z"]-sz/2, e["x"]+sx/2, e["z"]+sz/2


def overlaps(a, b):
    return a[0] < b[2]-1e-6 and a[2] > b[0]+1e-6 and a[1] < b[3]-1e-6 and a[3] > b[1]+1e-6


def pointdist(p, b):
    return math.hypot(max(b[0]-p[0], 0, p[0]-b[2]), max(b[1]-p[1], 0, p[1]-b[3]))


def segmentdist(b, a, c):
    # All current spawn routes are axis aligned; reject future diagonal routes explicitly.
    assert abs(a[0]-c[0]) < 1e-6 or abs(a[1]-c[1]) < 1e-6
    segment = min(a[0], c[0]), min(a[1], c[1]), max(a[0], c[0]), max(a[1], c[1])
    return math.hypot(max(b[0]-segment[2], segment[0]-b[2], 0),
                      max(b[1]-segment[3], segment[1]-b[3], 0))


lanes = []
for p in d["elements"]:
    if p["type"] != "passage": continue
    r = rooms[p["room"]]
    if abs(math.sin(math.radians(p["yaw"]))) < .01:
        z = p["z"] if abs(p["z"]-r["z0"]) < .01 else p["z"]-2
        lane = p["x"]-.9, z, p["x"]+.9, z+2
    else:
        x = p["x"] if abs(p["x"]-r["x0"]) < .01 else p["x"]-2
        lane = x, p["z"]-.9, x+2, p["z"]+.9
    lanes.append((p, r, lane))

for e in d["elements"]:
    if e["type"] not in ("prop", "character"): continue
    r = rooms[e["room"]]
    b = rect(e, e["type"] == "character")
    if b[0] < r["x0"]-1e-5 or b[2] > r["x1"]+1e-5 or b[1] < r["z0"]-1e-5 or b[3] > r["z1"]+1e-5:
        errors.append(e["id"]+": room bounds")
    if e.get("asset") and not (root/e["asset"]).exists(): errors.append(e["id"]+": missing asset")
    kinds = []
    if e["type"] == "prop" and e["y"] < 1.9: kinds.append(("prop", rect(e)))
    if e.get("anchorKey"): kinds.append(("anchor", rect(e, True)))
    for kind, b in kinds:
        for p, room, lane in lanes:
            if overlaps(b, lane): errors.append(e["id"]+": "+kind+" lane "+p["id"])
            if room.get("locationId"):
                start = room["spawn"]["x"], room["spawn"]["z"]
                if segmentdist(b, start, (p["x"], p["z"])) < .5-1e-6:
                    errors.append(e["id"]+": "+kind+" spawn route")
        for room in rooms.values():
            if room.get("locationId") and pointdist((room["spawn"]["x"],room["spawn"]["z"]),b) < .5-1e-6:
                errors.append(e["id"]+": "+kind+" spawn")
    sx, sy, sz = size(e)
    if e["room"] == "corridor" and e["y"] < 2.2 and e["x"]-sx/2 < 16 and e["x"]+sx/2 > 1 and e["z"]+sz/2 > .3 and e["z"]-sz/2 < 1.7:
        errors.append(e["id"]+": corridor circulation")

doctor = next(e for e in d["elements"] if e.get("anchorKey") == "Npc_doctor")
for e in d["elements"]:
    if e["type"] != "prop" or e["room"] != doctor["room"] or size(e)[1] <= .3: continue
    distance = pointdist((doctor["x"],doctor["z"]),rect(e))
    minimum = .6 if e["asset"].endswith("/SM_LPI_Office_Desk_01.prefab") else .8
    if distance < minimum-.001: errors.append(e["id"]+f": doctor distance {distance:.3f}")

assert len({e["id"] for e in d["elements"]}) == len(d["elements"])
for e in d["elements"]:
    if e.get("supportId"):
        assert any(s["id"] == e["supportId"] and s["room"] == e["room"] for s in d["elements"])
print("Static inventory check:", len(d["elements"]), "elements;", len(lanes), "lanes;", len(errors), "errors")
for error in errors: print(error)
raise SystemExit(bool(errors))
