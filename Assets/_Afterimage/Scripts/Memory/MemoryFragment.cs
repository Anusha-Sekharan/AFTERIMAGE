
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MemoryFragment : MonoBehaviour, IInteractable
{
    [Header("Fragment Information")]
    [SerializeField] private string fragmentID;
    [SerializeField] private string fragmentName;

    private bool isCollected;

    public string InteractionPrompt =>
        "Collect " + fragmentName;

    public bool CanInteract =>
        !isCollected && isActiveAndEnabled;

    public void Interact()
    {
        if (!CanInteract)
            return;

        if (MemoryManager.Instance == null)
        {
            Debug.LogError(
                "MemoryManager not found! Make sure CoreSystems exists in SC_ArchiveIntro."
            );

            return;
        }

        bool collected =
            MemoryManager.Instance.CollectFragment(fragmentID);

        if (!collected)
            return;

        isCollected = true;

        Debug.Log("Collected memory: " + fragmentName);

        gameObject.SetActive(false);
    }
}
