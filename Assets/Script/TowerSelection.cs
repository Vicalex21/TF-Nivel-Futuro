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

        Tower tower = towerPrefab.GetComponent<Tower>();
        if (tower == null)
        {
            Debug.LogError("Este prefab no tiene componente Tower: " + towerPrefab.name);
            return;
        }

        if (tower.towerPrice <= CoinManager.instance.coins)
        {
            SelectedTowerPrefab = towerPrefab;
        }
    }
    void Start()
    {
    }
    void Update()
    {
    }
}