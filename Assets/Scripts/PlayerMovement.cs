using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.Audio;

public class PlayerMovement : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputAction thrust;
    [SerializeField] private InputAction rotation;
    [SerializeField] private InputAction shoot;

    [Header("Movement")]
    [SerializeField] private float moveForce = 10f;
    [SerializeField] private float rotationForce = 2.5f;

    [Header("Fuel")]
    [SerializeField] private float fuel = 100f;
    [SerializeField] private float maxFuel = 100f;
    [SerializeField] private float fuelConsumptionPerSecond = 5f; // Fuel spent per second of thrust
    [SerializeField] private TextMeshProUGUI fuelText;
    public bool IsOutOfFuel => fuel <= 0f;

    [Header("Fuel HUD")]
    [SerializeField] private RectTransform fuelBar;
    private float fuelBarFullHeight;
    private float fuelBarBottomY;

    [Header("Particles")]
    [SerializeField] private ParticleSystem thrustParticles;
    [SerializeField] private ParticleSystem leftthrustParticles;
    [SerializeField] private ParticleSystem rightthrustParticles;

    [Header("Audio")]
    [SerializeField] private AudioClip thrustAudio;
    [Tooltip("Optional: dedicated AudioSource for the thruster loop. If empty, one is created automatically as a child object")]
    [SerializeField] private AudioSource thrustSource;
    [Tooltip("Optional: mixer group for the thruster sound. If empty, the group of the player's own AudioSource is used")]
    [SerializeField] private AudioMixerGroup thrustMixerGroup;

    // The thruster has its own AudioSource so that Stop() never cuts the shot sounds
    // (shots use PlayOneShot on the player's AudioSource, which is shared with PlayerShooting)
    public AudioSource ThrustSource => thrustSource;
    private bool thrustMixerSynced;
    Rigidbody rb;
    PlayerShooting playerShooting;

    void Awake()
    {
        // Created in Awake so other scripts (CollisionManager) can safely read ThrustSource in Start
        if (thrustSource == null)
        {
            GameObject child = new GameObject("ThrustAudio");
            child.transform.SetParent(transform, false);
            thrustSource = child.AddComponent<AudioSource>();
        }

        thrustSource.clip = thrustAudio;
        thrustSource.loop = true;
        thrustSource.playOnAwake = false;
        thrustSource.spatialBlend = 0f; // 2D sound
        if (thrustMixerGroup != null)
        {
            thrustSource.outputAudioMixerGroup = thrustMixerGroup;
            thrustMixerSynced = true;
        }
    }

    void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
        shoot.Enable();
    }

    void OnDisable()
    {
        // Movement is disabled on death / landing: make sure the thruster loop does not keep playing
        if (thrustSource != null) thrustSource.Stop();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerShooting = GetComponent<PlayerShooting>();
        // Remember the bar's full size and where its bottom edge is
        if (fuelBar != null)
        {
            fuelBarFullHeight = fuelBar.rect.height;
            fuelBarBottomY = fuelBar.anchoredPosition.y - fuelBar.pivot.y * fuelBarFullHeight;
        }
        // Never start with more fuel than the maximum
        fuel = Mathf.Min(fuel, maxFuel);
        UpdateFuelUI();
    }

    void FixedUpdate()
    {
        ProcessThurst();
        ProcessRotation();
        ProcessShooting();
    }

    private void ProcessRotation()
    {
        rb.freezeRotation = true; // Take manual control of rotation

        float rotationValue = rotation.ReadValue<float>();
        if (rotationValue < 0)
        {
            RotateRight();
        }
        else if (rotationValue > 0)
        {
            RotateLeft();
        }
        else
        {
            StopRotating();
        }
    }

    private void StopRotating()
    {
        leftthrustParticles.Stop();
        rightthrustParticles.Stop();
    }

    private void RotateLeft()
    {
        transform.Rotate(Vector3.back * rotationForce);
        if (!leftthrustParticles.isPlaying)
        {
            leftthrustParticles.Play();
            rightthrustParticles.Stop();
        }
    }

    private void RotateRight()
    {
        transform.Rotate(Vector3.forward * rotationForce);
        if (!rightthrustParticles.isPlaying)
        {
            rightthrustParticles.Play();
            leftthrustParticles.Stop();
        }
    }

    void ProcessThurst()
    {
        if (thrust.IsPressed())
        {
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }
    }

    /// <summary>
    /// Applies thrust force, plays particles and audio, and consumes fuel over time.
    /// </summary>
    private void StartThrusting()
    {
        // No fuel left: behave as if the thrust key was released
        if (fuel <= 0)
        {
            StopThrusting();
            return;
        }

        rb.AddRelativeForce(Vector3.up * moveForce);

        if (!thrustParticles.isPlaying)
        {
            thrustParticles.Play();
        }
        if (!thrustMixerSynced)
        {
            // No group assigned: copy the one from the player's own AudioSource (set by PlayerShooting)
            AudioSource playerSource = GetComponent<AudioSource>();
            if (playerSource != null) thrustSource.outputAudioMixerGroup = playerSource.outputAudioMixerGroup;
            thrustMixerSynced = true;
        }
        if (thrustAudio != null && !thrustSource.isPlaying)
        {
            thrustSource.Play(); // looped clip, only this source is ever stopped
        }

        // Spend fuel per second, not per frame
        fuel -= fuelConsumptionPerSecond * Time.fixedDeltaTime;
        fuel = Mathf.Max(fuel, 0f);
        UpdateFuelUI();
    }

    /// <summary>
    /// Stops the thrusting action, including stopping the particle effects and audio.
    /// </summary>
    private void StopThrusting()
    {
        thrustParticles.Stop();
        if (thrustSource.isPlaying)
        {
            thrustSource.Stop(); // only the thruster source: shots are never cut
        }
    }

    /// <summary>
    /// Adds fuel without exceeding maxFuel. Returns true if any fuel was actually added.
    /// </summary>
    public bool AddFuel(float amount)
    {
        // Already full: nothing to add
        if (fuel >= maxFuel) return false;

        fuel = Mathf.Min(fuel + amount, maxFuel);
        UpdateFuelUI();
        return true;
    }
    private void UpdateFuelUI()
    {
        UpdateFuelBar();

        if (fuelText == null) return;

        // CeilToInt avoids showing decimals (and shows 1 until it is really 0)
        fuelText.text = "" + Mathf.CeilToInt(fuel) + " / " + Mathf.CeilToInt(maxFuel);
    }

    private void UpdateFuelBar()
    {
        if (fuelBar == null) return;

        float fraction = maxFuel > 0f ? fuel / maxFuel : 0f;
        float newHeight = fuelBarFullHeight * fraction;

        fuelBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, newHeight);

        // Keep the bottom edge fixed so the bar shrinks from the top down
        Vector2 position = fuelBar.anchoredPosition;
        position.y = fuelBarBottomY + fuelBar.pivot.y * newHeight;
        fuelBar.anchoredPosition = position;
    }

    private void ProcessShooting()
    {
        if (shoot.IsPressed())
        {
            playerShooting.Shoot();
        }
    }
}