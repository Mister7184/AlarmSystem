using System;
using UnityEngine;

public class HouseDetector : MonoBehaviour
{
    public Action<bool> CrookStateChanged;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Crook>(out Crook crook) == true)
            CrookStateChanged?.Invoke(true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Crook>(out Crook crook) == true)
            CrookStateChanged?.Invoke(false);
    }
}
