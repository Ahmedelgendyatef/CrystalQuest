using System.Collections;
using UnityEngine;

/// <summary>
/// Generic programmatic spawner: instantiates a prefab at every child
/// spawn-point transform on Start, optionally repeating on an interval.
/// This is the runtime Instantiate/Destroy pattern from the lab spec.
/// </summary>
public class PrefabSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject prefab;
    public float interval = 0f;      // 0 = spawn once
    public int maxAlive = 20;

    private readonly System.Collections.Generic.List<GameObject> alive =
        new System.Collections.Generic.List<GameObject>();

    private void Start()
    {
        if (prefab == null) return;
        if (interval > 0f)
            StartCoroutine(SpawnLoop());
        else
            SpawnWave();
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnWave();
            yield return new WaitForSeconds(interval);
        }
    }

    private void SpawnWave()
    {
        alive.RemoveAll(go => go == null);
        for (int i = 0; i < transform.childCount; i++)
        {
            if (alive.Count >= maxAlive) return;
            Transform point = transform.GetChild(i);
            GameObject instance = Instantiate(prefab, point.position, Quaternion.identity);
            alive.Add(instance);
        }
    }
}
