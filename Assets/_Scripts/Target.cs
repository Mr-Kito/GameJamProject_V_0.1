using System;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    public static event Action<Target> StateChanged;

    private readonly HashSet<Arrow> arrowsInside = new HashSet<Arrow>();

    private void Awake()
    {
        foreach (Collider2D c in GetComponentsInChildren<Collider2D>())
            c.isTrigger = true;
    }

    public bool HasArrow
    {
        get
        {
            arrowsInside.RemoveWhere(a => a == null);
            return arrowsInside.Count > 0;
        }
    }

    public bool IsAlive => !HasArrow;

    public void NotifyArrowEntered(Arrow arrow)
    {
        if (arrow == null) return;

        if (arrowsInside.Add(arrow))
            StateChanged?.Invoke(this);
    }

    public void NotifyArrowLeft(Arrow arrow)
    {
        if (arrow == null) return;

        if (arrowsInside.Remove(arrow))
            StateChanged?.Invoke(this);
    }

    private void Update()
    {
        if (arrowsInside.RemoveWhere(a => a == null) > 0)
            StateChanged?.Invoke(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        NotifyArrowEntered(other.GetComponentInParent<Arrow>());
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        NotifyArrowLeft(other.GetComponentInParent<Arrow>());
    }
}
