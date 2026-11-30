"""Generates data/world/mundo.json: the single, growing world map of Ravenscape.

There is only ONE map. It grows region by region as the game is polished
(docs/PLANO_DO_PROJETO.md, section 5). Until a map editor exists, this script is the
source of the layout: change it, run it, then run tools/validar-dados.cmd.

Region 1 (Patch 2.5), 256 x 256 tiles:
  centre: medieval village around a stone square
  north:  forest (pines; ash grove to the north-east; red cedars to the north-west)
  east:   quarries (copper, tin, iron)
  south:  river with sandy banks and two bridges
  beyond the river: the wilderness, behind a broken line of standing stones

Run: python tools/gerar_mundo.py
"""
import json
import pathlib
import random

SIZE = 256
rng = random.Random(1987)  # Fixed seed: the same layout every run.

grid = [["." for _ in range(SIZE)] for _ in range(SIZE)]
objects = []
taken = set()
buildings = []
decorations = []


def set_tile(x, z, symbol):
    if 0 <= x < SIZE and 0 <= z < SIZE:
        grid[z][x] = symbol


def fill(x0, z0, x1, z1, symbol, only_on=None):
    for z in range(z0, z1 + 1):
        for x in range(x0, x1 + 1):
            if only_on is None or grid[z][x] in only_on:
                set_tile(x, z, symbol)


def place(type_id, x, z):
    if grid[z][x] not in (".", "d", "w", "f") or (x, z) in taken:
        return False
    taken.add((x, z))
    objects.append({"type": type_id, "x": x, "z": z})
    return True


