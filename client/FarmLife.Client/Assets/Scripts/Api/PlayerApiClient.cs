using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class PlayerApiClient : MonoBehaviour
{
    [Header("Backend API")]
    [SerializeField] private string baseUrl = "http://localhost:5157";
    [SerializeField] private string demoPlayerId = "11111111-1111-1111-1111-111111111111";

    [Header("UI")]
    [SerializeField] private TMP_Text resourceText;

    public void LoadDemoPlayer()
    {
        StartCoroutine(LoadPlayerCoroutine());
    }

    private IEnumerator LoadPlayerCoroutine()
    {
        if (resourceText != null)
        {
            resourceText.text = "Đang tải dữ liệu người chơi...";
        }

        string url = $"{baseUrl}/api/player/{demoPlayerId}";

        using UnityWebRequest request = UnityWebRequest.Get(url);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            string errorMessage = $"Lỗi gọi API:\n{request.error}\n\nURL:\n{url}";
            Debug.LogError(errorMessage);

            if (resourceText != null)
            {
                resourceText.text = errorMessage;
            }

            yield break;
        }

        string json = request.downloadHandler.text;
        Debug.Log("Player API Response: " + json);

        PlayerProfileResponse player = JsonUtility.FromJson<PlayerProfileResponse>(json);

        if (player == null)
        {
            if (resourceText != null)
            {
                resourceText.text = "Không đọc được dữ liệu người chơi.";
            }

            yield break;
        }

        RenderPlayerInfo(player);
    }

    private void RenderPlayerInfo(PlayerProfileResponse player)
    {
        int carrotSeed = 0;
        int carrotCrop = 0;
        int fireSeed = 0;

        if (player.inventoryItems != null)
        {
            foreach (InventoryItemResponse item in player.inventoryItems)
            {
                if (item.itemCode == "carrot_seed")
                {
                    carrotSeed = item.quantity;
                }
                else if (item.itemCode == "carrot_crop")
                {
                    carrotCrop = item.quantity;
                }
                else if (item.itemCode == "fire_seed")
                {
                    fireSeed = item.quantity;
                }
            }
        }

        if (resourceText != null)
        {
            resourceText.text =
                $"Người chơi: {player.displayName}\n" +
                $"Cấp độ: {player.level}\n" +
                $"Kinh nghiệm: {player.exp}\n" +
                $"Xu: {player.coins}\n" +
                $"Năng lượng: {player.energy}\n\n" +
                $"Hạt cà rốt: {carrotSeed}\n" +
                $"Cà rốt: {carrotCrop}\n" +
                $"Hạt lửa: {fireSeed}";
        }
    }
}

[Serializable]
public class PlayerProfileResponse
{
    public string id;
    public string displayName;
    public int level;
    public int exp;
    public int coins;
    public int energy;
    public InventoryItemResponse[] inventoryItems;
}

[Serializable]
public class InventoryItemResponse
{
    public string itemCode;
    public string itemName;
    public string itemType;
    public string rarity;
    public int sellPrice;
    public int quantity;
}