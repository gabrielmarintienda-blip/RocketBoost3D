using UnityEngine;

[RequireComponent(typeof(BossHealth))]
public class BossController : MonoBehaviour
{
    [Header("Activation")]
    [SerializeField] private float activationRange = 25f;

    [Header("Hover")]
    [SerializeField] private float hoverAmplitude = 2f;
    [SerializeField] private float sideAmplitude = 3f;
    [SerializeField] private float hoverSpeed = 1f;

    [Header("Shooting")]
    [SerializeField] private BossProjectile projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireInterval = 2f;
    [SerializeField] private float projectileSpeed = 8f;
    [SerializeField] private AudioClip shootSfx;

    [Header("Phase 2")]
    [SerializeField, Range(0f, 1f)] private float phase2HealthPercent = 0.5f;
    [SerializeField] private float phase2FireIntervalMultiplier = 0.6f;
    [SerializeField] private int phase2Shots = 3;
    [SerializeField] private float spreadAngle = 15f;

    [Header("Minions")]
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private int minionGroupIndex = 3;   // Index of the boss group in the spawner's list
    [SerializeField] private float minionWaveInterval = 12f;
    [SerializeField] private bool removeMinionsOnDeath = true;

    private BossHealth health;
    private Transform player;
    private PlayerHealth playerHealth;
    private Vector3 anchorPosition;

    private bool fightStarted;
    private bool inPhase2;
    private float hoverTime;
    private float fireTimer;
    private float waveTimer;

    void Awake()
    {
        health = GetComponent<BossHealth>();
        FlyingEnemy.AlwaysChase = false;
    }

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth = playerObject.GetComponent<PlayerHealth>();
        }

        if (spawner == null) spawner = FindAnyObjectByType<EnemySpawner>();

        anchorPosition = transform.position;
        health.Died += OnBossDied;
    }

    void OnDestroy()
    {
        if (health != null) health.Died -= OnBossDied;
        FlyingEnemy.AlwaysChase = false;
    }

    void Update()
    {
        // Time stop: the boss freezes too (timers only advance here)
        if (TimeStopManager.IsStopped) return;
        if (player == null || health.IsDead) return;
        if (playerHealth != null && playerHealth.IsDead) return;

        if (!fightStarted)
        {
            if (Vector3.Distance(transform.position, player.position) <= activationRange)
                StartFight();
            return;
        }

        Hover();
        CheckPhase();
        HandleShooting();
        HandleMinionWaves();
    }

    private void StartFight()
    {
        fightStarted = true;
        health.Begin();

        // From now on every enemy chases the player from any distance
        FlyingEnemy.AlwaysChase = true;

        fireTimer = 1.5f; // Short pause before the first shot
        waveTimer = 2f;   // First wave of enemies soon
    }

    // Slow figure-eight around the starting position
    private void Hover()
    {
        hoverTime += Time.deltaTime;

        transform.position = anchorPosition + new Vector3(
            Mathf.Sin(hoverTime * hoverSpeed * 0.5f) * sideAmplitude,
            Mathf.Sin(hoverTime * hoverSpeed) * hoverAmplitude,
            0f);
    }

    private void CheckPhase()
    {
        if (!inPhase2 && health.HealthFraction <= phase2HealthPercent)
        {
            inPhase2 = true;
            waveTimer = 0f; // Phase change: new wave right away
        }
    }

    private void HandleShooting()
    {
        fireTimer -= Time.deltaTime;
        if (fireTimer > 0f) return;

        Fire();
        fireTimer = inPhase2 ? fireInterval * phase2FireIntervalMultiplier : fireInterval;
    }

    private void Fire()
    {
        if (projectilePrefab == null) return;

        // Shoot from the fire point, or from the boss itself if none is assigned
        Transform origin;
        if (firePoint != null)
        {
            origin = firePoint;
        }
        else
        {
            origin = transform;
        }

        // 2.5D game: shoot in the player's depth plane, otherwise the shot flies past the ship
        Vector3 spawnPosition = origin.position;
        spawnPosition.z = player.position.z;

        Vector3 toPlayer = player.position - spawnPosition;
        toPlayer.z = 0f;

        // One shot normally, a spread in phase 2
        int shots;
        if (inPhase2)
        {
            shots = phase2Shots;
        }
        else
        {
            shots = 1;
        }

        for (int i = 0; i < shots; i++)
        {
            // Spread the shots symmetrically around the aim direction
            float angle = (i - (shots - 1) / 2f) * spreadAngle;
            Vector3 direction = Quaternion.Euler(0f, 0f, angle) * toPlayer.normalized;

            BossProjectile projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
            projectile.Launch(direction, projectileSpeed);
        }

        if (shootSfx != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(shootSfx, Camera.main.transform.position);
    }

    private void HandleMinionWaves()
    {
        waveTimer -= Time.deltaTime;
        if (waveTimer > 0f) return;

        if (spawner != null)
            spawner.SpawnGroupNow(minionGroupIndex);

        waveTimer = minionWaveInterval;
    }

    private void OnBossDied()
    {
        fightStarted = false;
        FlyingEnemy.AlwaysChase = false;

        if (spawner != null) spawner.StopAllSpawning();

        if (removeMinionsOnDeath)
        {
            foreach (FlyingEnemy enemy in FindObjectsByType<FlyingEnemy>(FindObjectsSortMode.None))
                enemy.gameObject.SetActive(false);
        }
    }
}