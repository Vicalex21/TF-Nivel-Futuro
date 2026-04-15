# Tower Defense V1 - Progreso del Proyecto

## Informacion General
- **Motor:** Unity 2022.3.62f3 (LTS)
- **Render Pipeline:** Universal Render Pipeline (URP) 2D
- **Resolucion objetivo:** 1920x1080 (16:9)
- **Sprites:** 80x80 pixeles, Pixels Per Unit = 80 (1 sprite = 1 unidad Unity)

---

## Estructura del Proyecto

```
Assets/
├── Anim/
│   ├── Anim Piso Infierno.anim          (8 frames, 1fps, loop)
│   ├── Anim Piso Tierra.anim            (animacion piso tierra)
│   ├── Piso_Infierno_Sprite_Sheet_0.controller
│   └── Tierra_piso_Sprite_Sheet_0.controller
├── Palette/
│   └── Baldosas Suelo Tierra.prefab     (tile palette para nivel tierra)
├── Prefab/
│   ├── Canon de Fuego.prefab            (prefab torre canon)
│   ├── Torre_Tesla.prefab               (prefab torre tesla)
│   └── TorreFantasma.prefab             (prefab ghost/fantasma para placement)
├── Scenes/
│   ├── SampleScene.unity                (MENU PRINCIPAL)
│   └── Nivel Tierra.unity               (PRIMER NIVEL - en construccion)
├── Script/
│   ├── TorrePlacer.cs                   (sistema de colocacion de torres)
│   ├── TowerSelection.cs                (seleccion de torre desde UI)
│   └── TorreFantasma.cs                 (visual fantasma semi-transparente)
├── Sprite/
│   ├── Defensa/
│   │   └── Cañon de Fuego.png
│   ├── Pisos Torre/
│   │   ├── Cielo_piso.png
│   │   ├── Futuro_piso.png
│   │   └── Piso_Espacio.png
│   └── Sprite Sheets/
│       ├── Defensa/
│       │   ├── torre tesla.png
│       │   └── Torre tesla/
│       │       ├── Torre tesla Constru.png
│       │       ├── Torre tesla activadaa 2.png
│       │       ├── Torre tesla por atacar.png
│       │       ├── rayo Torre tesla.png
│       │       └── torre tesla apagado.png
│       ├── Enemigos/Slimes/
│       │   ├── Slime Cielo derecha SS.png
│       │   ├── Slime Futuro (derecha/frente/izquierda) SS.png
│       │   ├── Slime del espacio (derecha/frente/izquierda) SS.png
│       │   └── Slime tierra (derecha/frente/izquierda) SS.png
│       ├── Mapas (Niveles)/
│       │   ├── Piso tierra/Pisos_Tierra.png
│       │   ├── Nivel del Futuro/
│       │   │   ├── Baldoza 80.png
│       │   │   ├── Baldoza Externa futuro 1-1 a 1-4.png
│       │   │   ├── Baldoza Futuro 1-80.png
│       │   │   ├── Baldoza Futuro 2-1 a 2-4.png
│       │   │   ├── Baldoza Futuro 2.png
│       │   │   ├── Baldoza Futuro abajo.png
│       │   │   └── Baldoza futuro arriba.png
│       │   └── Nivel del Infierno/
│       │       ├── baldoza lava 1-80.png
│       │       ├── baldoza lava 2-80.png
│       │       ├── camino lava 1-80.png
│       │       ├── Camino lava izq.png
│       │       ├── Esquina 1.png
│       │       ├── Esquina Gorda.png
│       │       └── New Piskel (1).png
│       └── Torre Menu/
│           ├── Piso_Infierno_Sprite_Sheet.png
│           ├── Slime_Futuro_Sprite_Sheets.png
│           └── Tierra_piso_Sprite_Sheet.png
├── Settings/
│   ├── Renderer2D.asset
│   └── UniversalRP.asset
├── Pisos_Tierra_0.asset                 (tile asset)
├── Pisos_Tierra_1.asset                 (tile asset)
└── Slime Cielo derecha SS_0.asset       (tile asset)
```

---

## Temas/Mundos del Juego (4 temas)

| Tema     | Piso/Baldosa                    | Enemigo (Slime)           | Estado  |
|----------|---------------------------------|---------------------------|---------|
| Tierra   | Pisos_Tierra (animado)          | Slime Tierra (3 dirs)     | En uso  |
| Infierno | Piso_Infierno (animado)         | -                         | Assets  |
| Futuro   | Futuro_piso                     | Slime Futuro (3 dirs)     | Assets  |
| Espacio  | Piso_Espacio                    | Slime del espacio (3 dirs)| Assets  |
| Cielo    | Cielo_piso                      | Slime Cielo (derecha)     | Assets  |

Cada slime tiene sprite sheets direccionales: frente, izquierda, derecha.

---

## Escenas

