"""Generates data/world/mundo.json: the single, growing world map of Ravenscape.

There is only ONE map. It grows region by region as the game is polished
(docs/PLANO_DO_PROJETO.md, section 5). Until a map editor exists, this script is the
source of the layout: change it, run it, then run tools/validar-dados.cmd.

Run: python tools/gerar_mundo.py
"""
import json
import pathlib

SIZE = 64
grid = [["." for _ in range(SIZE)] for _ in range(SIZE)]


def wall(x, z):
    grid[z][x] = "#"


def door(x, z):
    grid[z][x] = "D"


def house(x0, z0, x1, z1, door_at):
    for x in range(x0, x1 + 1):
        wall(x, z0)
        wall(x, z1)
    for z in range(z0, z1 + 1):
        wall(x0, z)
        wall(x1, z)
    door(*door_at)


def place(type_id, x, z):
    assert grid[z][x] == ".", f"{type_id} at ({x}, {z}) is not on floor"
    key = (x, z)
    assert key not in taken, f"two objects at {key}"
    taken.add(key)
    objects.append({"type": type_id, "x": x, "z": z})


objects = []
taken = set()

# Map border.
for i in range(SIZE):
    wall(i, 0)
    wall(i, SIZE - 1)
    wall(0, i)
    wall(SIZE - 1, i)

# Two houses, each with a single door.
house(10, 10, 20, 18, door_at=(15, 18))
house(40, 8, 52, 16, door_at=(40, 12))

# Long wall splitting north and south; only two doors cross it.
for x in range(1, SIZE - 1):
    wall(x, 40)
door(20, 40)
door(44, 40)

# Pillar field to make paths bend.
for z in range(22, 33, 2):
    for x in range(26, 37, 2):
        wall(x, z)

# Two walls touching only at a corner: nothing may squeeze diagonally through.
for z in range(24, 31):
    wall(8, z)
for z in range(31, 38):
    wall(9, z)

# --- Patch 2: forest to the north, mining to the east (plan, section 5) ---
# Pines in the open north strip, a grove of ash to the north-east, red cedars north-west.
for x in range(24, 39, 3):
    for z in (2, 5):
        place("tree_pine", x + (z % 2), z)
for x, z in [(55, 2), (58, 3), (61, 2), (56, 6), (60, 6), (57, 9)]:
    place("tree_ash", x, z)
for x, z in [(2, 2), (5, 3), (3, 6), (7, 6)]:
    place("tree_red_cedar", x, z)
# A few pines south of the long wall, so that side has something to do too.
for x, z in [(10, 50), (14, 53), (18, 49), (30, 56), (36, 52)]:
    place("tree_pine", x, z)

# Mining area on the east side: copper and tin side by side, iron a bit further.
for x, z in [(56, 22), (58, 22), (57, 24)]:
    place("rock_copper", x, z)
for x, z in [(56, 27), (58, 27), (57, 29)]:
    place("rock_tin", x, z)
for x, z in [(60, 32), (61, 34), (59, 35)]:
    place("rock_iron", x, z)

data = {
    "id": "mundo",
    "name": "Ravenscape",
    "legend": {".": "floor", "#": "wall", "D": "door"},
    "playerSpawn": {"x": 32, "z": 36},
    "bots": [
        {"id": "bot_bruna", "name": "Bruna", "x": 30, "z": 35,
         "wanderRadius": 8, "minIdleTicks": 3, "maxIdleTicks": 12},
        {"id": "bot_tome", "name": "Tomé", "x": 24, "z": 50,
         "wanderRadius": 10, "minIdleTicks": 2, "maxIdleTicks": 8},
        {"id": "bot_iara", "name": "Iara", "x": 46, "z": 24,
         "wanderRadius": 6, "minIdleTicks": 4, "maxIdleTicks": 15},
    ],
    "rows": ["".join(row) for row in grid],
    "objects": objects,
}

out = pathlib.Path(__file__).resolve().parent.parent / "data" / "world" / "mundo.json"
out.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print(f"Wrote {out}")
