using System.Collections;
using UnityEngine;

public class AnimalSpawner : MonoBehaviour
{
    [Header("Animal Prefab")]
    [SerializeField] private GameObject[] _animalPrefabs;

    [Header("Spawn Config")]
    [SerializeField] private float _spawnInterval;
    [SerializeField] private int _spawnCount;

    [Header("Spawn Area")]
    [SerializeField] private float _minX = -27f;
    [SerializeField] private float _maxX = 27f;
    [SerializeField] private float _spawnZ;

    private void Start()
    {
        StartCoroutine(SpawnCoroutine());    
    }

    private IEnumerator SpawnCoroutine()
    {
        while (true)
        {
            for (int i = 0; i < _spawnCount; i++)
            {
                SpawnAnimal();
            } 

            yield return new WaitForSeconds(_spawnInterval);
        }

    }

    private void SpawnAnimal()
    {
        if (_animalPrefabs == null || _animalPrefabs.Length == 0) return;

        int randomIndex = Random.Range(0, _animalPrefabs.Length);
        GameObject animal = _animalPrefabs[randomIndex];

        float randomXPos = Random.Range(_minX, _maxX);
        Vector3 spawnPosition = new(randomXPos, 0, _spawnZ);

        Instantiate(animal, spawnPosition, animal.transform.rotation);
    }
}