### SampleScene (Menu Principal)
- Contiene el menu con las torres de cada tema apiladas verticalmente
- Tiene sprites de pisos animados (Infierno y Tierra con Animator Controllers)
- GameObjects: Main Camera, Global Light 2D, Torre_Menu (con hijos por tema)

### Nivel Tierra (Primer Nivel)
- **Estado actual:** Sistema de colocacion de torres FUNCIONAL
- **Hierarchy:**
  - Main Camera (Orthographic, Size: 3, Position: debe ser Z:-10)
  - Global Light 2D
  - Grid (Position: 0,0,0 - Cell Size: 1,1,1)
    - No -Colocable-Tilemap (tiles donde NO se pueden poner torres)
    - SI -Colocable-Tilemap (1) (tiles donde SI se pueden poner torres)
  - Canvas (Screen Space - Overlay)
    - BTN Torre (boton para seleccionar Torre Tesla)
    - BTN Cañon (boton para seleccionar Canon de Fuego)
  - EventSystem
  - TorrePlacer (script de colocacion)
  - TorreFantasma(Clone) (se crea en runtime)

---

## Scripts C#

### TorrePlacer.cs
Sistema principal de colocacion de torres en el tilemap.

**Variables publicas (asignar en Inspector):**
- `placementMap` → Tilemap "SI -Colocable-Tilemap (1)"
- `nonPlaceableMap` → Tilemap "No -Colocable-Tilemap"
- `FantasmaPrefab` → Prefab "TorreFantasma"

**Funcionalidad:**
- `HandlePlacementHover()`: Muestra un fantasma semi-transparente que sigue el mouse. Se posiciona en el centro de la celda del tilemap. Cambia de color verde (valido) a rojo (invalido) segun si se puede colocar.
- `HandlePlacementClick()`: Al hacer click izquierdo, coloca la torre seleccionada en la posicion del fantasma si la celda es valida (tiene tile y no esta ocupada).
- Lleva registro de celdas ocupadas con `HashSet<Vector3Int>`.
- Tiene Debug.Logs para diagnostico (se pueden quitar despues).

### TowerSelection.cs (clase: TowerSeleccion)
Maneja la seleccion de torres desde los botones de UI.

- `SelectedTowerPrefab` (static): El prefab de la torre actualmente seleccionada.
- `SelectTower(GameObject towerPrefab)`: Si ya esta seleccionada la misma torre, la deselecciona (toggle). Sino, la selecciona.
- Se pone como componente en los botones del Canvas.
- Los botones tienen OnClick → TowerSeleccion.SelectTower con el prefab correspondiente.

### TorreFantasma.cs
Visual del fantasma para preview de colocacion.

- Al iniciar, pone la opacidad del SpriteRenderer al 40%.
- `SetValid(bool)`: Cambia el color a verde semi-transparente (valido) o rojo (invalido).

---

## Configuracion Pixel Perfect

Referencia completa: `C:\Users\trotu\sdsadasdasdas\CONFIGURACION_PIXEL_PERFECT.md`

### Valores clave:
| Configuracion          | Valor                  | Donde                              |
|------------------------|------------------------|------------------------------------|
| Pixels Per Unit        | 80                     | Inspector del sprite (.png)        |
| Grid Cell Size (nivel) | 1, 1, 1                | Inspector del Grid (para tiles)    |
| Grid Cell Size (pixel) | 0.0125, 0.0125, 0      | Solo para mover pixel a pixel      |
| Tile Anchor            | 0, 0, 0                | Inspector del Tilemap              |
| Snap Move              | 0.0125                 | Grid and Snap Settings             |

### Matematica:
- 1 pixel = 0.0125 unidades (1/80)
- 1 sprite (80x80) = 1 unidad
- Grid Cell Size 1 = 1 sprite = 80 pixeles

---

## Problemas Resueltos

### 1. Tile Palette no snap pixel a pixel
**Problema:** Al pintar con Tile Palette, los tiles no se movian pixel por pixel.
**Causa:** Grid Cell Size estaba en 1,1,1 (default) en vez de 0.0125.
**Solucion:** Para tiles del nivel, Cell Size 1,1,1 es correcto (cada tile = 1 sprite completo). El 0.0125 es solo para ajustes finos de sprites sueltos.

### 2. Camera no calza con grid de tiles
**Problema:** Los bordes de la camara no coincidian con los bordes de los tiles.
**Solucion:**
- Ortho Size = 2.25 da 8 columnas x 4.5 filas exactas (para 16:9)
- Ortho Size = 3 da ~10.67 x 6 (el usuario eligio este)
- Posicionar la camara centrada en el area de tiles

### 3. Torres no se colocaban (HasTile: False)
**Problema:** Al clickear para colocar torre, CellPos daba (-4, -2, -10) y HasTile era siempre False.
**Causa:** El objeto Grid tenia Position Z: 10 en vez de 0. Esto causaba que WorldToCell calculara posiciones incorrectas (z=-10, y posiciones desfasadas).
**Solucion:** Cambiar Grid Position a (0, 0, 0).

