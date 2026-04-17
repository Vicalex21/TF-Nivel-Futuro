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
public class Wavemanager : MonoBehaviour
{
    public wavedata[] waves;
    public Button StartWaveButton;
    public GameObject easyEnemiesPrefab;
    public GameObject hardEnemiesPrefab;
    public GameObject mediumEnemiesPrefab;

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

        for (int i = 0; i < wave.easyEnemies; i++)
        {
            SpawnEnemy(easyEnemiesPrefab);
            yield return new WaitForSeconds(wave.duration / 3 / wave.easyEnemies);

        }
        for (int i = 0; i < wave.hardEnemies; i++)
        {
            SpawnEnemy(hardEnemiesPrefab);
            yield return new WaitForSeconds(wave.duration / 3 / wave.hardEnemies);

        }

        yield return new WaitForSeconds(wave.duration / 3);
        WaveRunning = false;
        StartWaveButton.interactable = true;
        CurrentWaveIndex++;

    }
    void SpawnEnemy(GameObject Prefab)
    {
        GameObject e = Instantiate(Prefab, wayPoints[0].position, Quaternion.identity);
        Enemy enemy = e.GetComponent<Enemy>();
        enemy.waypoints = wayPoints;
    }



}