"""N1 static geometry regression, not a substitute for Unity EditMode or mesh tests."""
import copy
import json
import math
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]


def vector(value):
    return tuple(value.get(axis, 0) for axis in "xyz")


def position(item):
    return vector(item)


def resolve(layout, phantom=False):
    rooms = {room["id"]: room for room in layout["rooms"]}
    for item in layout["elements"]:
        if item.get("wallMounted"):
            room = rooms[item["room"]]
            distances = [abs(item["x"] - room["x0"]), abs(item["x"] - room["x1"]),
                         abs(item["z"] - room["z0"]), abs(item["z"] - room["z1"])]
            item["yaw"] = [90, 270, 0, 180][distances.index(min(distances))]
        target = item.get("faceTarget", {"x": 0, "z": 0} if phantom else None)
        if target is not None:
            dx, dz = target["x"] - item["x"], target["z"] - item["z"]
            if dx * dx + dz * dz >= 0.000001:
                item["yaw"] = math.degrees(math.atan2(dx, dz)) % 360


def size(item):
    dims = vector(item.get("assetSize", {}))
    scale = vector(item.get("scale", dict.fromkeys("xyz", 1)))
    pitch, roll = [math.radians(item.get("rotation", {}).get(axis, 0)) for axis in ("x", "z")]
    yaw = item.get("yaw", 0) + item.get("rotation", {}).get("y", 0)
    if item.get("wallMounted") and Path(item.get("asset", "")).stem == "Corkboard":
        yaw += 90
    yaw = math.radians(yaw)
    result = [0, 0, 0]
    for index in range(3):
        v = [0, 0, 0]
        v[index] = dims[index] * scale[index]
        x, y, z = v
        x, y = math.cos(roll) * x - math.sin(roll) * y, math.sin(roll) * x + math.cos(roll) * y
        y, z = math.cos(pitch) * y - math.sin(pitch) * z, math.sin(pitch) * y + math.cos(pitch) * z
        x, z = math.cos(yaw) * x + math.sin(yaw) * z, -math.sin(yaw) * x + math.cos(yaw) * z
        result = [a + abs(b) for a, b in zip(result, (x, y, z))]
    return tuple(result)


def box(center, dims):
    return tuple(c - s / 2 for c, s in zip(center, dims)), tuple(c + s / 2 for c, s in zip(center, dims))


def interaction(item):
    dims = vector(item.get("interactionSize", {}))
    if sum(s * s for s in dims) > 0:
        offset = vector(item.get("interactionOffset", {}))
        return box(tuple(a + b for a, b in zip(position(item), offset)), dims)
    if item["type"] == "character":
        seated = item.get("anchorKey") == "Npc_elena"
        return box((item["x"], item["y"] + (1.25 if seated else .9), item["z"]),
                   (1.4, 1.2, 1) if seated else (1, 1.8, 1))
    sx, sy, sz = size(item)
    return box((item["x"], item["y"] + sy / 2, item["z"]), (sx + .1, max(1, sy + .1), sz + .1))


def physical(item):
    sx, sy, sz = size(item)
    bounds = box((item["x"], item["y"] + sy / 2, item["z"]), (sx, sy, sz))
    if item["type"] == "character":
        return interaction(item)
    if item.get("anchorKey"):
        other = interaction(item)
        return tuple(min(a, b) for a, b in zip(bounds[0], other[0])), tuple(
            max(a, b) for a, b in zip(bounds[1], other[1]))
    return bounds


def rect(bounds):
    return bounds[0][0], bounds[0][2], bounds[1][0], bounds[1][2]


def overlaps(a, b):
    return a[0] < b[2] and a[2] > b[0] and a[1] < b[3] and a[3] > b[1]


def point_distance(bounds, point):
    return math.hypot(max(bounds[0] - point[0], 0, point[0] - bounds[2]),
                      max(bounds[1] - point[2], 0, point[2] - bounds[3]))


def segment_distance(bounds, start, end):
    count = max(1, math.ceil(math.dist(start, end) / .02))
    return min(point_distance(bounds, tuple(a + (b - a) * i / count for a, b in zip(start, end)))
               for i in range(count + 1)) - .01


def contains(room, x, z):
    # Unity evaluates these coordinates as float32, including contact with the room boundary.
    x, z = (struct.unpack("f", struct.pack("f", value))[0] for value in (x, z))
    return room["x0"] <= x <= room["x1"] and room["z0"] <= z <= room["z1"]


def near(a, b):
    return abs(a - b) < .001


def geometry(layout):
    errors = []
    rooms = {r["id"]: r for r in layout["rooms"]}
    passages = [e for e in layout["elements"] if e["type"] == "passage"]
    for item in layout["elements"]:
        room = rooms[item["room"]]
        if item.get("asset") and not (ROOT / item["asset"]).is_file():
            errors.append(item["id"] + ": missing asset")
        if item["type"] == "passage":
            horizontal = abs(math.sin(math.radians(item["yaw"]))) < .01
            on_wall = any(near(item["z"] if horizontal else item["x"], room[key])
                          for key in (("z0", "z1") if horizontal else ("x0", "x1")))
            if item.get("openingWidth", 0) > 0:
                valid = on_wall and .9 <= item["openingWidth"] <= item["assetSize"]["x"] * item["scale"]["x"]
                valid = valid and 1.9 <= item["openingHeight"] <= layout["ceilingHeight"]
            else:
                coordinate = item["x"] if horizontal else item["z"]
                lo, hi = (room["x0"], room["x1"]) if horizontal else (room["z0"], room["z1"])
                grid = (coordinate - layout["moduleSize"] / 2) / layout["moduleSize"]
                valid = (on_wall and near(item["yaw"] / 90, round(item["yaw"] / 90)) and
                         coordinate - 1 >= lo and coordinate + 1 <= hi and near(grid, round(grid)))
            if not valid:
                errors.append(item["id"] + ": invalid passage")
        if item["type"] not in ("prop", "character", "procedural_cane"):
            continue
        dims = size(item)
        if item["type"] == "character":
            bounds = interaction(item)
            dims = tuple(b - a for a, b in zip(*bounds))
        sx, sy, sz = dims
        if not (contains(room, item["x"] - sx / 2, item["z"] - sz / 2) and
                contains(room, item["x"] + sx / 2, item["z"] + sz / 2)):
            errors.append(item["id"] + ": room bounds")
        for passage in passages:
            if layout.get("scene") == "Home" and (item["y"] >= 1.9 or size(item)[1] <= .08):
                continue
            horizontal = abs(math.sin(math.radians(passage["yaw"]))) < .01
            width = passage.get("openingWidth", 0) or layout["passageWidth"]
            hx, hz = (width / 2, .6) if horizontal else (.6, width / 2)
            if abs(item["x"] - passage["x"]) < hx + sx / 2 and abs(item["z"] - passage["z"]) < hz + sz / 2:
                errors.append(item["id"] + ": blocked passage " + passage["id"])
    return errors


