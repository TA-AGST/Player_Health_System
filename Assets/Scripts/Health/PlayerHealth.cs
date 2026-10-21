using System;
using UnityEngine;

// Handles HP, EP, SP and helmet/vest armor for the player.
// It does not know about the UI, it only raises events.
public class PlayerHealth : MonoBehaviour
{
    [Header("Max Values")]
    [SerializeField] private float maxHP = 200f;
    [SerializeField] private float maxEP = 250f;
    [SerializeField] private float maxSP = 25f;

    [Header("Starting Values")]
    [SerializeField] private float startHP = 200f;
    [SerializeField] private float startEP = 250f;
    [SerializeField] private float startSP = 25f;

    [Header("EP to HP")]
    [SerializeField] private float convertInterval = 1f;  // seconds between each conversion
    [SerializeField] private float convertAmount = 1f;    // 1 EP gives 1 HP

    [Header("Shield")]
    [SerializeField] private float spResetTime = 20f;     // SP refills every 20 seconds

    [Header("Armor (index 0 = level 1)")]
    [SerializeField] private float[] helmetMaxDurability = { 100f, 150f, 200f };
    [SerializeField] private float[] vestMaxDurability = { 100f, 150f, 200f };
    [SerializeField] private float[] helmetReduction = { 0.20f, 0.30f, 0.40f };  // 0.2 = 20% less damage
    [SerializeField] private float[] vestReduction = { 0.25f, 0.35f, 0.45f };
    [SerializeField] private float repairPercent = 0.4f;

    [Header("Button Values")]
    [SerializeField] private float fireMinDamage = 30f;
    [SerializeField] private float fireMaxDamage = 160f;
    [SerializeField] private float medkitHeal = 85f;
    [SerializeField] private float enhealerEP = 25f;
    [SerializeField] private float enhealerHP = 25f;

    [Header("On Death")]
    [SerializeField] private Behaviour[] disableOnDeath;  // scripts to turn off when dead

    public float CurrentHP { get; private set; }
    public float CurrentEP { get; private set; }
    public float CurrentSP { get; private set; }
    public float MaxHP => maxHP;
    public float MaxEP => maxEP;
    public float MaxSP => maxSP;
    public bool IsDead { get; private set; }

    public int HelmetLevel { get; private set; } = 1;
    public int VestLevel { get; private set; } = 1;
    public float HelmetDurability { get; private set; }
    public float VestDurability { get; private set; }
    public float HelmetMax => helmetMaxDurability[HelmetLevel - 1];
    public float VestMax => vestMaxDurability[VestLevel - 1];

    public event Action OnStatsChanged;
    public event Action<float> OnShieldHit;
    public event Action<float> OnHPHit;
    public event Action<float> OnEPHealed;
    public event Action OnDied;
    public event Action OnRevived;

    private float convertTimer;
    private float spTimer;

    private void Awake()
    {
        ResetStats();
    }

    private void Update()
    {
        if (IsDead) return;

        RefillShield();
        ConvertEPToHP();
    }

    // SP goes back to max every spResetTime seconds
    private void RefillShield()
    {
        spTimer += Time.deltaTime;
        if (spTimer < spResetTime) return;

        spTimer = 0f;
        if (CurrentSP < maxSP)
        {
            CurrentSP = maxSP;
            OnStatsChanged?.Invoke();
        }
    }

    // When HP is low, spend EP to get HP back
    private void ConvertEPToHP()
    {
        if (CurrentHP >= maxHP || CurrentEP <= 0f)
        {
            convertTimer = 0f;
            return;
        }

        convertTimer += Time.deltaTime;
        if (convertTimer < convertInterval) return;

        convertTimer -= convertInterval;
        float amount = Mathf.Min(convertAmount, CurrentEP, maxHP - CurrentHP);
        CurrentEP -= amount;
        CurrentHP += amount;
        OnEPHealed?.Invoke(amount);
        OnStatsChanged?.Invoke();
    }

    // ---------- Damage ----------

