using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RaceCountdownVoiceController : MonoBehaviour
{
    [Header("References")]
    public RealisticRaceController raceController;
    public GameModeManager gameModeManager;

    [Header("UI Display (Legacy Text or TMP-free hook)")]
    public Text countdownText;
    public GameObject countdownPanel;

    [Header("Voice / Sound")]
    public AudioSource voiceSource;
    public AudioClip beep3Clip;
    public AudioClip beep2Clip;
    public AudioClip beep1Clip;
    public AudioClip goClip;
    public bool useDeviceSpeechSynthesis = true;

    [Header("Timing")]
    public float stepDelay = 1.0f;
    public bool autoStartOnEnable = true;

    public bool IsRaceStarted { get; private set; }
    public event Action OnCountdownFinished;

    private Coroutine activeRoutine;

    void OnEnable()
    {
        if (autoStartOnEnable)
        {
            StartCountdown();
        }
    }

    public void StartCountdown()
    {
        if (activeRoutine != null)
        {
            StopCoroutine(activeRoutine);
        }
        activeRoutine = StartCoroutine(CountdownRoutine());
    }

    private IEnumerator CountdownRoutine()
    {
        IsRaceStarted = false;
        SetCarInputLocked(true);

        if (countdownPanel != null) countdownPanel.SetActive(true);

        yield return ShowAndSpeakStep("3", "Three", beep3Clip);
        yield return ShowAndSpeakStep("2", "Two", beep2Clip);
        yield return ShowAndSpeakStep("1", "One", beep1Clip);
        yield return ShowAndSpeakStep("GO!", "Go!", goClip);

        IsRaceStarted = true;
        SetCarInputLocked(false);

        yield return new WaitForSeconds(0.6f);
        if (countdownPanel != null) countdownPanel.SetActive(false);

        OnCountdownFinished?.Invoke();
    }

    private IEnumerator ShowAndSpeakStep(string displayLabel, string spokenPhrase, AudioClip clip)
    {
        if (countdownText != null)
        {
            countdownText.text = displayLabel;
        }

        if (voiceSource != null && clip != null)
        {
            voiceSource.PlayOneShot(clip);
        }

        SpeakPhrase(spokenPhrase);

        yield return new WaitForSeconds(stepDelay);
    }

    private void SpeakPhrase(string phrase)
    {
        if (!useDeviceSpeechSynthesis) return;

#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (AndroidJavaObject ttsClass = new AndroidJavaObject("android.speech.tts.TextToSpeech", activity, null))
            {
                ttsClass.Call<int>("speak", phrase, 0, null, "apex_countdown");
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[CountdownTTS] Android TTS fallback warning: " + e.Message);
        }
#else
        Debug.Log("[Countdown Voice]: " + phrase);
#endif
    }

    private void SetCarInputLocked(bool locked)
    {
        if (raceController == null) return;
        raceController.enabled = !locked;
        if (locked)
        {
            raceController.SetGas(false);
            raceController.SetBrake(false);
            raceController.SetBoost(false);
            raceController.SetSteer(0f);
        }
    }
}