### 4. Game View muestra pantalla azul
**Problema:** El juego se veia en el Scene view pero el Game view mostraba solo azul.
**Causa:** La Main Camera estaba en Position Z: 0, igual que los sprites. No puede renderizar objetos que estan en su mismo plano Z.
**Solucion:** Cambiar Camera Position Z a -10.

### 5. Escena se "borro" al crear nueva
**Problema:** Al crear Nivel Tierra, la SampleScene "desaparecio".
**Causa:** Unity abre la nueva escena y la anterior deja de verse, pero sigue guardada en disco.
**Solucion:** Doble click en SampleScene.unity en la carpeta Assets/Scenes.

---

## Configuracion Importante del Nivel Tierra

### Grid
- **Position:** (0, 0, 0) ← CRITICO, si Z no es 0, WorldToCell falla
- **Cell Size:** (1, 1, 1)

### Main Camera
- **Position:** (X, Y, -10) ← Z DEBE ser -10
- **Orthographic Size:** 3 (elegido por el usuario)
- **Projection:** Orthographic

### Tilemaps
- **SI -Colocable-Tilemap (1):** Tiles donde se pueden colocar torres
- **No -Colocable-Tilemap:** Tiles donde NO (camino de enemigos, decoracion)
- **Tile Anchor:** (0, 0, 0) en ambos

### Canvas
- **Render Mode:** Screen Space - Overlay
- **Canvas Scaler:** Scale With Screen Size, Reference 800x600
- Botones: BTN Torre, BTN Cañon
- Cada boton tiene Image (sprite de la torre) + Button + TowerSeleccion script
- OnClick llama a TowerSeleccion.SelectTower con el prefab correspondiente

---

## Prefabs

| Prefab          | Componentes                        | Uso                        |
|-----------------|------------------------------------|----------------------------|
| Torre_Tesla     | SpriteRenderer                     | Torre de ataque electrico  |
| Canon de Fuego  | SpriteRenderer                     | Torre de ataque fuego      |
| TorreFantasma   | SpriteRenderer + TorreFantasma.cs  | Preview de colocacion      |

---

## Que falta por hacer

### Inmediato:
- [ ] Centrar la camara correctamente sobre los tiles del nivel
- [ ] Quitar los Debug.Log de TorrePlacer.cs cuando todo funcione estable
- [ ] Quitar `using UnityEditor.ShaderGraph` de TorreFantasma.cs (da error al buildear)

### Sistema de juego:
- [ ] Sistema de oleadas de enemigos (WaveManager)
- [ ] Pathfinding / waypoints para los enemigos
- [ ] Script de movimiento de enemigos (seguir camino)
- [ ] Sistema de ataque de torres (detectar enemigos, disparar)
- [ ] Sistema de vida de enemigos
- [ ] Sistema de recursos/oro (ganar al matar, gastar al colocar)
- [ ] Sistema de vidas del jugador (enemigos llegan al final = pierde vida)
- [ ] Game Over / Victoria

### UI:
- [ ] HUD con oro, vidas, oleada actual
- [ ] Boton de iniciar oleada
- [ ] Menu de pausa
- [ ] Transicion Menu → Nivel

### Contenido:
- [ ] Disenar mapas con caminos usando tilemaps
- [ ] Crear mas tipos de torres
- [ ] Implementar los 4 temas (Tierra, Infierno, Futuro, Espacio, Cielo)
- [ ] Animaciones de enemigos (usar sprite sheets direccionales)
- [ ] Efectos de proyectiles

---

## Repositorio GitHub

- **Repo:** Bastiiup/Tower-Defense (privado)
- **Ramas:** main (produccion), ramaBasti (rama personal de trabajo)
- **Git user:** Bastiiup / bastianfuentealba56@gmail.com

---

## Avances 2026-04-15

- Clonado repo Tower-Defense desde GitHub a local
- Agregados sprites de Torre Tesla separados (5 estados: construyendo, activada, por atacar, rayo, apagada)
- Agregadas baldosas para nivel Futuro (12 sprites variados)
- Agregadas baldosas para nivel Infierno (7 sprites: lava, caminos, esquinas)
- Actualizada paleta Baldosas Suelo Tierra
- Actualizada escena Nivel Tierra
- Creada rama ramaBasti para trabajo personal

---

## Notas Tecnicas

- Los sprites SIEMPRE deben tener PPU = 80
- El Grid del nivel SIEMPRE debe tener Position Z = 0
- La Camera SIEMPRE debe tener Position Z = -10
- El Tile Anchor SIEMPRE debe ser (0, 0, 0)
- Al crear una nueva escena, configurar Grid y Camera ANTES de pintar tiles
- Unity no borra escenas al crear nuevas, solo abre la nueva
- En Tile Palette: [ y ] para rotar tiles, Shift+[ y Shift+] para flip
