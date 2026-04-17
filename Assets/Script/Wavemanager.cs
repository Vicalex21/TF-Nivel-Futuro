using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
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

    private bool waveCompleted = false;

    void Start()
    {
        StartWaveButton.onClick.AddListener(OnButtonClick);
    }

    void OnButtonClick()
    {
        if (waveCompleted)
        {
            NextScene();
        }
        else
        {
            IniciarOleada();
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
        StartWaveButton.interactable = false;

        for (int i = 0; i < enemyPrefabs.Length; i++)
        {
            if (enemyPrefabs[i] != null)
            {
                SpawnEnemy(enemyPrefabs[i]);
                yield return new WaitForSeconds(spawnDelay);
            }
        }

        yield return new WaitForSeconds(3f);

        WaveRunning = false;
        waveCompleted = true;
        StartWaveButton.interactable = true;

        TextMeshProUGUI btnText = StartWaveButton.GetComponentInChildren<TextMeshProUGUI>();
        if (btnText != null)
            btnText.text = "Siguiente";

        Text btnTextLegacy = StartWaveButton.GetComponentInChildren<Text>();
        if (btnTextLegacy != null)
            btnTextLegacy.text = "Siguiente";
    }

    void NextScene()
    {
        int current = SceneManager.GetActiveScene().buildIndex;
        int next = current + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(next);
        }
    }

    void SpawnEnemy(GameObject prefab)
    {
        GameObject e = Instantiate(prefab, wayPoints[0].position, Quaternion.identity);
        Enemy enemy = e.GetComponent<Enemy>();
        enemy.waypoints = wayPoints;
        enemy.speed = enemySpeed;
    }
}
