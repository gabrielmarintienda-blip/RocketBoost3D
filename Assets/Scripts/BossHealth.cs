using System;
using UnityEngine;
using UnityEngine.Events;

public class BossHealth : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 300f;
    [Tooltip("Cap per hit, so the charged shot (9999 damage) can't one-shot the boss")]
    [SerializeField] private float maxDamagePerHit = 60f;

    [Header("HUD")]
    [SerializeField] private GameObject healthBarRoot;
    [SerializeField] private RectTransform healthBarFill;
    [Tooltip("Tick if the bar is a vertical one (like the fuel bar) or a copy of it rotated 90 degrees")]
    [SerializeField] private bool shrinkHeight = false;
    [Tooltip("How fast the bar catches up with the real health, in full bars per second")]
    [SerializeField] private float barSmoothSpeed = 0.75f;

    [Header("Feedback")]
    [SerializeField] private ParticleSystem hitParticles;
    [SerializeField] private ParticleSystem deathParticles;
    [SerializeField] private float destroyDelay = 2f;

    [Header("Events")]
    public UnityEvent onDeath; // Hook the victory here (see setup)

    public event Action Died;

    public bool IsDead { get; private set; }
    public float HealthFraction => currentHealth / maxHealth;

    private float currentHealth;
    private bool fightStarted;
    private Vector3 barBaseScale;
    private float displayedFraction = 1f;

    void Awake()
    {
        currentHealth = maxHealth;

        if (healthBarRoot != null) healthBarRoot.SetActive(false);
    }

    void Update()
    {
        if (!fightStarted || healthBarFill == null) return;

        // The bar glides towards the real health instead of jumping
        float target = Mathf.Clamp01(currentHealth / maxHealth);
        if (Mathf.Approximately(displayedFraction, target)) return;

        displayedFraction = Mathf.MoveTowards(displayedFraction, target, barSmoothSpeed * Time.deltaTime);
        ApplyBar(displayedFraction);
    }

    // Called by BossController when the fight starts. Before that the boss can't be hurt
    public void Begin()
    {
        fightStarted = true;

        if (healthBarRoot != null) healthBarRoot.SetActive(true);

        if (healthBarFill != null)
        {
            SetupBar();
            displayedFraction = 1f;
            ApplyBar(1f);
        }
    }

    public void TakeDamage(float damage, Vector3 hitPoint)
    {
        if (IsDead || !fightStarted) return;

        currentHealth -= Mathf.Min(damage, maxDamagePerHit);
        currentHealth = Mathf.Max(currentHealth, 0f);

        if (hitParticles != null)
        {
            hitParticles.transform.position = hitPoint;
            hitParticles.Play();
        }

        if (currentHealth <= 0f) Die();
    }

    private void Die()
    {
        IsDead = true;

        if (healthBarRoot != null) healthBarRoot.SetActive(false);
        if (deathParticles != null) deathParticles.Play();

        // No more hits or collisions while the death effect plays
        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.enabled = false;

        onDeath.Invoke();
        Died?.Invoke();

        Destroy(gameObject, destroyDelay);
    }

    // Puts the pivot on the edge that stays fixed (left edge for a horizontal bar,
    // bottom edge for a vertical one) without moving the bar visually.
    // Scaling then shrinks it from the other end, whatever its anchors or rotation.
    private void SetupBar()
    {
        Canvas.ForceUpdateCanvases();

        Vector3[] corners = new Vector3[4];
        healthBarFill.GetWorldCorners(corners); // 0 = bottom-left, 1 = top-left, 2 = top-right, 3 = bottom-right

        Vector3 fixedPoint;
        if (shrinkHeight)
        {
            healthBarFill.pivot = new Vector2(0.5f, 0f);
            fixedPoint = (corners[0] + corners[3]) / 2f; // Middle of the bottom edge
        }
        else
        {
            healthBarFill.pivot = new Vector2(0f, 0.5f);
            fixedPoint = (corners[0] + corners[1]) / 2f; // Middle of the left edge
        }

        healthBarFill.position = fixedPoint;
        barBaseScale = healthBarFill.localScale;
    }

    private void ApplyBar(float fraction)
    {
        Vector3 scale = barBaseScale;

        if (shrinkHeight)
        {
            scale.y = barBaseScale.y * fraction;
        }
        else
        {
            scale.x = barBaseScale.x * fraction;
        }

        healthBarFill.localScale = scale;
    }
}