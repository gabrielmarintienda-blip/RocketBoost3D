using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "New Enemy", menuName = "Enemy/EnemyData")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public GameObject enemyPrefab;

    [Header("Stats")]
    public float health;
    public int damage;

    [Header("Death Feedback")]
    [Tooltip("Explosion prefab spawned where the enemy dies. Leave empty for no effect")]
    public GameObject deathEffectPrefab;
    [Tooltip("Sound played when the enemy dies. Leave empty for no sound")]
    public AudioClip deathSound;
    [Range(0f, 1f)] public float deathSoundVolume = 1f;
    [Tooltip("Mixer group the death sound is sent to SFX, so the SFX slider controls its volume")]
    public AudioMixerGroup sfxMixerGroup;

}