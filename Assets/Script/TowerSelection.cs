using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerSeleccion : MonoBehaviour
{
    public static GameObject SelectedTowerPrefab;
    public void SelectTower(GameObject towerPrefab)
    {

        if (towerPrefab == SelectedTowerPrefab)
        {
            SelectedTowerPrefab = null;
            return;
        }
        SelectedTowerPrefab = towerPrefab;
    }
    void Start()
    {

    }

    void Update()
    {

    }
}