def home_clearance(layout):
    errors = []
    if not near(layout["ceilingHeight"], 2.6):
        errors.append("ceiling")
    people = [e for e in layout["elements"] if e["type"] == "character"]
    if sorted((p["characterIndex"], p.get("anchorKey")) for p in people) != [(7, "Npc_neighbor"), (8, "Npc_joaquin")]:
        errors.append("characters")
    blockers = [e for e in layout["elements"] if e["y"] < 1.9 and size(e)[1] > .08 and
                e["type"] in ("wall", "prop", "character", "procedural_cane")]
    for passage in (e for e in layout["elements"] if e["type"] == "passage"):
        width = 1 if passage["id"] == "entry" else .9
        lane = passage["x"] - width / 2, passage["z"] - .6, passage["x"] + width / 2, passage["z"] + .6
        for obstacle in blockers:
            if obstacle["type"] != "wall" and overlaps(lane, rect(physical(obstacle))):
                errors.append(obstacle["id"] + ": lane " + passage["id"])
    for item in (e for e in layout["elements"] if e.get("anchorKey")):
        routes = [r for r in layout["routes"] if r["anchorKey"] == item["anchorKey"]]
        if len(routes) != 1 or len(routes[0]["points"]) < 2:
            errors.append(item["id"] + ": missing route")
            continue
        points = [vector(p) for p in routes[0]["points"]]
        assert math.dist(points[0], vector(layout["zones"][0]["spawn"])) <= .01
        bounds = interaction(item)
        eye = tuple(a + b for a, b in zip(points[-1], (0, 1.6, 0)))
        target = tuple(max(lo, min(hi, p)) for lo, hi, p in zip(*bounds, eye))
        if math.dist(eye, target) > 2:
            errors.append(item["id"] + ": reach")
        for i, point in enumerate(points):
            if not any(contains(r, point[0], point[2]) for r in layout["rooms"]):
                errors.append(item["id"] + ": route outside floor")
            for obstacle in blockers:
                if segment_distance(rect(physical(obstacle)), points[max(0, i - 1)], point) < .349:
                    errors.append(item["id"] + ": route blocked by " + obstacle["id"])
        for wall in (e for e in blockers if e["type"] == "wall"):
            low, high = physical(wall)
            t0, t1 = 0, 1 - .01 / max(math.dist(eye, target), .000001)
            for lo, hi, start, end in zip(low, high, eye, target):
                delta = end - start
                if abs(delta) < 1e-10:
                    if not lo <= start <= hi:
                        t1 = -1
                else:
                    a, b = sorted(((lo - start) / delta, (hi - start) / delta))
                    t0, t1 = max(t0, a), min(t1, b)
            if t0 <= t1:
                errors.append(item["id"] + ": sight blocked by " + wall["id"])
    for person in people:
        for prop in layout["elements"]:
            if (prop["type"] in ("prop", "wall") and prop["id"] != person.get("seatId") and
                    prop["y"] < 1.9 and size(prop)[1] > .3):
                footprint = rect(box((prop["x"], 0, prop["z"]), size(prop)))
                if point_distance(footprint, position(person)) < .799:
                    errors.append(person["id"] + ": personal space " + prop["id"])
    return errors


if __name__ == "__main__":
    for name in ("hospital", "home"):
        layout = json.loads((ROOT / f"Assets/_Art/Layouts/{name}_layout.json").read_text(encoding="utf-8-sig"))
        phantom = copy.deepcopy(layout)
        resolve(phantom, phantom=True)
        phantom_errors = geometry(phantom)
        resolve(layout)
        errors = geometry(layout)
        if name == "home":
            errors += home_clearance(layout)
            phantom_errors += home_clearance(phantom)
            blocked = copy.deepcopy(layout)
            blocked["elements"].append(dict(id="FIXTURE_blocker", type="prop", room="open_plan", x=2.5,
                                            y=0, z=2, assetSize=dict.fromkeys("xyz", 1)))
            assert any("FIXTURE_blocker" in e for e in home_clearance(blocked))
            blocked["elements"][-1]["z"] = 0
            assert any("lane entry" in e for e in home_clearance(blocked))
            blocked["ceilingHeight"] = 3
            assert "ceiling" in home_clearance(blocked)
            blocked["routes"].pop(0)
            assert any("missing route" in e for e in home_clearance(blocked))
        print(f"{name}: {len(errors)} static geometry errors; phantom-target reproduction: {len(phantom_errors)}")
        for error in errors:
            print(error)
        assert phantom_errors, "FIXTURE must reproduce the optional-target regression"
        assert not errors
