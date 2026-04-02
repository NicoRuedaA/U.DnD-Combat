# U.Dnd Combat - Unity Hex-Based Combat System

Este es un prototipo de sistema de combate táctico por turnos desarrollado en Unity, que utiliza un sistema de rejilla hexagonal (Hex-Grid) y mecánicas inspiradas en D&D.

## 🚀 Características actuales

- **Sistema de Rejilla Hexagonal:** Implementación personalizada de coordenadas hexagonales y búsqueda de caminos (BFS).
- **Gestión de Turnos:** Sistema de iniciativa que ordena a las unidades en una lista de combate.
- **Movimiento Táctico:** Las unidades pueden moverse a través de la rejilla consumiendo puntos de movimiento, con visualización de rango y camino.
- **Sistema de Combate:** Mecánica de ataque por rango con barras de vida funcionales y eliminación de unidades.
- **Interfaz de Usuario (UI):** Menú contextual para unidades seleccionadas con botones de Acción (Mover/Atacar).
- **Control de Cámara y Selección:** Sistema de raycasting optimizado que ignora la UI para evitar clics accidentales.

## 🛠️ Tecnologías utilizadas

- **Unity 2022.x / 2021.x**
- **C#** (Programación orientada a objetos, Patrón Singleton, Eventos).
- **TextMesh Pro** para elementos visuales de la UI.
- **Algoritmos de Grafos:** Búsqueda en anchura (BFS) para cálculo de rangos.

## 🎮 Cómo jugar (Prototipo)

1. **Seleccionar Unidad:** Haz clic izquierdo sobre una unidad aliada en tu turno.
2. **Elegir Acción:** Aparecerá un menú en pantalla con dos opciones:
   - **Move (Mover):** Resalta el área alcanzable. Haz un clic para ver la ruta y un segundo clic en el destino para confirmar.
   - **Attack (Atacar):** Resalta el rango de ataque. Haz clic en una unidad enemiga dentro del rango para infligir daño.
3. **Fin de Turno:** El turno pasa automáticamente a la siguiente unidad en la lista de iniciativa tras realizar una acción.

## 📂 Estructura del Proyecto (Scripts)

- `Assets/Scripts/UI/`: Gestión de la interfaz, barras de vida y `CanvasManager`.
- `Assets/Scripts/HexGrid/`: Lógica de la rejilla, coordenadas y generación de tiles.
- `Assets/Scripts/Managers/`: `CombatManager`, `UnitManager` y `GameManager` que coordinan el flujo de juego.
- `Assets/Scripts/Systems/`: `MovementSystem` y lógica de búsqueda de caminos.

## 📝 Notas de Desarrollo

- El proyecto utiliza un sistema de **Singletons** para los managers principales para facilitar la comunicación entre sistemas.
- Se ha implementado una protección en el `SelectionManager` para asegurar que los clics en la UI no afecten a la selección del mapa.
- El rango de ataque y movimiento es configurable por cada tipo de unidad en el Inspector.

---
Desarrollado como base para un sistema de combate RPG táctico.
