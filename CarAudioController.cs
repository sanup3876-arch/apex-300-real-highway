using UnityEngine;

public class CarAudioController : MonoBehaviour
{
    public RealisticRaceController raceController;
    public Rigidbody rb;

    [Header("Audio Sources")]
    public AudioSource engineSource;
    public AudioSource boostSource;
    public AudioSource skidSource;
    public AudioSource sfxSource;

    [Header("Clips")]
    public AudioClip coinPickupClip;
    public AudioClip crashClip;

    [Header("Pitch Tuning")]
    public float minEnginePitch = 0.75f;
    public float maxEnginePitch = 2.4f;
    public float speedForMaxPitch = 75f;

    void Update()
    {
        if (raceController == null || rb == null) return;

        float speed = rb.linearVelocity.magnitude;
        float speedRatio = Mathf.Clamp01(speed / speedForMaxPitch);

        if (engineSource != null)
        {
            float boostBonus = raceController.boostPressed ? 0.35f : 0f;
            float targetPitch = Mathf.Lerp(minEnginePitch, maxEnginePitch, speedRatio) + boostBonus;
            engineSource.pitch = Mathf.Lerp(engineSource.pitch, targetPitch, Time.deltaTime * 10f);
        }

        if (boostSource != null)
        {
            bool boosting = raceController.boostPressed && raceController.boostMeter > 1f && raceController.gasPressed;
            if (boosting && !boostSource.isPlaying) boostSource.Play();
            else if (!boosting && boostSource.isPlaying) boostSource.Stop();
        }

        if (skidSource != null)
        {
            bool skidding = speed > 10f && (raceController.brakePressed || Mathf.Abs(raceController.steerInput) > 0.75f);
            skidSource.volume = Mathf.Lerp(skidSource.volume, skidding ? 0.55f : 0f, Time.deltaTime * 12f);
            if (skidding && !skidSource.isPlaying) skidSource.Play();
        }
    }

    public void PlayCoinSound()
    {
        if (sfxSource != null && coinPickupClip != null)
            sfxSource.PlayOneShot(coinPickupClip);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude > 6f && sfxSource != null && crashClip != null)
            sfxSource.PlayOneShot(crashClip);
    }
}
