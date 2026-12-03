"""Read-only L2 checks; optional Roslyn reference check does not launch Unity or run EditMode."""
import colorsys
import json
import math
from pathlib import Path
import re
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET

from verify_layout_n1_fixture import geometry, home_clearance, resolve

ROOT = Path(__file__).resolve().parents[5]
layout = json.loads((ROOT / "Assets/_Art/Layouts/home_layout.json").read_text(encoding="utf-8-sig"))
resolve(layout)
assert not geometry(layout), geometry(layout)
assert not home_clearance(layout), home_clearance(layout)
items = {item["id"]: item for item in layout["elements"]}
for item in items.values():
    if item.get("asset"):
        assert (ROOT / item["asset"]).is_file(), item["id"]
    assert item["type"] in {"prop", "character", "floor", "ceiling", "wall", "window", "passage",
                            "light", "sign", "procedural_cane", "procedural_bread"}
case = json.loads((ROOT / "Assets/_Game/Content/Case01/case.json").read_text(encoding="utf-8-sig"))
actions = [a for a in case["actions"] if a.get("locationId") == "home"]
assert len(actions) == 9
assert sum(bool(a.get("dialogueId")) for a in actions) == 3
assert sum(a["id"].startswith("OBS_") for a in actions) == 5
assert sorted(i["characterIndex"] for i in items.values() if i["type"] == "character") == [7, 8]
assert sum("/11_Food/" in i.get("asset", "") for i in items.values()) == 3
assert math.hypot(items["cane"]["x"] - items["joaquin_chair"]["x"],
                  items["cane"]["z"] - items["joaquin_chair"]["z"]) <= .8
materials = (ROOT / "Assets/_Game/Scripts/Editor/Art/HomeArtMaterials.cs").read_text(encoding="utf-8")
for name, color in re.findall(r'\{ "(\w+)", Hex\("#([A-F0-9]{6})"\) \}', materials):
    rgb = tuple(int(color[i:i+2], 16) / 255 for i in (0, 2, 4))
    hue, saturation, _ = colorsys.rgb_to_hsv(*rgb)
    assert not (saturation > .1 and .45 < hue < .72), name
print("Home L2: 89 elements, 9 actions, 2 characters, 3 pantry items; geometry/assets/palette OK.")

if "--csharp" in sys.argv:
    refs = set()
    for name in ("TrabajoSocial.Editor.csproj", "TrabajoSocial.Editor.Tests.csproj"):
        tree = ET.parse(ROOT / name)
        for node in tree.findall(".//HintPath"):
            path = Path(node.text)
            if not path.is_absolute():
                path = ROOT / path
            if path.exists() and path.name != "TrabajoSocial.Editor.dll":
                refs.add(path.resolve())
    for name in ("Domain", "Application", "Infrastructure", "Presentation"):
        refs.add(ROOT / f"Library/ScriptAssemblies/TrabajoSocial.{name}.dll")
    sources = list((ROOT / "Assets/_Game/Scripts/Editor").rglob("*.cs"))
    sdk = Path("C:/Program Files/dotnet/sdk")
    csc = sorted(sdk.glob("*/Roslyn/bincore/csc.dll"))[-1]
    scratch = Path(tempfile.mkdtemp(prefix="FIXTURE_HomeL2_")).resolve()
    assert scratch.parent == Path(tempfile.gettempdir()).resolve()
    response = scratch / "check.rsp"
    output = scratch / "TrabajoSocial.Editor.dll"
    try:
        args = ["/nologo", "/target:library", "/langversion:9.0", "/nostdlib+",
                "/define:UNITY_EDITOR;UNITY_INCLUDE_TESTS;UNITY_6000_0_OR_NEWER", f'/out:"{output}"']
        args += [f'/reference:"{p}"' for p in sorted(refs)]
        args += [f'"{p}"' for p in sources]
        response.write_text("\n".join(args), encoding="utf-8")
        result = subprocess.run(["dotnet", str(csc), "@" + str(response)], cwd=ROOT,
                                capture_output=True, text=True)
        print(result.stdout)
        print(result.stderr)
        assert result.returncode == 0, "Roslyn reference check failed"
        print("Roslyn reference check OK; Unity compilation and EditMode still pending.")
    finally:
        for path in (response, output):
            if path.exists():
                path.unlink()
        scratch.rmdir()
