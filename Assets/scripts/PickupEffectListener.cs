using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class PickupEffectListener : MonoBehaviour
{
    private ParticleSystem pickupEffect;

    private void Awake()
    {
        pickupEffect = GetComponent<ParticleSystem>();
    }

    private void OnEnable()
    {
        Collectible.OnCollected += PlayEffect;
    }

    private void OnDisable()
    {
        Collectible.OnCollected -= PlayEffect;
    }

    private void PlayEffect(Vector3 position)
    {
        pickupEffect.Stop(true,
            ParticleSystemStopBehavior.StopEmittingAndClear);

        transform.position = position + Vector3.up * 0.5f;

        pickupEffect.Play();

        Debug.Log("Particle burst triggered at: " + position);
    }
}