using System;
using UnityEngine;

public class Coins : MonoBehaviour, IItem
{
    public static event Action<int> OnCoinCollect;
    public int value = 5;
    public void Collect()
    {
        OnCoinCollect.Invoke(value);
        Destroy(gameObject);
    }
}
