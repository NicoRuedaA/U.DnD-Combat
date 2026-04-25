# DnD Hex Combat — Turn-Based Tactical Prototype

[![Unity](https://img.shields.io/badge/Unity-2022.x-black?logo=unity)](https://unity.com/)
[![C#](https://img.shields.io/badge/C%23-OOP%20%7C%20Events%20%7C%20Singleton-purple?logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Status](https://img.shields.io/badge/Status-Prototype-orange)]()

![Hex Grid](hexagon%20grid.PNG)

A turn-based tactical combat prototype built in Unity, featuring a custom hexagonal grid system and mechanics inspired by **Dungeons & Dragons**. Units move across the hex map, consume action points, and attack enemies within range — all resolved through a BFS pathfinding algorithm and an initiative-based turn order.

---

## Features

- **Hex Grid** — Custom hexagonal coordinate system with tile generation and neighbour lookup
- **BFS Pathfinding** — Breadth-first search for movement range calculation and path preview
- **Turn System** — Initiative-ordered unit queue; turn passes automatically after each action
- **Tactical Movement** — Click to preview path, click again to confirm; movement point tracking per unit
- **Ranged Combat** — Attack range highlight, click-to-attack with HP bars and unit removal on defeat
- **Contextual UI** — Per-unit action menu (Move / Attack) rendered via CanvasManager
- **Input Handling** — Raycast-based selection with UI layer masking to prevent accidental clicks
- **Singleton Managers** — `CombatManager`, `UnitManager`, `GameManager` coordinated via Singleton pattern

---

## Architecture

```
Assets/Scripts/
├── HexGrid/        # Hex coordinate system, tile generation, grid logic
├── Managers/       # CombatManager, UnitManager, GameManager (Singleton)
├── Systems/        # MovementSystem, BFS pathfinding
└── UI/             # CanvasManager, HP bars, contextual action menu
```

Each unit's movement range and attack range is configurable per prefab in the Inspector — no hardcoded values.

---

## How to Play

1. **Select a unit** — left-click an allied unit on your turn
2. **Choose an action** from the contextual menu:
   - **Move** — highlights reachable tiles; click once to preview the path, click again to confirm
   - **Attack** — highlights attack range; click an enemy within range to deal damage
3. **Turn advances** automatically after each action following the initiative order

---

## Getting Started

1. Clone the repository:
```bash
   git clone https://github.com/NicoRuedaA/DnDHexCombat.git
```
2. Open **Unity Hub** → Add → select the `DnDHexCombat/` folder
3. Open the main combat scene and press **Play**

**Recommended Unity version:** 2022.x or 2021.x

---

## Tech Stack

| Category | Detail |
|---|---|
| Engine | Unity 2022.x |
| Language | C# — OOP, Events, Singleton pattern |
| Pathfinding | BFS (Breadth-First Search) |
| UI | TextMesh Pro |
| Shaders | Custom ShaderLab / HLSL (44% of codebase) |

---

## Context

Built as a standalone prototype to explore hex grid implementation, graph-based pathfinding, and turn-based game architecture in Unity. The Singleton manager structure used here was later refined and extracted into [Unity-Packages](https://github.com/NicoRuedaA/Unity-Packages) for reuse across projects.

---

Developed by [Nico Rueda](https://github.com/NicoRuedaA)
