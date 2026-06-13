using System;
using UnityEngine;

public class HouseDetector : MonoBehaviour
{
    public Action CrookEntered;
    public Action CrookExited;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Crook>(out Crook crook) == true)
            CrookEntered?.Invoke();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Crook>(out Crook crook) == true)
            CrookExited?.Invoke();
    }
}
