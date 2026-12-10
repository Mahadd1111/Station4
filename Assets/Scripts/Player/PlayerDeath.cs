using System;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] disableOnDeath;

    public event Action Died;

    public bool IsDead { get; private set; }

    public void Kill()
    {
        if (IsDead)
        {
            return;
        }

        IsDead = true;

        foreach (MonoBehaviour component in disableOnDeath)
        {
            if (component != null)
            {
                component.enabled = false;
            }
        }

        Died?.Invoke();
    }
}
