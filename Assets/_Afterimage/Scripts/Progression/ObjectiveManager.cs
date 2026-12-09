
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance { get; private set; }

    [Header("Objective Information")]
    [SerializeField] private string objectiveName =
        "Collect the three memory fragments";

    [SerializeField] private string[] requiredFragmentIDs =
    {
        "KITCHEN_BIRTHDAY_PHOTO",
        "KITCHEN_VOICE_RECORDING",
        "KITCHEN_GIFT_BOX"
    };

    private HashSet<string> collectedFragments =
        new HashSet<string>();

    private MemoryManager memoryManager;

    public int CollectedCount => collectedFragments.Count;

    public int RequiredCount => requiredFragmentIDs.Length;

    public bool IsObjectiveComplete =>
        RequiredCount > 0 &&
        CollectedCount >= RequiredCount;

    public string CurrentObjectiveText
    {
        get
        {
            if (IsObjectiveComplete)
                return "All fragments recovered. Reconstruct the memory.";

            return objectiveName + " (" +
                   CollectedCount + "/" + RequiredCount + ")";
        }
    }

    [Header("Objective Events")]
    public UnityEvent<string> OnObjectiveUpdated =
        new UnityEvent<string>();

    public UnityEvent<int, int> OnProgressChanged =
        new UnityEvent<int, int>();

    public UnityEvent OnObjectiveCompleted =
        new UnityEvent();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        ConnectToMemoryManager();
    }

    private void OnDestroy()
    {
        if (memoryManager != null)
        {
            memoryManager.OnFragmentCollected.RemoveListener(
                HandleFragmentCollected
            );
        }

        if (Instance == this)
            Instance = null;
    }

    private void ConnectToMemoryManager()
    {
        memoryManager = MemoryManager.Instance;

        if (memoryManager == null)
        {
            Debug.LogError(
                "ObjectiveManager: MemoryManager was not found!"
            );
            return;
        }

        memoryManager.OnFragmentCollected.AddListener(
            HandleFragmentCollected
        );

        // Support fragments collected before this manager connected.
        foreach (string fragmentID in requiredFragmentIDs)
        {
            if (!string.IsNullOrWhiteSpace(fragmentID) &&
                memoryManager.HasFragment(fragmentID))
            {
                collectedFragments.Add(fragmentID);
            }
        }

        UpdateObjectiveUI();

        if (IsObjectiveComplete)
        {
            Debug.Log("Birthday memory objective already completed.");
        }
    }

    private void HandleFragmentCollected(string fragmentID)
    {
        if (string.IsNullOrWhiteSpace(fragmentID))
            return;

        if (System.Array.IndexOf(
                requiredFragmentIDs, fragmentID) < 0)
        {
            return;
        }

        if (!collectedFragments.Add(fragmentID))
            return;

        Debug.Log(
            "Objective Progress: " +
            CollectedCount + "/" + RequiredCount
        );

        UpdateObjectiveUI();

        if (IsObjectiveComplete)
        {
            CompleteObjective();
        }
    }

    private void UpdateObjectiveUI()
    {
        OnProgressChanged.Invoke(
            CollectedCount,
            RequiredCount
        );

        OnObjectiveUpdated.Invoke(CurrentObjectiveText);

        Debug.Log("OBJECTIVE: " + CurrentObjectiveText);
    }

    private void CompleteObjective()
    {
        Debug.Log(
            "OBJECTIVE COMPLETED: " + objectiveName
        );

        OnObjectiveCompleted.Invoke();
    }

    public bool IsFragmentRequired(string fragmentID)
    {
        return System.Array.IndexOf(
            requiredFragmentIDs,
            fragmentID
        ) >= 0;
    }

    public void ResetObjective()
    {
        collectedFragments.Clear();

        UpdateObjectiveUI();

        Debug.Log("Objective progress reset.");
    }
}
