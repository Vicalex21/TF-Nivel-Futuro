using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class wavedata
{
    public float duration = 10f;
    public int easyEnemies = 5;
    public int mediumEnemies = 3;
    public int hardEnemies = 2;
}

public class WaveManager : MonoBehaviour
{
    public wavedata[] waves;
    public Button StartWaveButton;
// listas para juntar mas enemigos, en caso de añadir mas dificultad, se añade otra linea especificando el tipo de dificultad 
    public GameObject[] easyEnemiesPrefabs;
    public GameObject[] hardEnemiesPrefabs;
    public GameObject[] mediumEnemiesPrefabs;

    public Transform[] wayPoints;
    public int CurrentWaveIndex = 0;
    public bool WaveRunning = false;

    void Start()
    {
        StartWaveButton.onClick.AddListener(IniciarOleada);
    }

    public void IniciarOleada()
    {
        if (WaveRunning) return;
        if (CurrentWaveIndex >= waves.Length) return;

        StartCoroutine(RunWave());
    }

    IEnumerator RunWave()
    {
        WaveRunning = true;
        StartWaveButton.interactable = false;

        wavedata wave = waves[CurrentWaveIndex];

        //for para hacer que los enemigos aparezcan, en caso de otra dificultad, añadir otra

        for (int i = 0; i < wave.easyEnemies; i++)
        {
            SpawnRandomEnemy(easyEnemiesPrefabs);
            yield return new WaitForSeconds(wave.duration / 3 / wave.easyEnemies);
        }

        for (int i = 0; i < wave.mediumEnemies; i++)
        {
            SpawnRandomEnemy(mediumEnemiesPrefabs);
            yield return new WaitForSeconds(wave.duration / 3 / wave.mediumEnemies);
        }

       
        for (int i = 0; i < wave.hardEnemies; i++)
        {
            SpawnRandomEnemy(hardEnemiesPrefabs);
            yield return new WaitForSeconds(wave.duration / 3 / wave.hardEnemies);
        }

        yield return new WaitForSeconds(wave.duration / 3);
        WaveRunning = false;
        StartWaveButton.interactable = true;
        CurrentWaveIndex++;
    }

    void SpawnRandomEnemy(GameObject[] prefabs)
    {
        if (prefabs.Length == 0) return;

        int randomIndex = Random.Range(0, prefabs.Length);
        GameObject prefabAInstanciar = prefabs[randomIndex];

        GameObject e = Instantiate(prefabAInstanciar, wayPoints[0].position, Quaternion.identity);
        Enemy enemy = e.GetComponent<Enemy>();
        enemy.waypoints = wayPoints;
    }
}