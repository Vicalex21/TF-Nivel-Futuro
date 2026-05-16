using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;

public class TorrePlacer : MonoBehaviour
{
    public Tilemap placementMap;
    public Tilemap nonPlaceableMap;
    public GameObject FantasmaPrefab;
    private HashSet<Vector3Int> occupiedTiles = new HashSet<Vector3Int>();
    private GameObject ghostInstance;

    void Start()
    {
        BoundsInt bounds = placementMap.cellBounds;
        Debug.Log("=== TILEMAP INFO ===");
        Debug.Log("Tilemap bounds: " + bounds);
        Debug.Log("Tilemap position: " + placementMap.transform.position);
        Debug.Log("Grid position: " + placementMap.layoutGrid.transform.position);
        Debug.Log("Grid cellSize: " + placementMap.layoutGrid.cellSize);
        Debug.Log("Camera position: " + Camera.main.transform.position);
        Debug.Log("Camera orthoSize: " + Camera.main.orthographicSize);

        int tileCount = 0;
        foreach (var pos in placementMap.cellBounds.allPositionsWithin)
        {
            if (placementMap.HasTile(pos))
                tileCount++;
        }
        Debug.Log("Total tiles en placementMap: " + tileCount);
        Debug.Log("===================");
    }

    void Update()
    {
        HandlePlacementHover();
        HandlePlacementClick();
    }

    void HandlePlacementHover()
    {
        if (TowerSeleccion.SelectedTowerPrefab == null)
        {
            if (ghostInstance != null)
                Destroy(ghostInstance);
            return;
        }

        if (ghostInstance == null)
            ghostInstance = Instantiate(FantasmaPrefab);

        ghostInstance.GetComponent<SpriteRenderer>().sprite = TowerSeleccion.SelectedTowerPrefab.GetComponent<SpriteRenderer>().sprite;

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0;

        Vector3Int cellPos = placementMap.WorldToCell(mouseWorldPos);

        Vector3 worldCenter = placementMap.GetCellCenterWorld(cellPos);
        worldCenter.z = 0;

        ghostInstance.transform.position = worldCenter + new Vector3(0, placementMap.cellSize.y * 0.25f);

        bool valid = placementMap.HasTile(cellPos) && !occupiedTiles.Contains(cellPos);

        ghostInstance.GetComponent<TorreFantasma>().SetValid(valid);
    }

    void HandlePlacementClick()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Debug.Log("CLICK detectado");

        if (TowerSeleccion.SelectedTowerPrefab == null)
        {
            Debug.Log("FALLO: SelectedTowerPrefab es null");
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("FALLO: Click sobre UI (EventSystem)");
            return;
        }

        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = Camera.main.nearClipPlane;
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0;

        Debug.Log("MouseScreen: " + Input.mousePosition + " | MouseWorld: " + mouseWorldPos);
        Debug.Log("Grid pos: " + placementMap.transform.position + " | CellSize: " + placementMap.cellSize);

        Vector3Int cellPos = placementMap.WorldToCell(mouseWorldPos);
        Debug.Log("CellPos: " + cellPos + " | HasTile: " + placementMap.HasTile(cellPos));

        if (!placementMap.HasTile(cellPos))
        {
            Debug.Log("FALLO: No hay tile en esa posicion");
            return;
        }
        if (occupiedTiles.Contains(cellPos))
        {
            Debug.Log("FALLO: Tile ya ocupado");
            return;
        }

        GameObject tower = Instantiate(TowerSeleccion.SelectedTowerPrefab, ghostInstance.transform.position, Quaternion.identity);
        Debug.Log("TORRE COLOCADA en " + cellPos);

        CoinManager.instance.UpdateCoins(-TowerSeleccion.SelectedTowerPrefab.GetComponent<Tower>().towerPrice);

        TowerSeleccion.SelectedTowerPrefab = null;

        occupiedTiles.Add(cellPos);
    }
}