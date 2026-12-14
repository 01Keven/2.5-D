using System.Collections.Generic;
using UnityEngine;

// NOVO. Mantém sempre um número de cartas "em jogo" (no mapa + na mochila).
// Quando o carteiro entrega uma carta (ou o cachorro destrói uma), uma carta nova surge
// em um ponto aleatório. Vai em um objeto vazio "LetterSpawner" da cena Game.
public class LetterSpawner : MonoBehaviour
{
    [Header("Cartas")]
    [SerializeField] private GameObject letterPrefab;      // o prefab "Letter"
    [SerializeField] private LetterData[] letterTypes;     // Carta_Azul, Carta_Verde, Carta_Vermelha...
    [SerializeField] private int lettersInPlay = 2;        // quantas cartas existem ao mesmo tempo (mapa + mochila)

    [Header("Pontos de surgimento")]
    [Tooltip("Objeto vazio cujos FILHOS são os pontos onde as cartas podem surgir.")]
    [SerializeField] private Transform spawnPointsParent;
    [SerializeField] private float minDistanceFromPlayer = 8f;   // não surge em cima do carteiro
    [SerializeField] private float minDistanceFromOtherLetters = 2f;
    [SerializeField] private float spawnHeight = 0.1f;

    [Header("Ritmo")]
    [SerializeField] private float checkInterval = 0.5f;  // de quanto em quanto tempo confere se falta carta
    [SerializeField] private float spawnDelay = 1f;       // espera antes de surgir a carta nova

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

    // Quantas cartas faltam para chegar em "lettersInPlay".
    private int MissingLetters()
    {
        int inWorld = FindObjectsByType<LetterPickup>(FindObjectsSortMode.None).Length;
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

    // Sorteia um ponto longe do carteiro e das outras cartas. Se não houver, aceita qualquer um.
    private Transform PickSpawnPoint()
    {
        if (spawnPointsParent == null || spawnPointsParent.childCount == 0) return null;

        LetterPickup[] letters = FindObjectsByType<LetterPickup>(FindObjectsSortMode.None);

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

    // Mostra os pontos de surgimento na Scene (bolinhas amarelas).
    private void OnDrawGizmos()
    {
        if (spawnPointsParent == null) return;
        Gizmos.color = Color.yellow;
        foreach (Transform t in spawnPointsParent)
            Gizmos.DrawWireSphere(t.position + Vector3.up * 0.3f, 0.4f);
    }
}