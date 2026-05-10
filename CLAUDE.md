# CLAUDE.md

This file provides guidance when working with this repository.

## Project

Unity 2D Tower Defense. Editor 2022.3.62f3.

## Working in this repo

- **Active Directory**: C:\Tower Defense Final.
- Use Assets > Reimport All if changes are not detected.

## Code architecture

**Wave spawning (Wavemanager.cs)**:
- Includes Auto-Recovery for buttons (searches for GoBTN) and waypoints.

**Enemies (Enemy.cs)**:
- Move along wayPoints. Espacio: 8 points, Futuro: 12 points.

**Physics & Collisions**:
- **0 Colliders and 0 Triggers**. Detection uses Vector2.Distance.

## Recent Fixes (May 2026)

- Fixed NullReference in Wavemanager.
- Restored full enemy paths in Espacio and Futuro scenes.
