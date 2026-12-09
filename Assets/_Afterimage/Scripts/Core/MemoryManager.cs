
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum MemoryMode
{
    Normal,
    Corrupted
}

public class MemoryManager : MonoBehaviour
{
    public static MemoryManager Instance { get; private set; }

    [Header("Memory State")]
    public MemoryMode CurrentMode { get; private set; }
        = MemoryMode.Normal;

    private HashSet<string> collectedFragments =
        new HashSet<string>();

    public int CollectedFragmentCount =>
        collectedFragments.Count;

    [Header("Memory Events")]
    public UnityEvent<string> OnFragmentCollected =
        new UnityEvent<string>();

    public UnityEvent OnMemoryReconstructed =
        new UnityEvent();

    public UnityEvent<MemoryMode> OnMemoryModeChanged =
        new UnityEvent<MemoryMode>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool CollectFragment(string fragmentID)
    {
        if (string.IsNullOrWhiteSpace(fragmentID))
        {
            Debug.LogError("Invalid memory fragment ID.");
            return false;
        }

        if (!collectedFragments.Add(fragmentID))
        {
            Debug.LogWarning(
                "Memory fragment already collected: " + fragmentID
            );

            return false;
        }

        OnFragmentCollected.Invoke(fragmentID);

        Debug.Log("Memory Fragment Collected: " + fragmentID);

        return true;
    }

    public bool HasFragment(string fragmentID)
    {
        return collectedFragments.Contains(fragmentID);
    }

    public bool CanReconstruct(int requiredFragments)
    {
        return requiredFragments > 0 &&
               CollectedFragmentCount >= requiredFragments;
    }

    public bool TryReconstructMemory(int requiredFragments)
    {
        if (!CanReconstruct(requiredFragments))
        {
            Debug.LogWarning("Not enough memory fragments.");
            return false;
        }

        OnMemoryReconstructed.Invoke();

        Debug.Log("Memory Reconstruction Successful!");

        return true;
    }

    public void ToggleReality()
    {
        MemoryMode newMode =
            CurrentMode == MemoryMode.Normal
            ? MemoryMode.Corrupted
            : MemoryMode.Normal;

        SetMemoryMode(newMode);
    }

    public void SetMemoryMode(MemoryMode newMode)
    {
        if (CurrentMode == newMode)
            return;

        CurrentMode = newMode;

        OnMemoryModeChanged.Invoke(CurrentMode);

        Debug.Log("Reality Shift: " + CurrentMode);
    }

    public void ResetMemoryProgress()
    {
        collectedFragments.Clear();

        SetMemoryMode(MemoryMode.Normal);

        Debug.Log("Memory Progress Reset.");
    }
}
