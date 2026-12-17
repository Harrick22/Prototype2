using System;
using UnityEngine;

public static class CoinWallet
{
    private const string Key = "Coins";

    public static event Action Changed;

    public static int Coins => PlayerPrefs.GetInt(Key, 0);

    public static void Add(int amount)
    {
        PlayerPrefs.SetInt(Key, Coins + amount);
        PlayerPrefs.Save();
        Debug.Log("Coins: " + Coins);
        Changed?.Invoke();
    }

    public static bool Spend(int amount)
    {
        if (Coins < amount) return false;

        PlayerPrefs.SetInt(Key, Coins - amount);
        PlayerPrefs.Save();
        Changed?.Invoke();
        return true;
    }
}