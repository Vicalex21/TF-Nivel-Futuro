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
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
