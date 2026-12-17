using UnityEngine;

public static class PermanentUpgrades
{
    public const int MaxLevel = 10;
    private const float BonusPerLevel = 0.05f;  // +5% per level
    private const int BaseCost = 10;            // level 1 costs 10, level 2 costs 20, and so on

    private static string Key(PowerUpType type) => "Upgrade_" + type;

    public static int GetLevel(PowerUpType type) => PlayerPrefs.GetInt(Key(type), 0);

    public static float GetBonus(PowerUpType type) => GetLevel(type) * BonusPerLevel;

    public static int NextCost(PowerUpType type) => BaseCost * (GetLevel(type) + 1);

    public static bool IsMaxed(PowerUpType type) => GetLevel(type) >= MaxLevel;

    public static bool TryBuy(PowerUpType type)
    {
        if (IsMaxed(type)) return false;
        if (!CoinWallet.Spend(NextCost(type))) return false;

        PlayerPrefs.SetInt(Key(type), GetLevel(type) + 1);
        PlayerPrefs.Save();
        return true;
    }
}