using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Collections;
using System.Collections.Generic;

public class PotionSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public float spawnInterval = 2f;
    public float lifeTime = 5f;
    public Vector2 spawnRange = new Vector2(3f, 3f);

    private List<GameObject> loadedPotions = new List<GameObject>();

    private void Start()
    {
        StartCoroutine(LoadPotionsAndStart());
    }

    private IEnumerator LoadPotionsAndStart()
    {
        AsyncOperationHandle<IList<GameObject>> handle =
            Addressables.LoadAssetsAsync<GameObject>(
                "default",
                null
            );

        yield return handle;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            loadedPotions.AddRange(handle.Result);
            InvokeRepeating(nameof(SpawnPotion), 1f, spawnInterval);
        }
        else
        {
            Debug.LogError("Failed to load potions via Addressables");
        }
    }

    private void SpawnPotion()
    {
        if (loadedPotions.Count == 0) return;

        GameObject prefab = loadedPotions[Random.Range(0, loadedPotions.Count)];

        Vector3 pos = new Vector3(
            Random.Range(-spawnRange.x, spawnRange.x),
            0,
            Random.Range(-spawnRange.y, spawnRange.y)
        );

        GameObject potion = Instantiate(prefab, pos, Quaternion.identity);
        Destroy(potion, lifeTime);
    }
}
