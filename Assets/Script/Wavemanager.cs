using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Wavemanager : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Button StartWaveButton;
    public Transform[] wayPoints;
    public float spawnDelay = 1.5f;

    public int CurrentWaveIndex = 0;
    public bool WaveRunning = false;

    void Start()
    {
        StartWaveButton.onClick.AddListener(IniciarOleada);
    }

    public void IniciarOleada()
    {
        if (WaveRunning) return;

        StartCoroutine(RunWave());
    }

    IEnumerator RunWave()
    {
        WaveRunning = true;
        StartWaveButton.interactable = false;

        for (int i = 0; i < enemyPrefabs.Length; i++)
        {
            if (enemyPrefabs[i] != null)
            {
                SpawnEnemy(enemyPrefabs[i]);
                yield return new WaitForSeconds(spawnDelay);
            }
        }

        WaveRunning = false;
        StartWaveButton.interactable = true;
        CurrentWaveIndex++;
    }

    public float enemySpeed = 2f;

    void SpawnEnemy(GameObject prefab)
    {
        GameObject e = Instantiate(prefab, wayPoints[0].position, Quaternion.identity);
        Enemy enemy = e.GetComponent<Enemy>();
        enemy.waypoints = wayPoints;
        enemy.speed = enemySpeed;
    }
}
