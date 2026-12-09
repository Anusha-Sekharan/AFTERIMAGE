
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class MemoryReconstructionPoint : MonoBehaviour, IInteractable
{
    [Header("Reconstruction Settings")]
    [SerializeField] private int requiredFragments = 3;

    [Header("Events")]
    public UnityEvent OnReconstructionCompleted =
        new UnityEvent();

    private bool isReconstructed;

    public string InteractionPrompt =>
        "Reconstruct Birthday Memory";

    public bool CanInteract =>
        !isReconstructed &&
        ObjectiveManager.Instance != null &&
        ObjectiveManager.Instance.IsObjectiveComplete;

    public void Interact()
    {
        if (!CanInteract)
        {
            Debug.Log("Memory reconstruction is still locked.");
            return;
        }

        if (MemoryManager.Instance == null)
        {
            Debug.LogError("MemoryManager not found!");
            return;
        }

        bool success =
            MemoryManager.Instance.TryReconstructMemory(
                requiredFragments
            );

        if (!success)
        {
            Debug.LogWarning("Memory reconstruction failed.");
            return;
        }

        isReconstructed = true;

        Debug.Log("BIRTHDAY MEMORY RECONSTRUCTED!");

        OnReconstructionCompleted.Invoke();
    }
}