def house(x, z, w, h, door_side, style):
    """Stone walls with a single door; wooden floor inside. Roof is drawn by the client."""
    for xx in range(x, x + w):
        set_tile(xx, z, "#")
        set_tile(xx, z + h - 1, "#")
    for zz in range(z, z + h):
        set_tile(x, zz, "#")
        set_tile(x + w - 1, zz, "#")
    fill(x + 1, z + 1, x + w - 2, z + h - 2, "=")
    door = {
        "N": (x + w // 2, z),
        "S": (x + w // 2, z + h - 1),
        "W": (x, z + h // 2),
        "E": (x + w - 1, z + h // 2),
    }[door_side]
    set_tile(*door, "D")
    # A torch on the wall beside the door, hanging outwards.
    dx, dz = door
    torch, facing = {
        "N": ((dx - 1, dz), "north"),
        "S": ((dx - 1, dz), "south"),
        "W": ((dx, dz - 1), "west"),
        "E": ((dx, dz - 1), "east"),
    }[door_side]
    decorations.append({"type": "wall_torch", "x": torch[0], "z": torch[1], "facing": facing})
    buildings.append({"x": x, "z": z, "width": w, "height": h, "style": style})


# --- Ground ---------------------------------------------------------------
# Map border.
for i in range(SIZE):
    for tile in ((i, 0), (i, SIZE - 1), (0, i), (SIZE - 1, i)):
        set_tile(*tile, "#")

# River across the south, with sandy banks.
fill(1, 182, SIZE - 2, 183, "s")
fill(1, 184, SIZE - 2, 189, "~")
fill(1, 190, SIZE - 2, 191, "s")

# Forest floor (moss and needles) across the north, fading into grass along a ragged edge.
# A hash, not rng: the random draws of everything below stay the same.
for z in range(1, 83):
    for x in range(1, SIZE - 1):
        fade = (82 - z) / 12.0  # 1 deep in the forest, 0 at its southern edge
        if fade >= 1.0 or ((x * 73856093) ^ (z * 19349663)) % 100 < fade * 100:
            set_tile(x, z, "f")

# Quarry floor to the east.
fill(176, 96, 246, 170, "d")

# Wilderness beyond the river: dark ground.
fill(1, 206, SIZE - 2, SIZE - 2, "w")

# Main roads (3 wide) crossing at the village; wooden bridges over the river.
fill(127, 4, 129, 250, ",")
fill(4, 127, 250, 129, ",")
fill(127, 182, 129, 191, "=")
fill(60, 182, 62, 191, "=")
fill(60, 150, 62, 181, ",")
fill(60, 192, 62, 204, ",")
fill(60, 150, 126, 152, ",")

# Village square.
fill(114, 112, 142, 142, ":")

# --- Village (9 medieval buildings around the square) ---------------------
house(104, 100, 10, 8, "S", "timber_house")
house(116, 99, 9, 8, "S", "stone_house")
house(132, 98, 10, 9, "S", "timber_house")
house(146, 100, 9, 9, "S", "thatched_cottage")
house(101, 116, 9, 8, "E", "timber_house")
house(147, 116, 9, 8, "W", "stone_house")
house(103, 136, 10, 8, "N", "thatched_cottage")
house(132, 145, 9, 8, "N", "timber_house")
house(146, 136, 10, 9, "N", "timber_house")

# Lamp posts: the four corners of the square and one by each road into it. A post blocks its
# tile like any wall (decorations only change the look).
for x, z in [(115, 113), (141, 113), (115, 141), (141, 141),
             (126, 111), (130, 143), (113, 126), (143, 130)]:
    set_tile(x, z, "#")
    decorations.append({"type": "lamp_post", "x": x, "z": z})

# --- Wilderness border: a broken line of standing stones ------------------
for x in range(1, SIZE - 1):
    if x % 9 not in (0, 1, 2):  # Gaps let players (and later bots) cross on purpose.
        set_tile(x, 205, "#")
fill(126, 205, 130, 205, ",")  # The main road always crosses.
# A few ruined wall pieces deeper in the wild.
for x0, z0 in [(40, 222), (90, 235), (170, 220), (210, 240)]:
    for i in range(rng.randint(3, 6)):
        set_tile(x0 + i, z0, "#")
    # Someone keeps a torch burning on each ruin.
    decorations.append({"type": "wall_torch", "x": x0, "z": z0, "facing": "south"})

# --- Objects ---------------------------------------------------------------
def scatter(type_id, x0, z0, x1, z1, chance):
    for z in range(z0, z1 + 1):
        for x in range(x0, x1 + 1):
            if rng.random() < chance:
                place(type_id, x, z)


# Forest to the north: cedars north-west, ash north-east, pines everywhere else.
scatter("tree_red_cedar", 4, 4, 70, 50, 0.035)
scatter("tree_ash", 176, 4, 250, 60, 0.035)
scatter("tree_pine", 4, 4, 250, 80, 0.022)
# Fields between forest and village: a few pines close to town for beginners.
scatter("tree_pine", 90, 82, 170, 95, 0.02)
# Quarries: tight clusters so players move between rocks.
scatter("rock_copper", 182, 102, 196, 116, 0.12)
scatter("rock_tin", 200, 102, 214, 116, 0.12)
scatter("rock_iron", 214, 130, 240, 160, 0.07)
# Some pines south of the river, by the wilderness edge.
scatter("tree_pine", 4, 192, 250, 203, 0.01)
# Deep forest: the heart of the north grows thicker, so it reads as a forest and not a park.
# Last on purpose: earlier scatters keep the same random draws, so the rest of the map is unchanged.
scatter("tree_pine", 4, 4, 250, 55, 0.028)

data = {
    "id": "mundo",
    "name": "Ravenscape",
    "defaultAtmosphere": "fields",
    "legend": {
        ".": "floor:grass",
        ",": "floor:path",
        ":": "floor:stone",
        "s": "floor:sand",
        "d": "floor:dirt",
        "f": "floor:forest",
        "w": "floor:wild",
        "=": "floor:wood",
        "#": "wall",
        "D": "door",
        "~": "water",
    },
    "playerSpawn": {"x": 124, "z": 120},
    "bots": [
        {"id": "bot_bruna", "name": "Bruna", "x": 136, "z": 132,
         "wanderRadius": 10, "minIdleTicks": 3, "maxIdleTicks": 12},
        {"id": "bot_tome", "name": "Tomé", "x": 128, "z": 70,
         "wanderRadius": 12, "minIdleTicks": 2, "maxIdleTicks": 8},
        {"id": "bot_iara", "name": "Iara", "x": 205, "z": 122,
         "wanderRadius": 10, "minIdleTicks": 4, "maxIdleTicks": 15},
    ],
    # Later regions win where they overlap. Names are provisional until the content catalog.
    "regions": [
        {"id": "floresta_norte", "name": "Floresta do Norte", "atmosphere": "forest",
         "x": 1, "z": 1, "width": 254, "height": 82},
        {"id": "pedreiras", "name": "Pedreiras do Leste", "atmosphere": "fields",
         "x": 172, "z": 92, "width": 83, "height": 84},
        {"id": "vila_inicial", "name": "Vila Inicial", "atmosphere": "city",
         "x": 96, "z": 92, "width": 66, "height": 64},
        {"id": "terra_selvagem", "name": "Terra Selvagem", "atmosphere": "wild",
         "x": 1, "z": 206, "width": 254, "height": 49, "wilderness": True},
    ],
    "rows": ["".join(row) for row in grid],
    "buildings": buildings,
    "decorations": decorations,
    "objects": objects,
}

out = pathlib.Path(__file__).resolve().parent.parent / "data" / "world" / "mundo.json"
out.write_text(json.dumps(data, ensure_ascii=False, indent=1) + "\n", encoding="utf-8")
counts = {}
for o in objects:
    counts[o["type"]] = counts.get(o["type"], 0) + 1
print(f"Wrote {out} ({SIZE}x{SIZE}, {len(buildings)} buildings, {len(decorations)} decorations, objects: {counts})")