    public void Fire()
    {
        TakeDamage(UnityEngine.Random.Range(fireMinDamage, fireMaxDamage + 1f));
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        // Armor reduces the damage and loses durability
        float reduction = 0f;
        if (HelmetDurability > 0f)
        {
            float r = helmetReduction[HelmetLevel - 1];
            HelmetDurability = Mathf.Max(0f, HelmetDurability - amount * r);
            reduction += r;
        }
        if (VestDurability > 0f)
        {
            float r = vestReduction[VestLevel - 1];
            VestDurability = Mathf.Max(0f, VestDurability - amount * r);
            reduction += r;
        }
        float remaining = Mathf.Round(amount * (1f - reduction));

        // Shield takes damage first
        if (CurrentSP > 0f)
        {
            float absorbed = Mathf.Min(CurrentSP, remaining);
            CurrentSP -= absorbed;
            remaining -= absorbed;
            OnShieldHit?.Invoke(absorbed);
        }

        // Whatever is left hits HP
        if (remaining > 0f)
        {
            CurrentHP = Mathf.Max(0f, CurrentHP - remaining);
            OnHPHit?.Invoke(remaining);
        }

        OnStatsChanged?.Invoke();

        if (CurrentHP <= 0f) Die();
    }

    // ---------- Healing items ----------

    public void HealHP(float amount)
    {
        if (IsDead || amount <= 0f) return;
        CurrentHP = Mathf.Min(maxHP, CurrentHP + amount);
        OnStatsChanged?.Invoke();
    }

    public void AddEP(float amount)
    {
        if (IsDead || amount <= 0f) return;
        CurrentEP = Mathf.Min(maxEP, CurrentEP + amount);
        OnStatsChanged?.Invoke();
    }

    public void AddShield(float amount)
    {
        if (IsDead || amount <= 0f) return;
        CurrentSP = Mathf.Min(maxSP, CurrentSP + amount);
        OnStatsChanged?.Invoke();
    }

    public void UseMedKit()
    {
        HealHP(medkitHeal);
    }

    // Enhealer gives both EP and HP
    public void UseEnhealer()
    {
        if (IsDead) return;
        CurrentEP = Mathf.Min(maxEP, CurrentEP + enhealerEP);
        CurrentHP = Mathf.Min(maxHP, CurrentHP + enhealerHP);
        OnStatsChanged?.Invoke();
    }

    // ---------- Armor ----------

    public void RepairArmor()
    {
        if (IsDead) return;
        HelmetDurability = Mathf.Min(HelmetMax, HelmetDurability + HelmetMax * repairPercent);
        VestDurability = Mathf.Min(VestMax, VestDurability + VestMax * repairPercent);
        OnStatsChanged?.Invoke();
    }

    public void UpgradeArmor()
    {
        if (IsDead) return;

        if (HelmetLevel < 3)
        {
            HelmetLevel++;
            HelmetDurability = HelmetMax;
        }
        if (VestLevel < 3)
        {
            VestLevel++;
            VestDurability = VestMax;
        }
        OnStatsChanged?.Invoke();
    }

    public void DegradeArmor()
    {
        if (IsDead) return;

        if (HelmetLevel > 1) HelmetLevel--;
        if (VestLevel > 1) VestLevel--;

        // durability cannot be more than the new max
        HelmetDurability = Mathf.Min(HelmetDurability, HelmetMax);
        VestDurability = Mathf.Min(VestDurability, VestMax);
        OnStatsChanged?.Invoke();
    }

    // ---------- Reset and death ----------

    public void ResetStats()
    {
        bool wasDead = IsDead;
        IsDead = false;

        CurrentHP = Mathf.Clamp(startHP, 0f, maxHP);
        CurrentEP = Mathf.Clamp(startEP, 0f, maxEP);
        CurrentSP = Mathf.Clamp(startSP, 0f, maxSP);

        HelmetLevel = 1;
        VestLevel = 1;
        HelmetDurability = HelmetMax;
        VestDurability = VestMax;

        convertTimer = 0f;
        spTimer = 0f;

        SetScriptsEnabled(true);
        OnStatsChanged?.Invoke();
        if (wasDead) OnRevived?.Invoke();
    }

    public void KillPlayer()
    {
        if (IsDead) return;
        CurrentHP = 0f;
        CurrentSP = 0f;
        OnStatsChanged?.Invoke();
        Die();
    }

    private void Die()
    {
        if (IsDead) return;
        IsDead = true;
        SetScriptsEnabled(false);
        OnDied?.Invoke();
    }

    private void SetScriptsEnabled(bool state)
    {
        if (disableOnDeath == null) return;

        foreach (Behaviour script in disableOnDeath)
        {
            if (script != null) script.enabled = state;
        }
    }
}
