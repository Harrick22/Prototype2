using TMPro;
using UnityEngine;

public class CoinHud : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;

    private void OnEnable()
    {
        CoinWallet.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        CoinWallet.Changed -= Refresh;
    }

    private void Refresh()
    {
        coinsText.text = "Coins: " + CoinWallet.Coins;
    }
}
