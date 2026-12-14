using System;
using System.Collections.Generic;
using UnityEngine;

// Inventário do carteiro: lista de cartas com número máximo de slots.
// Vai no GameObject "InventorySystem" da cena Game.
public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance { get; private set; }

    [SerializeField] private int maxSlots = 3;
    [SerializeField] private GameObject letterPrefab; // prefab "Letter"

    private readonly List<LetterData> letters = new List<LetterData>();

    public int MaxSlots => maxSlots;
    public IReadOnlyList<LetterData> Letters => letters;
    public bool HasSpace => letters.Count < maxSlots;

    public event Action OnChanged;

    private void Awake()
    {
        Instance = this;
    }

    // O carteiro está carregando alguma carta para esta casa? (usado pelo marcador e pela seta)
    public bool HasLetterFor(string houseId)
    {
        for (int i = 0; i < letters.Count; i++)
            if (letters[i].DestinationId == houseId) return true;
        return false;
    }

    // COLETA
    public bool TryAdd(LetterData letter)
    {
        if (letter == null || !HasSpace) return false;
        letters.Add(letter);
        OnChanged?.Invoke();
        return true;
    }

    // USO: entrega a carta que tem o destino dessa casa.
    public bool TryDeliver(string houseId, out LetterData delivered)
    {
        for (int i = 0; i < letters.Count; i++)
        {
            if (letters[i].DestinationId == houseId)
            {
                delivered = letters[i];
                letters.RemoveAt(i);
                OnChanged?.Invoke();
                return true;
            }
        }
        delivered = null;
        return false;
    }

    // O cachorro pegou o carteiro: a última carta cai no chão.
    public void DropOne(Vector3 position)
    {
        if (letters.Count == 0) return;

        int last = letters.Count - 1;
        LetterData letter = letters[last];
        letters.RemoveAt(last);
        OnChanged?.Invoke();

        GameObject go = Instantiate(letterPrefab, position + Vector3.up * 0.8f, Quaternion.identity);

        LetterPickup pickup = go.GetComponent<LetterPickup>();
        if (pickup != null) pickup.Setup(letter, true);

        // A carta salta um pouco para um lado qualquer do chão.
        Rigidbody rb = go.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 kick = new Vector3(UnityEngine.Random.Range(-2f, 2f), 4f, UnityEngine.Random.Range(-2f, 2f));
            rb.AddForce(kick, ForceMode.VelocityChange);
        }
    }
}