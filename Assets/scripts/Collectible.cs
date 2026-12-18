using System;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public static event Action<Vector3> OnCollected;

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        collected = true;

        OnCollected?.Invoke(transform.position);

        Debug.Log("Collectible picked up!");

        Destroy(gameObject);
    }
}