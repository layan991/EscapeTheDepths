using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 5;

    public event Action<int> Changed;   // sends hearts left
    public event Action Died;

    private int current;

    public int Current => current;
    public bool IsDead => current <= 0;

    void Awake()
    {
        current = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;

        current = Mathf.Max(current - amount, 0);
        Debug.Log(name + " hearts: " + current);
        Changed?.Invoke(current);

        if (IsDead) Died?.Invoke();
    }

    public void Refill()
    {
        current = maxHealth;
        Changed?.Invoke(current);
    }
}