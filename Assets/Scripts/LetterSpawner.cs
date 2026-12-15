using System.Collections.Generic;
using UnityEngine;


public class LetterSpawner : MonoBehaviour
{
    [SerializeField] private GameObject letterPrefab;      
    [SerializeField] private LetterData[] letterTypes;    
    [SerializeField] private int lettersInPlay = 2;       

   
    [SerializeField] private Transform spawnPointsParent;
    [SerializeField] private float minDistanceFromPlayer = 8f;   
    [SerializeField] private float minDistanceFromOtherLetters = 2f;
    [SerializeField] private float spawnHeight = 0.1f;

    [SerializeField] private float checkInterval = 0.5f;  
    [SerializeField] private float spawnDelay = 1f;     

    private Transform player;
    private float nextCheck;
    private float pendingSpawnAt = -1f;

    private void Start()
    {
        PlayerController p = FindAnyObjectByType<PlayerController>();
        if (p != null) player = p.transform;

        // Cartas iniciais.
        int missing = MissingLetters();
        for (int i = 0; i < missing; i++) SpawnOne();
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        // Se já tem um surgimento agendado, espera o tempo passar.
        if (pendingSpawnAt >= 0f)
        {
            if (Time.time >= pendingSpawnAt)
            {
                pendingSpawnAt = -1f;
                if (MissingLetters() > 0) SpawnOne();
            }
            return;
        }

        if (Time.time < nextCheck) return;
        nextCheck = Time.time + checkInterval;

        if (MissingLetters() > 0) pendingSpawnAt = Time.time + spawnDelay;
    }

    private int MissingLetters()
    {
        int inWorld = FindObjectsByType<LetterPickup>().Length;
        int inBag = InventorySystem.Instance != null ? InventorySystem.Instance.Letters.Count : 0;
        return Mathf.Max(0, lettersInPlay - inWorld - inBag);
    }

    private void SpawnOne()
    {
        if (letterPrefab == null || letterTypes == null || letterTypes.Length == 0) return;

        Transform point = PickSpawnPoint();
        if (point == null) return;

        LetterData data = letterTypes[Random.Range(0, letterTypes.Length)];
        GameObject go = Instantiate(letterPrefab, point.position + Vector3.up * spawnHeight, Quaternion.identity);

        LetterPickup pickup = go.GetComponent<LetterPickup>();
        if (pickup != null) pickup.Setup(data, false);
    }

    private Transform PickSpawnPoint()
    {
        if (spawnPointsParent == null || spawnPointsParent.childCount == 0) return null;

        LetterPickup[] letters = FindObjectsByType<LetterPickup>();

        List<Transform> good = new List<Transform>();
        List<Transform> all = new List<Transform>();

        foreach (Transform t in spawnPointsParent)
        {
            all.Add(t);

            if (player != null && Flat(t.position - player.position).magnitude < minDistanceFromPlayer) continue;

            bool tooClose = false;
            foreach (LetterPickup l in letters)
            {
                if (Flat(t.position - l.transform.position).magnitude < minDistanceFromOtherLetters)
                {
                    tooClose = true;
                    break;
                }
            }
            if (!tooClose) good.Add(t);
        }

        List<Transform> pool = good.Count > 0 ? good : all;
        return pool[Random.Range(0, pool.Count)];
    }

    private static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v;
    }

    private void OnDrawGizmos()
    {
        if (spawnPointsParent == null) return;
        Gizmos.color = Color.yellow;
        foreach (Transform t in spawnPointsParent)
            Gizmos.DrawWireSphere(t.position + Vector3.up * 0.3f, 0.4f);
    }
}