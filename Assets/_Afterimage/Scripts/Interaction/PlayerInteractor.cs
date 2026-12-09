
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactionRadius = 6.86f;
    [SerializeField] private float interactionHeight = 1f;
    [SerializeField] private LayerMask interactionLayers = ~0;

    [Header("UI")]
    [SerializeField] private GameObject interactionPrompt;

    private IInteractable currentInteractable;
    private MonoBehaviour currentInteractableBehaviour;

    private void Awake()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }
    }

    private void Update()
    {
        UpdateNearbyInteractable();

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    private void UpdateNearbyInteractable()
    {
        currentInteractable = null;
        currentInteractableBehaviour = null;

        Vector3 detectionCenter =
            transform.position + Vector3.up * interactionHeight;

        Collider[] nearbyObjects = Physics.OverlapSphere(
            detectionCenter,
            interactionRadius,
            interactionLayers,
            QueryTriggerInteraction.Collide
        );

        float closestDistance = float.MaxValue;

        foreach (Collider nearbyCollider in nearbyObjects)
        {
            MonoBehaviour[] components =
                nearbyCollider.GetComponentsInParent<MonoBehaviour>();

            foreach (MonoBehaviour component in components)
            {
                if (component is not IInteractable interactable)
                    continue;

                if (!interactable.CanInteract)
                    continue;

                Vector3 closestPoint =
                    nearbyCollider.ClosestPoint(detectionCenter);

                float distance =
                    Vector3.Distance(detectionCenter, closestPoint);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    currentInteractable = interactable;
                    currentInteractableBehaviour = component;
                }
            }
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(
                currentInteractable != null
            );
        }
    }

    public void TryInteract()
    {
        if (currentInteractable == null ||
    currentInteractableBehaviour == null)
{
    Debug.LogWarning("No interactable object found.");

    Vector3 center =
        transform.position + Vector3.up * interactionHeight;

    Collider[] nearby = Physics.OverlapSphere(
        center,
        interactionRadius,
        interactionLayers,
        QueryTriggerInteraction.Collide
    );

    Debug.Log("Nearby colliders found: " + nearby.Length);

    foreach (Collider col in nearby)
    {
        Debug.Log("Nearby object: " + col.name);

        MonoBehaviour[] components =
            col.GetComponentsInParent<MonoBehaviour>();

        foreach (MonoBehaviour component in components)
        {
            Debug.Log("Component found: " + component.GetType().Name);

            if (component is IInteractable interactable)
            {
                Debug.Log(
                    "Is interactable: " +
                    interactable.CanInteract
                );
            }
        }
    }

    Debug.Log(
        "Objective complete: " +
        (ObjectiveManager.Instance != null &&
         ObjectiveManager.Instance.IsObjectiveComplete)
    );

    return;
}

        if (!currentInteractable.CanInteract)
            return;

        Debug.Log(
            "Interacting with: " +
            currentInteractableBehaviour.gameObject.name
        );

        currentInteractable.Interact();

        UpdateNearbyInteractable();
    }

    public string GetCurrentInteractionPrompt()
    {
        return currentInteractable != null
            ? currentInteractable.InteractionPrompt
            : string.Empty;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector3 center =
            transform.position + Vector3.up * interactionHeight;

        Gizmos.DrawWireSphere(center, interactionRadius);
    }
}
