using UnityEngine;

// Functions called by the UI buttons (set in each Button's OnClick)
public class HealthDebugButtons : MonoBehaviour
{
    [SerializeField] private PlayerHealth player;

    public void Fire()
    {
        if (HasPlayer()) player.Fire();
    }

    public void UpgradeArmor()
    {
        if (HasPlayer()) player.UpgradeArmor();
    }

    public void DegradeArmor()
    {
        if (HasPlayer()) player.DegradeArmor();
    }

    public void RepairArmor()
    {
        if (HasPlayer()) player.RepairArmor();
    }

    public void Enhealer()
    {
        if (HasPlayer()) player.UseEnhealer();
    }

    public void MedKit()
    {
        if (HasPlayer()) player.UseMedKit();
    }

    public void ResetStats()
    {
        if (HasPlayer()) player.ResetStats();
    }

    private bool HasPlayer()
    {
        if (player != null) return true;

        Debug.LogWarning("HealthDebugButtons: player is not assigned", this);
        return false;
    }
}
