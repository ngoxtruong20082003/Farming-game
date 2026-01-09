using System.IO;
using UnityEngine;

public class SaveController : MonoBehaviour
{
    [SerializeField] private Transform player;
    private InventoryController inventoryController;

    private string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    void Start()
    {
        inventoryController = FindAnyObjectByType<InventoryController>();
        LoadGame();
    }

    public void SaveGame()
    {
        SaveData data = new SaveData
        {
            playerPosition = player.position,
            inventorySaveData = inventoryController.GetInventoryItems()
        };

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(SavePath, json);
        Debug.Log($"Game saved: {SavePath}");
    }

    public void LoadGame()
    {
        if (!File.Exists(SavePath)) return;

        string json = File.ReadAllText(SavePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        player.position = data.playerPosition;
        inventoryController.SetInventoryItem(data.inventorySaveData);

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
