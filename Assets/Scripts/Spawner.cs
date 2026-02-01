using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("References")]
    public Transform centerPoint;

    [Header("Prefabs")]
    public GameObject[] badGhostPrefabs;
    public GameObject[] goodGhostPrefabs;

    [Header("Spawn")]
    public float spawnInterval = 1.2f;
    public float spawnDistanceFromCenter = 8f;

    [Range(0f, 1f)]
    public float chanceToSpawnGood = 0.35f;

    [Header("Splitter Settings")]
    [Range(0f, 1f)]
    public float splitterChance = 0.10f;

    [Header("Runtime")]
    [SerializeField] private Transform spawnedParent;

    float timer;

    void Awake()
    {
        if (spawnedParent == null)
        {
            GameObject holder = new GameObject("SpawnedGhosts");
            spawnedParent = holder.transform;
        }
    }

    public void RestartFromScratch()
    {
        timer = 0f;
        ClearSpawnedGhosts();
    }

    public void ClearSpawnedGhosts()
    {
        if (spawnedParent == null) return;

        for (int i = spawnedParent.childCount - 1; i >= 0; i--)
        {
            Destroy(spawnedParent.GetChild(i).gameObject);
        }
    }

    public Transform GetSpawnedParent()
    {
        return spawnedParent;
    }

    void Update()
    {
        if (!centerPoint) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnOne();
        }
    }

    void SpawnOne()
    {
        bool spawnGood = Random.value < chanceToSpawnGood;

        GameObject prefab;

        if (spawnGood)
        {
            if (goodGhostPrefabs == null || goodGhostPrefabs.Length == 0) return;
            prefab = goodGhostPrefabs[Random.Range(0, goodGhostPrefabs.Length)];
        }
        else
        {
            if (badGhostPrefabs == null || badGhostPrefabs.Length == 0) return;
            prefab = badGhostPrefabs[Random.Range(0, badGhostPrefabs.Length)];
        }

        Vector3 spawnPos = RandomEdgePoint(centerPoint.position, spawnDistanceFromCenter);
        GameObject go = Instantiate(prefab, spawnPos, Quaternion.identity, spawnedParent);

        GhostMover mover = go.GetComponent<GhostMover>();
        if (mover != null)
            mover.target = centerPoint;

        GhostController controller = go.GetComponent<GhostController>();
        if (controller != null && controller.ghostType == GhostType.Bad)
        {
            bool makeSplitter = Random.value < splitterChance;

            controller.isSplitter = makeSplitter;
            controller.isSplitChild = false;
            controller.rewardGroup = null;
        }
    }

    Vector3 RandomEdgePoint(Vector3 center, float dist)
    {
        int side = Random.Range(0, 4);
        switch (side)
        {
            case 0: return center + new Vector3(-dist, Random.Range(-dist, dist), 0);
            case 1: return center + new Vector3(dist, Random.Range(-dist, dist), 0);
            case 2: return center + new Vector3(Random.Range(-dist, dist), dist, 0);
            default: return center + new Vector3(Random.Range(-dist, dist), -dist, 0);
        }
    }
}
