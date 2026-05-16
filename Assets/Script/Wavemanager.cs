using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Wavemanager : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Button StartWaveButton;
    public Transform[] wayPoints;
    public float spawnDelay = 1.5f;

    public int CurrentWaveIndex = 0;
    public bool WaveRunning = false;
    public float enemySpeed = 2f;

    public TextMeshProUGUI waveTxt;

    void Start()
    {
        if (StartWaveButton != null)
        {
            StartWaveButton.onClick.AddListener(IniciarOleada);
        }
    }

    public void IniciarOleada()
    {
        if (WaveRunning) return;
        StartCoroutine(RunWave());
    }

    IEnumerator RunWave()
    {
        WaveRunning = true;
        if (StartWaveButton != null) StartWaveButton.interactable = false;

        foreach (GameObject prefab in enemyPrefabs)
        {
            if (prefab != null)
            {
                SpawnEnemy(prefab);
                yield return new WaitForSeconds(spawnDelay);
            }
        }

        WaveRunning = false;
        if (StartWaveButton != null) StartWaveButton.interactable = true;
        CurrentWaveIndex++;
        waveTxt.text = (CurrentWaveIndex + 1).ToString();
    }

    void SpawnEnemy(GameObject prefab)
    {
        if (wayPoints == null || wayPoints.Length == 0) return;
        GameObject e = Instantiate(prefab, wayPoints[0].position, Quaternion.identity);
        Enemy enemy = e.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.waypoints = wayPoints;
            enemy.speed = enemySpeed;
        }
    }
}
