using Unity.Cinemachine;
using UnityEngine;

// shakes the cinemachine camera using the perlin noise component
// noise is 0 normally, when the player gets hit it goes up for a short time
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [SerializeField] private float shakeAmplitude = 2f;
    [SerializeField] private float shakeFrequency = 2f;
    [SerializeField] private float shakeTime = 0.3f;

    private CinemachineBasicMultiChannelPerlin noise;
    private float timer;

    void Awake()
    {
        Instance = this;
        noise = GetComponent<CinemachineBasicMultiChannelPerlin>();
        noise.AmplitudeGain = 0f;
    }

    public void Shake()
    {
        noise.AmplitudeGain = shakeAmplitude;
        noise.FrequencyGain = shakeFrequency;
        timer = shakeTime;
    }

    void Update()
    {
        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f) noise.AmplitudeGain = 0f; // stop shaking
        }
    }
}
