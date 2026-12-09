
using System.Collections;
using UnityEngine;

public class MemoryReconstructionSequence : MonoBehaviour
{
    [Header("Visual Effects")]
    [SerializeField] private Light[] memoryLights;
    [SerializeField] private float targetLightIntensity = 3f;
    [SerializeField] private float transitionDuration = 4f;

    [Header("Particles")]
    [SerializeField] private ParticleSystem memoryParticles;

    [Header("Audio")]
    [SerializeField] private AudioSource memoryAudio;

    private float[] originalIntensities;
    private bool hasPlayed;

    private void Awake()
    {
        originalIntensities = new float[memoryLights.Length];

        for (int i = 0; i < memoryLights.Length; i++)
        {
            if (memoryLights[i] != null)
            {
                originalIntensities[i] =
                    memoryLights[i].intensity;

                memoryLights[i].intensity = 0f;
                memoryLights[i].enabled = true;
            }
        }
    }

    public void PlaySequence()
    {
        if (hasPlayed)
            return;

        hasPlayed = true;

        Debug.Log("MEMORY RECONSTRUCTION SEQUENCE STARTED!");

        if (memoryParticles != null)
            memoryParticles.Play();

        if (memoryAudio != null)
            memoryAudio.Play();

        StartCoroutine(FadeMemoryLights());
    }

    private IEnumerator FadeMemoryLights()
    {
        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / transitionDuration
            );

            // Smooth transition instead of a sudden light change.
            float smoothProgress =
                progress * progress * (3f - 2f * progress);

            for (int i = 0; i < memoryLights.Length; i++)
            {
                if (memoryLights[i] != null)
                {
                    memoryLights[i].intensity = Mathf.Lerp(
                        0f,
                        targetLightIntensity,
                        smoothProgress
                    );
                }
            }

            yield return null;
        }

        Debug.Log("MEMORY ENVIRONMENT RESTORED!");
    }
}
