using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Three enemy groups spawn from their pools once the ship passes their start position.
// The area is an ellipse around spawnCenter, at the same Z as the player.
// Supports horizontal levels (advance along +X) and vertical levels (advance along +Y).
// Enemies never spawn under the ground (horizontal levels), behind the player, too close
// to the player or on top of another enemy, and they grow in instead of popping in.
public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnGroup
    {
        public ObjectPool enemyPool;
        public Transform spawnCenter;
        public Color tint = Color.white;
        public float startX;
        [Tooltip("If enabled, the group starts when the player passes startY instead of startX (vertical levels)")]
        public bool useStartY;
        public float startY;
        public int enemyCount;
        public float spawnInterval = 3f;
        [Tooltip("If enabled, enemies of this group spawn with spawnRotation instead of the prefab's rotation")]
        public bool overrideRotation;
        [Tooltip("Euler angles applied to the enemy when it spawns (only used if overrideRotation is enabled)")]
        public Vector3 spawnRotation;

        [HideInInspector] public bool hasStarted;
    }

    [Header("Spawn Area")]
    [SerializeField] private float radius = 9f;
    [SerializeField] private float verticalRadius = 3.5f;
    [Tooltip("Enemies never spawn below this Y. Ignored in vertical levels")]
    [SerializeField] private float minSpawnHeight = 2f;
    [Tooltip("Minimum distance between a new enemy and any enemy that is already alive")]
    [SerializeField] private float minSeparation = 3.5f;

    [Header("Level Direction")]
    [Tooltip("Enable if the level advances upwards (+Y). Disabled = horizontal level (+X)")]
    [SerializeField] private bool verticalLevel = false;

    [Header("Player Safety")]
    [Tooltip("Keep this above the enemies' detection range so they don't spawn already chasing")]
    [SerializeField] private float minDistanceFromPlayer = 8f;
    [Tooltip("Enemies only spawn at least this far IN FRONT of the player (to the right, or above if Vertical Level is enabled). Set it a bit beyond the screen edge")]
    [SerializeField] private float minAheadOfPlayer = 10f;
    [SerializeField] private int maxAttempts = 40;
    [SerializeField] private float retryDelay = 0.25f;

    [SerializeField] private List<SpawnGroup> spawnGroups;

    private Transform playerTransform;
    private readonly List<Vector3> activeEnemyPositions = new List<Vector3>();
    private readonly WaitUntil waitForTimeToRun = new WaitUntil(() => !TimeStopManager.IsStopped);

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (playerTransform == null)
        {
            return;
        }

        foreach (var group in spawnGroups)
        {
            if (group.spawnCenter == null || group.hasStarted)
            {
                continue;
            }

            // Each group picks its own axis, so old horizontal groups keep working unchanged
            float progress = group.useStartY ? playerTransform.position.y : playerTransform.position.x;
            float start = group.useStartY ? group.startY : group.startX;

            if (progress >= start)
            {
                group.hasStarted = true;
                StartCoroutine(SpawnEnemies(group));
            }
        }
    }

    private IEnumerator SpawnEnemies(SpawnGroup group)
    {
        for (int i = 0; i < group.enemyCount; i++)
        {
            // Wait for a valid spot: not while time is stopped, and not near the player
            Vector3 spawnPosition;
            while (true)
            {
                yield return waitForTimeToRun;

                if (TryPickSpawnPosition(group, out spawnPosition)) break;

                yield return new WaitForSeconds(retryDelay);
            }

            GameObject enemy = group.enemyPool.GetObjectFromPool(spawnPosition);
            ApplyTint(enemy, group.tint);

            // Resets the pooled enemy and plays its grow-in animation
            if (enemy.TryGetComponent(out FlyingEnemy flyingEnemy))
            {
                flyingEnemy.Spawn(spawnPosition);
            }
            if (group.overrideRotation)
            {
                enemy.transform.rotation = Quaternion.Euler(group.spawnRotation);
            }

            yield return new WaitForSeconds(group.spawnInterval);
        }
    }

            // Used by the boss: spawns a group's enemies on demand, ignoring its startX
        public void SpawnGroupNow(int groupIndex)
        {
            if (groupIndex < 0 || groupIndex >= spawnGroups.Count) return;
            if (spawnGroups[groupIndex].spawnCenter == null) return;

            StartCoroutine(SpawnEnemies(spawnGroups[groupIndex]));
        }

        // Used when the boss dies (the boss is the last fight, so cancelling everything is fine)
        public void StopAllSpawning()
        {
            StopAllCoroutines();
        }

    // Returns false when no valid position was found (the caller tries again shortly)
    private bool TryPickSpawnPosition(SpawnGroup group, out Vector3 position)
    {
        Vector3 center = group.spawnCenter.position;
        // 2.5D game: the ellipse is on the XY plane and the depth matches the ship.
        center.z = playerTransform.position.z;

        // Positions of the enemies alive right now (collected once, not per attempt)
        activeEnemyPositions.Clear();
        FlyingEnemy[] enemies = FindObjectsByType<FlyingEnemy>(FindObjectsSortMode.None);
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i].gameObject.activeInHierarchy)
            {
                activeEnemyPositions.Add(enemies[i].transform.position);
            }
        }

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector2 offset = Random.insideUnitCircle;
            Vector3 candidate = center + new Vector3(offset.x * radius, offset.y * verticalRadius, 0f);

            // Never under the ground (discard instead of clamping, so they don't line up).
            // Only makes sense in horizontal levels.
            if (!verticalLevel && candidate.y < minSpawnHeight)
            {
                continue;
            }

            // Never behind the player: only spawn ahead of the ship
            // (to the right in horizontal levels, above in vertical levels)
            float candidateAxis = verticalLevel ? candidate.y : candidate.x;
            float playerAxis = verticalLevel ? playerTransform.position.y : playerTransform.position.x;
            if (candidateAxis < playerAxis + minAheadOfPlayer)
            {
                continue;
            }

            // Never close to the player
            if (Vector2.Distance(candidate, playerTransform.position) < minDistanceFromPlayer)
            {
                continue;
            }

            // Never on top of another enemy: skip spots that are too close to one
            if (DistanceToNearestEnemy(candidate) < minSeparation)
            {
                continue;
            }

            position = candidate;
            return true;
        }

        // No valid spot this time
        position = center;
        return false;
    }

    private float DistanceToNearestEnemy(Vector3 candidate)
    {
        float nearest = float.MaxValue;

        for (int i = 0; i < activeEnemyPositions.Count; i++)
        {
            nearest = Mathf.Min(nearest, Vector3.Distance(candidate, activeEnemyPositions[i]));
        }

        return nearest;
    }

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId = Shader.PropertyToID("_Color");

    // One tint per group, without duplicating the model's shared material.
    private static void ApplyTint(GameObject enemy, Color tint)
    {
        Renderer[] renderers = enemy.GetComponentsInChildren<Renderer>(true);
        MaterialPropertyBlock block = new MaterialPropertyBlock();

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].GetPropertyBlock(block);
            block.SetColor(BaseColorId, tint);
            block.SetColor(ColorId, tint);
            renderers[i].SetPropertyBlock(block);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (spawnGroups == null)
        {
            return;
        }

        // Spawn ellipses
        Gizmos.color = Color.cyan;
        for (int groupIndex = 0; groupIndex < spawnGroups.Count; groupIndex++)
        {
            Transform center = spawnGroups[groupIndex].spawnCenter;
            if (center != null)
            {
                DrawEllipse(center.position, radius, verticalRadius);
            }
        }

        if (playerTransform != null)
        {
            // Safe zone around the player (visible in Play mode)
            Gizmos.color = Color.red;
            DrawEllipse(playerTransform.position, minDistanceFromPlayer, minDistanceFromPlayer);

            // Enemies only spawn beyond this yellow line
            // (to the right in horizontal levels, above in vertical levels)
            Gizmos.color = Color.yellow;
            Vector3 p = playerTransform.position;
            if (verticalLevel)
            {
                float limitY = p.y + minAheadOfPlayer;
                Gizmos.DrawLine(new Vector3(p.x - 10f, limitY, p.z), new Vector3(p.x + 10f, limitY, p.z));
            }
            else
            {
                float limitX = p.x + minAheadOfPlayer;
                Gizmos.DrawLine(new Vector3(limitX, p.y - 10f, p.z), new Vector3(limitX, p.y + 10f, p.z));
            }
        }
    }

    private static void DrawEllipse(Vector3 center, float horizontal, float vertical)
    {
        const int segments = 40;
        Vector3 previous = center + new Vector3(horizontal, 0f, 0f);

        for (int i = 1; i <= segments; i++)
        {
            float angle = i / (float)segments * Mathf.PI * 2f;
            Vector3 next = center + new Vector3(Mathf.Cos(angle) * horizontal, Mathf.Sin(angle) * vertical, 0f);
            Gizmos.DrawLine(previous, next);
            previous = next;
        }
    }
}