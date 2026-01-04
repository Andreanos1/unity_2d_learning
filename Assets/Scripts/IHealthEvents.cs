using System;
using UnityEngine;

public interface IHealthEvents
{
    int CurrentHealth { get; }
    int MaxHealth { get; }

    event Action<int, GameObject> Damaged; // amount, instigator
    event Action<int> Healed;              // amount
    event Action Died;
}
