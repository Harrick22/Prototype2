using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopMenu : MonoBehaviour
{
    [System.Serializable]
    public class Row
    {
        public PowerUpType type;      
        public string label = "Speed";
        public TMP_Text text;        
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
       

        if (!PermanentUpgrades.TryBuy(row.type))
        {
            
            return;
        }

        if (stats != null) stats.RefreshPermanent(); 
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
    
   // private void GiveCoins()
    //{
     //   CoinWallet.Add(100);
     //   Refresh();
  // }

    
  //  private void ResetSaves()
  //  {
     //   PlayerPrefs.DeleteAll();
     //   if (stats != null) stats.RefreshPermanent();
      //  Refresh();
   // }
}