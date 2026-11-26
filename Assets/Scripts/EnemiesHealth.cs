using DG.Tweening;
using UnityEngine;

public class EnemiesHealth : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private EnemyData enemyData;
    private float currentHealth;

    [Header("Hit Feedback")]
    [SerializeField] private ParticleSystem hitParticlesPrefab;

    private void OnEnable()
    {
        currentHealth = enemyData.health;
    }

    // Called by the bullet when it hits the enemy
    public void TakeDamage(float damage, Vector3 hitPoint)
    {
        // Ignore hits on an enemy that is already dead (avoids counting a kill twice,
        // which matters now that the charged bullet can pass through several colliders)
        if (currentHealth <= 0) return;

        currentHealth -= damage;

        // Spawn hit particles at the impact point
        SpawnParticles(hitPoint);

        // Destroy the enemy when its health reaches zero
        if (currentHealth <= 0)
        {
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.RegisterKill();

            PlayDeathFeedback();

            gameObject.SetActive(false);
        }
    }

    // Explosion effect + sound, both created outside the enemy so they survive SetActive(false)
    private void PlayDeathFeedback()
    {
        if (enemyData == null) return;

        if (enemyData.deathEffectPrefab != null)
        {
            GameObject effect = Instantiate(enemyData.deathEffectPrefab, transform.position, Quaternion.identity);
            effect.SetActive(true); // in case the prefab root was saved as inactive

            // Play every particle system explicitly, so it works even if "Play On Awake" is off in the prefab
            // Destroy the effect once the longest particle system has finished
            float lifetime = 0f;
            foreach (ParticleSystem ps in effect.GetComponentsInChildren<ParticleSystem>())
            {
                ps.Play();
                lifetime = Mathf.Max(lifetime, ps.main.duration + ps.main.startLifetime.constantMax);
            }
            Destroy(effect, lifetime > 0f ? lifetime : 3f);
        }

        if (enemyData.deathSound != null)
        {
            // Temporary AudioSource routed through the SFX mixer group
            // (AudioSource.PlayClipAtPoint ignores the mixer, so the SFX slider would not affect it)
            GameObject soundObject = new GameObject("EnemyDeathSound");
            soundObject.transform.position = transform.position;

            AudioSource source = soundObject.AddComponent<AudioSource>();
            source.clip = enemyData.deathSound;
            source.volume = enemyData.deathSoundVolume;
            source.spatialBlend = 0f; // 2D sound, same volume across the whole screen
            source.outputAudioMixerGroup = enemyData.sfxMixerGroup;
            source.Play();

            Destroy(soundObject, enemyData.deathSound.length + 0.1f);
        }
    }

    private void SpawnParticles(Vector3 position)
    {
        // Do nothing if no particle prefab has been assigned in the Inspector
        if (hitParticlesPrefab == null) return;

        // Instantiate the particles separately so they don't disappear if the enemy dies
        ParticleSystem ps = Instantiate(hitParticlesPrefab, position, Quaternion.identity);

        // Clean up the particle object once it has finished playing
        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
    }

    void OnDestroy()
    {
        // Kill any DOTween animation on this enemy to avoid "target is missing/null" warnings
        transform.DOKill();
    }
}