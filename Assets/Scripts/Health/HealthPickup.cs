using UnityEngine;

/// <summary>
/// Med Kit / EP item / Shield item. Trigger Collider wale object par lagao.
/// Player par tag "Player" hona chahiye.
/// </summary>
[RequireComponent(typeof(Collider))]
public class HealthPickup : MonoBehaviour
{
    public enum PickupType { MedKit, EPItem, ShieldItem }

    [SerializeField] private PickupType type = PickupType.MedKit;
    [SerializeField] private float amount = 50f;
    [SerializeField] private bool destroyOnPickup = true;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null || health.IsDead) return;

        switch (type)
        {
            case PickupType.MedKit:     health.HealHP(amount);    break;
            case PickupType.EPItem:     health.AddEP(amount);     break;
            case PickupType.ShieldItem: health.AddShield(amount); break;
        }

        if (destroyOnPickup) Destroy(gameObject);
    }
}
