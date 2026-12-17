using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopMenu : MonoBehaviour
{
    [System.Serializable]
    public class Row
    {
        public PowerUpType type;      // Speed or JumpHeight
        public string label = "Speed";
        public TMP_Text text;         // shows the level, bonus and cost
        public Button buyButton;
    }

    [SerializeField] private PlayerStats stats;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private Row[] rows;

    private void Awake()
    {
        foreach (Row row in rows)
        {
            Row r = row;
            r.buyButton.onClick.AddListener(() => Buy(r));
        }
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Buy(Row row)
    {
        Debug.Log("Buy clicked: " + row.label + " | coins " + CoinWallet.Coins + " | cost " + PermanentUpgrades.NextCost(row.type));

        if (!PermanentUpgrades.TryBuy(row.type))
        {
            Debug.Log("Purchase failed: not enough coins, or already at max level.");
            return;
        }

        if (stats != null) stats.RefreshPermanent(); // apply it straight away
        Refresh();
    }

    private void Refresh()
    {
        coinsText.text = "Coins: " + CoinWallet.Coins;

        foreach (Row row in rows)
        {
            int level = PermanentUpgrades.GetLevel(row.type);
            int bonus = Mathf.RoundToInt(PermanentUpgrades.GetBonus(row.type) * 100f);

            if (PermanentUpgrades.IsMaxed(row.type))
            {
                row.text.text = row.label + "  Lv " + level + "  +" + bonus + "%  (MAX)";
                row.buyButton.interactable = false;
            }
            else
            {
                int cost = PermanentUpgrades.NextCost(row.type);
                row.text.text = row.label + "  Lv " + level + "  +" + bonus + "%  Cost: " + cost;
                row.buyButton.interactable = CoinWallet.Coins >= cost;
            }
        }
    }

    // Testing only: in Play mode, right-click this component's header in the Inspector.
    [ContextMenu("Give 100 coins")]
    private void GiveCoins()
    {
        CoinWallet.Add(100);
        Refresh();
    }

    [ContextMenu("Reset all saves")]
    private void ResetSaves()
    {
        PlayerPrefs.DeleteAll();
        if (stats != null) stats.RefreshPermanent();
        Refresh();
    }
}