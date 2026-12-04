# DnD Hex Combat — Turn-Based Tactical Prototype

[![Play Live Demo](https://img.shields.io/badge/▶_Play_WebGL_Demo-nicorueda.dev-ff4f4f?style=for-the-badge)](https://nicorueda.dev/dnd-combat/)

[![Unity](https://img.shields.io/badge/Unity-6000.3.11f1-black?logo=unity)](https://unity.com/)
[![C#](https://img.shields.io/badge/C%23-OOP%20%7C%20Events%20%7C%20Singleton-purple?logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Status](https://img.shields.io/badge/Status-Vertical%20Slice-brightgreen)]()
[![License](https://img.shields.io/badge/License-MIT-green)](LICENSE)

[![Hex Grid](Docs/preview.gif)](https://nicorueda.dev/dnd-combat/)

> **Playable WebGL Demo:** [https://nicorueda.dev/dnd-combat/](https://nicorueda.dev/dnd-combat/)

A turn-based tactical combat prototype built in **Unity 6 (`6000.3.11f1`)**, featuring a custom hexagonal grid system and mechanics inspired by **Dungeons & Dragons**. Units move across the hex map, consume action points, and attack enemies within range — resolved through a BFS pathfinding algorithm and an initiative-based turn queue.

---

## Features

- **Hex Grid (`HexGrid`, `Hex`, `HexCoordinates`)** — Custom hexagonal coordinate system with tile generation and neighbour lookup
- **BFS Pathfinding (`GraphSearch`, `MovementSystem`)** — Breadth-first search for movement range calculation and interactive path preview
- **Turn System (`CombatManager`, `UnitManager`)** — Initiative-ordered unit queue; turn passes automatically after each action
- **Tactical Movement** — Click to preview path, click again to confirm; movement point tracking per unit
- **Ranged & Melee Combat** — Attack range highlight, click-to-attack with world-space HP bars and unit removal on defeat
- **Contextual UI (`CanvasManager`, `HealthBar`, `Billboard`)** — Per-unit action menu (Move / Attack) with billboarded health bars
- **Input & Selection (`PlayerInput`, `SelectionManager`, `GlowHighlight`)** — Raycast-based hex/unit selection with UI layer masking and tile highlights

---

## Project Structure

```text
Assets/
├── Scenes/
│   ├── SampleScene.unity
│   └── Pruebas/
│       └── Hex mov/
│           └── Hex.unity           # Main hex combat scene
└── Scripts/
    ├── Hex.cs                      # Tile state & highlight control
    ├── HexCoordinates.cs           # Offset / axial coordinate conversion
    ├── HexGrid.cs                  # Grid lookup & neighbour queries
    ├── GraphSearch.cs              # BFS range & shortest-path search
    ├── MovementSystem.cs           # Range highlight & path execution
    ├── CombatManager.cs            # Turn order & combat resolution
    ├── GameManager.cs              # Core game coordinator
    ├── Unit.cs                     # Unit stats, movement & HP
    ├── UnitManager.cs              # Unit lifecycle & turn queue
    ├── PlayerInput.cs              # Raycast input handler
    ├── SelectionManager.cs         # Hex & unit selection
    ├── GlowHighlight.cs            # Tile highlight visual feedback
    └── UI/
        ├── CanvasManager.cs        # Contextual Move / Attack menu
        ├── HealthBar.cs            # Unit HP bar controller
        └── Billboard.cs            # Camera-facing world UI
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
   git clone https://github.com/NicoRuedaA/U.DnD-Combat.git
   ```
2. Open **Unity Hub** → Add → select the `U.DnD-Combat/` folder (`Unity 6000.3.11f1`)
3. Open `Assets/Scenes/Pruebas/Hex mov/Hex.unity` (or `Assets/Scenes/SampleScene.unity`) and press **Play**

---

## Tech Stack

| Category | Detail |
|---|---|
| Engine | Unity 6 (`6000.3.11f1`) |
| Language | C# — OOP, Events, Singleton pattern |
| Pathfinding | BFS (Breadth-First Search) |
| UI | TextMesh Pro & World-Space Canvas |

---

## Context

Built as a standalone tactical prototype to explore hex grid implementation, graph-based pathfinding, and turn-based game architecture in Unity. The Singleton manager structure used here was later refined and extracted into [Unity-Packages](https://github.com/NicoRuedaA/Unity-Packages) (`com.nicorueda.tools`) for reuse across projects.

---

## License

Distributed under the [MIT License](LICENSE).

Developed by [Nico Rueda](https://github.com/NicoRuedaA)
