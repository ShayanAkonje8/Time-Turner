using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSystem : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Sprite enemySprite;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Wave Settings")]
    [SerializeField] private int startingEnemyCount = 2;
    [SerializeField] private int enemiesAddedPerWave = 1;
    [SerializeField] private int maximumWaves = 10;
    [SerializeField] private float timeBetweenWaves = 3f;

    private readonly List<GameObject> _spawnedEnemies = new List<GameObject>();

    private int _currentWave;
    private bool _isWaitingForNextWave;

    public int CurrentWave
    {
        get { return _currentWave; }
    }

    public bool HasCompletedAllWaves
    {
        get { return _currentWave >= maximumWaves && _spawnedEnemies.Count == 0; }
    }

    private void Start()
    {
        if (!ValidateSettings())
        {
            enabled = false;
            return;
        }

        StartCoroutine(StartNextWave());
    }

    private void Update()
    {
        RemoveDestroyedEnemies();

        if (_currentWave >= maximumWaves ||
            _spawnedEnemies.Count > 0 ||
            _isWaitingForNextWave)
        {
            return;
        }

        StartCoroutine(StartNextWave());
    }

    private IEnumerator StartNextWave()
    {
        _isWaitingForNextWave = true;

        if (_currentWave > 0)
        {
            yield return new WaitForSeconds(timeBetweenWaves);
        }

        if (_currentWave >= maximumWaves)
        {
            _isWaitingForNextWave = false;
            yield break;
        }

        _currentWave++;

        int enemyCount = startingEnemyCount +
                         ((_currentWave - 1) * enemiesAddedPerWave);

        for (int i = 0; i < enemyCount; i++)
        {
            SpawnEnemy();
        }

        _isWaitingForNextWave = false;
    }

    private void SpawnEnemy()
    {
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPoint.position,
            spawnPoint.rotation);

        if (enemySprite != null)
        {
            SpriteRenderer[] spriteRenderers =
                enemy.GetComponentsInChildren<SpriteRenderer>();

            foreach (SpriteRenderer spriteRenderer in spriteRenderers)
            {
                spriteRenderer.sprite = enemySprite;
            }
        }

        _spawnedEnemies.Add(enemy);
    }

    private void RemoveDestroyedEnemies()
    {
        _spawnedEnemies.RemoveAll(enemy => enemy == null);
    }

    private bool ValidateSettings()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("WaveSystem requires an enemy prefab.", this);
            return false;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("WaveSystem requires at least one spawn point.", this);
            return false;
        }

        if (maximumWaves <= 0)
        {
            Debug.LogError("Maximum waves must be greater than zero.", this);
            return false;
        }

        if (startingEnemyCount <= 0)
        {
            Debug.LogError("Starting enemy count must be greater than zero.", this);
            return false;
        }

        return true;
    }
}