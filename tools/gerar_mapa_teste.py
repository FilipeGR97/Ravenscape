"""Generates data/world/campo_de_testes.json, the Patch 1 test map.

Run: python tools/gerar_mapa_teste.py
The output is plain data; edit the JSON by hand afterwards if that is easier.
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

data = {
    "id": "campo_de_testes",
    "name": "Campo de Testes",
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
}

out = pathlib.Path(__file__).resolve().parent.parent / "data" / "world" / "campo_de_testes.json"
out.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print(f"Wrote {out}")
