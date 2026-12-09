
using System.Collections;
using TMPro;
using UnityEngine;

[System.Serializable]
public class EchoDialogueLine
{
    public string speaker;

    [TextArea(2, 4)]
    public string dialogue;

    [Min(0.5f)]
    public float displayDuration = 4f;

    public AudioClip voiceClip;
}

public class EchoPlaybackController : MonoBehaviour
{
    [Header("Echo Character")]
    [SerializeField] private GameObject echoActor;

    [Header("Dialogue UI")]
    [SerializeField] private CanvasGroup subtitlePanel;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Audio")]
    [SerializeField] private AudioSource voiceSource;

    [Header("Playback Settings")]
    [SerializeField] private float playbackDelay = 4.2f;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Birthday Memory Dialogue")]
    [SerializeField] private EchoDialogueLine[] dialogueLines =
    {
        new EchoDialogueLine
        {
            speaker = "Elias",
            dialogue = "You promised you wouldn't miss it this time.",
            displayDuration = 4f
        },
        new EchoDialogueLine
        {
            speaker = "Archivist",
            dialogue = "I know. I won't forget again.",
            displayDuration = 3.5f
        }
    };

    private bool hasPlayed;
    private Coroutine playbackRoutine;

    private void Awake()
    {
        if (echoActor != null)
            echoActor.SetActive(false);

        SetSubtitleVisibility(false);
    }

    public void PlayEcho()
    {
        if (hasPlayed || playbackRoutine != null)
            return;

        if (echoActor == null)
        {
            Debug.LogError("EchoPlaybackController: Echo Actor is missing.");
            return;
        }

        if (subtitlePanel == null ||
            speakerText == null ||
            dialogueText == null)
        {
            Debug.LogError("EchoPlaybackController: Subtitle references are missing.");
            return;
        }

        hasPlayed = true;
        playbackRoutine = StartCoroutine(PlayBirthdayEcho());
    }

    private IEnumerator PlayBirthdayEcho()
    {
        Debug.Log("BIRTHDAY ECHO PLAYBACK STARTED!");

        if (GameManager.Instance != null)
            GameManager.Instance.StartCutscene();

        // Give the memory reconstruction lights time to fade in.
        yield return new WaitForSeconds(playbackDelay);

        echoActor.SetActive(true);

        yield return FadeSubtitles(1f);

        foreach (EchoDialogueLine line in dialogueLines)
        {
            if (line == null)
                continue;

            speakerText.text = line.speaker;
            dialogueText.text = line.dialogue;

            if (voiceSource != null && line.voiceClip != null)
            {
                voiceSource.Stop();
                voiceSource.PlayOneShot(line.voiceClip);
            }

            Debug.Log(line.speaker + ": " + line.dialogue);

            float voiceDuration =
                line.voiceClip != null ? line.voiceClip.length : 0f;

            float waitDuration =
                Mathf.Max(line.displayDuration, voiceDuration);

            yield return new WaitForSeconds(waitDuration);
        }

        yield return FadeSubtitles(0f);

        if (voiceSource != null)
            voiceSource.Stop();

        echoActor.SetActive(false);

        Debug.Log("BIRTHDAY ECHO PLAYBACK COMPLETED!");

        if (GameManager.Instance != null)
            GameManager.Instance.EndCutscene();

        playbackRoutine = null;
    }

    private IEnumerator FadeSubtitles(float targetAlpha)
    {
        subtitlePanel.gameObject.SetActive(true);

        float startingAlpha = subtitlePanel.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float progress = fadeDuration > 0f
                ? Mathf.Clamp01(elapsed / fadeDuration)
                : 1f;

            subtitlePanel.alpha = Mathf.Lerp(
                startingAlpha,
                targetAlpha,
                progress
            );

            yield return null;
        }

        subtitlePanel.alpha = targetAlpha;

        if (targetAlpha <= 0f)
            subtitlePanel.gameObject.SetActive(false);
    }

    private void SetSubtitleVisibility(bool visible)
    {
        if (subtitlePanel == null)
            return;

        subtitlePanel.alpha = visible ? 1f : 0f;
        subtitlePanel.gameObject.SetActive(visible);
    }
}
