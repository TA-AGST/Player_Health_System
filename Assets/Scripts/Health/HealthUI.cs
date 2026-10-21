using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows the player stats on the canvas.
// It listens to PlayerHealth events and moves the bars smoothly.
public class HealthUI : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private PlayerHealth player;

    [Header("Bar Fills")]
    [SerializeField] private RectTransform hpFill;
    [SerializeField] private RectTransform epFill;
    [SerializeField] private RectTransform spFill;

    [Header("Texts")]
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text epText;
    [SerializeField] private TMP_Text spText;

    [Header("Armor Icons (Image Type = Filled, Vertical)")]
    [SerializeField] private Image helmetFill;
    [SerializeField] private Image vestFill;
    [SerializeField] private GameObject[] helmetLines;  // 1 line = level 1, 2 = level 2, 3 = level 3
    [SerializeField] private GameObject[] vestLines;

    [Header("Flash")]
    [SerializeField] private Image hpFlashImage;
    [SerializeField] private Image shieldFlashImage;
    [SerializeField] private float flashStartAlpha = 0.45f;
    [SerializeField] private float flashFadeSpeed = 2.5f;

    [Header("Heal Text / Death")]
    [SerializeField] private TMP_Text healText;
    [SerializeField] private float healFloatSpeed = 40f;
    [SerializeField] private float healFadeSpeed = 1.5f;
    [SerializeField] private GameObject eliminatedPanel;

    [Header("Smoothing")]
    [SerializeField] private float lerpSpeed = 8f;

    // values currently drawn on screen (they move toward the real values)
    private float hpShown, epShown, spShown;
    private float helmetShown, vestShown;

    private float hpFlashAlpha, shieldFlashAlpha, healAlpha;
    private Vector2 healStartPos;

    private void Awake()
    {
        if (healText != null) healStartPos = healText.rectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
        if (player == null) return;

        player.OnStatsChanged += RefreshTexts;
        player.OnShieldHit += OnShieldHit;
        player.OnHPHit += OnHPHit;
        player.OnEPHealed += OnEPHealed;
        player.OnDied += OnDied;
        player.OnRevived += OnRevived;
    }

    private void OnDisable()
    {
        if (player == null) return;

        player.OnStatsChanged -= RefreshTexts;
        player.OnShieldHit -= OnShieldHit;
        player.OnHPHit -= OnHPHit;
        player.OnEPHealed -= OnEPHealed;
        player.OnDied -= OnDied;
        player.OnRevived -= OnRevived;
    }

    private void Start()
    {
        if (player == null)
        {
            Debug.LogWarning("HealthUI: player is not assigned", this);
            return;
        }

        hpShown = player.CurrentHP;
        epShown = player.CurrentEP;
        spShown = player.CurrentSP;
        helmetShown = GetRatio(player.HelmetDurability, player.HelmetMax);
        vestShown = GetRatio(player.VestDurability, player.VestMax);

        if (eliminatedPanel != null) eliminatedPanel.SetActive(player.IsDead);

        RefreshTexts();
        UpdateBars();
        SetAlpha(hpFlashImage, 0f);
        SetAlpha(shieldFlashImage, 0f);
        SetAlpha(healText, 0f);
    }

    private void Update()
    {
        if (player == null) return;

        // move shown values toward real values
        float t = 1f - Mathf.Exp(-lerpSpeed * Time.deltaTime);
        hpShown = Mathf.Lerp(hpShown, player.CurrentHP, t);
        epShown = Mathf.Lerp(epShown, player.CurrentEP, t);
        spShown = Mathf.Lerp(spShown, player.CurrentSP, t);
        helmetShown = Mathf.Lerp(helmetShown, GetRatio(player.HelmetDurability, player.HelmetMax), t);
        vestShown = Mathf.Lerp(vestShown, GetRatio(player.VestDurability, player.VestMax), t);
        UpdateBars();

        UpdateFlash();
        UpdateHealText();
    }

    private void UpdateBars()
    {
        SetBar(hpFill, hpShown, player.MaxHP);
        SetBar(epFill, epShown, player.MaxEP);
        SetBar(spFill, spShown, player.MaxSP);

        // armor icons drain from top to bottom
        if (helmetFill != null) helmetFill.fillAmount = helmetShown;
        if (vestFill != null) vestFill.fillAmount = vestShown;
    }

    private void UpdateFlash()
    {
        hpFlashAlpha = Mathf.MoveTowards(hpFlashAlpha, 0f, flashFadeSpeed * Time.deltaTime);
        shieldFlashAlpha = Mathf.MoveTowards(shieldFlashAlpha, 0f, flashFadeSpeed * Time.deltaTime);
        SetAlpha(hpFlashImage, hpFlashAlpha);
        SetAlpha(shieldFlashImage, shieldFlashAlpha);
    }

    // "+1 HP" text floats up and fades out
    private void UpdateHealText()
    {
        if (healText == null || healAlpha <= 0f) return;

        healAlpha = Mathf.MoveTowards(healAlpha, 0f, healFadeSpeed * Time.deltaTime);
        healText.rectTransform.anchoredPosition += Vector2.up * healFloatSpeed * Time.deltaTime;
        SetAlpha(healText, healAlpha);
    }

    private void RefreshTexts()
    {
        if (player == null) return;

        if (hpText != null)
            hpText.text = "HP <color=#FFFFFF>" + Mathf.CeilToInt(player.CurrentHP) + "/" + Mathf.CeilToInt(player.MaxHP) + "</color>";
        if (epText != null)
            epText.text = "EP <color=#F5C400>" + Mathf.CeilToInt(player.CurrentEP) + "/" + Mathf.CeilToInt(player.MaxEP) + "</color>";
        if (spText != null)
            spText.text = "SP <color=#00FFFF>" + Mathf.CeilToInt(player.CurrentSP) + "/" + Mathf.CeilToInt(player.MaxSP) + "</color>";

        ShowLines(helmetLines, player.HelmetLevel);
        ShowLines(vestLines, player.VestLevel);
    }

    // show only as many lines as the armor level
    private void ShowLines(GameObject[] lines, int level)
    {
        if (lines == null) return;

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i] != null) lines[i].SetActive(i < level);
        }
    }

    private void OnShieldHit(float amount)
    {
        shieldFlashAlpha = flashStartAlpha;
    }

    private void OnHPHit(float amount)
    {
        hpFlashAlpha = flashStartAlpha;
    }

    private void OnEPHealed(float hp)
    {
        if (healText == null) return;

        healText.text = "+" + Mathf.RoundToInt(hp) + " HP";
        healText.rectTransform.anchoredPosition = healStartPos;
        healAlpha = 1f;
        SetAlpha(healText, 1f);
    }

    private void OnDied()
    {
        if (eliminatedPanel != null) eliminatedPanel.SetActive(true);
    }

    private void OnRevived()
    {
        if (eliminatedPanel != null) eliminatedPanel.SetActive(false);
    }

    private float GetRatio(float value, float max)
    {
        if (max <= 0f) return 0f;
        return Mathf.Clamp01(value / max);
    }

    private void SetBar(RectTransform fill, float value, float max)
    {
        if (fill == null) return;
        fill.anchorMax = new Vector2(GetRatio(value, max), fill.anchorMax.y);
    }

    private void SetAlpha(Graphic graphic, float alpha)
    {
        if (graphic == null) return;

        Color c = graphic.color;
        c.a = alpha;
        graphic.color = c;
    }
}
