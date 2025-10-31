// Add "ENABLE_ADDRESSABLES" to your Scripting Define Symbols in Project Settings > Player
// to enable Addressables integration.
#if ENABLE_ADDRESSABLES
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
#endif

using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System;

/// <summary>
/// Manages loading, instantiation, and unloading of game content, primarily via the Addressables system.
/// This class is a singleton and persists across scene loads.
/// </summary>
public class ContentManager : MonoBehaviour
{
    /// <summary>
    /// Gets the singleton instance of the ContentManager.
    /// </summary>
    public static ContentManager Instance { get; private set; }

    [Header("Content Settings")]
    [Tooltip("Timeout in seconds for any single loading operation.")]
    [SerializeField] private float loadingTimeout = 30f;

    // Store handles to release content correctly. The value type depends on the Addressables API used.
#if ENABLE_ADDRESSABLES
    private readonly Dictionary<string, AsyncOperationHandle> _loadedHandles = new Dictionary<string, AsyncOperationHandle>();
#endif

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeContentManager();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        // Release all content when the manager is destroyed.
        ReleaseAllContent();
    }

    private void InitializeContentManager()
    {
#if ENABLE_ADDRESSABLES
        Debug.Log("Content Manager Initialized with Addressables.");
        Addressables.InitializeAsync();
#else
        Debug.LogWarning("Content Manager Initialized without Addressables. Operations will be dummies.");
#endif
    }

    /// <summary>
    /// Loads multiple assets by a given Addressables label.
    /// </summary>
    /// <param name="label">The Addressables label to load assets from.</param>
    /// <returns>A Task that completes with a list of loaded objects, or null on failure/timeout.</returns>
    public async Task<IList<T>> LoadContentByLabelAsync<T>(string label) where T : UnityEngine.Object
    {
#if ENABLE_ADDRESSABLES
        if (_loadedHandles.ContainsKey(label))
        {
            Debug.LogWarning($"Content with label '{label}' is already loaded.");
            var existingHandle = _loadedHandles[label];
            return (IList<T>)existingHandle.Result;
        }

        try
        {
            var handle = Addressables.LoadAssetsAsync<T>(label, null);
            _loadedHandles[label] = handle;

            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(loadingTimeout));
            var completedTask = await Task.WhenAny(handle.Task, timeoutTask);

            if (completedTask == timeoutTask || handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"Failed or timed out loading content with label '{label}'.");
                ReleaseContentByLabel(label); // Clean up partial load
                return null;
            }

            Debug.Log($"Successfully loaded content with label '{label}'.");
            return handle.Result;
        }
        catch (Exception e)
        {
            Debug.LogError($"Exception while loading content with label '{label}': {e.Message}");
            ReleaseContentByLabel(label);
            return null;
        }
#else
        await Task.Yield(); // To make the method awaitable
        return null;
#endif
    }

    /// <summary>
    /// Instantiates a prefab from an Addressables address.
    /// </summary>
    /// <param name="address">The address of the prefab to instantiate.</param>
    /// <param name="position">The position for the new object.</param>
    /// <param name="rotation">The orientation of the new object.</param>
    /// <param name="parent">The parent for the new object.</param>
    /// <returns>A Task that completes with the instantiated GameObject, or null on failure/timeout.</returns>
    public async Task<GameObject> InstantiatePrefabAsync(string address, Vector3 position, Quaternion rotation, Transform parent = null)
    {
#if ENABLE_ADDRESSABLES
        try
        {
            var handle = Addressables.InstantiateAsync(address, position, rotation, parent);
            // We don't store instantiation handles in the same way as loaded assets,
            // as they are typically managed by the scene or other systems.
            // Releasing the handle is done via Addressables.ReleaseInstance(gameObject).

            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(loadingTimeout));
            var completedTask = await Task.WhenAny(handle.Task, timeoutTask);

            if (completedTask == timeoutTask || handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"Failed or timed out instantiating prefab '{address}'.");
                if (handle.IsValid()) Addressables.Release(handle);
                return null;
            }

            return handle.Result;
        }
        catch (Exception e)
        {
            Debug.LogError($"Exception while instantiating prefab '{address}': {e.Message}");
            return null;
        }
#else
        await Task.Yield();
        return null;
#endif
    }

    /// <summary>
    /// Releases content that was loaded by a specific label.
    /// </summary>
    /// <param name="label">The label of the content to release.</param>
    public void ReleaseContentByLabel(string label)
    {
#if ENABLE_ADDRESSABLES
        if (_loadedHandles.TryGetValue(label, out var handle))
        {
            Addressables.Release(handle);
            _loadedHandles.Remove(label);
            Debug.Log($"Released content with label '{label}'.");
        }
#endif
    }

    /// <summary>
    /// Releases all content loaded by this manager.
    /// </summary>
    public void ReleaseAllContent()
    {
#if ENABLE_ADDRESSABLES
        foreach (var handle in _loadedHandles.Values)
        {
            Addressables.Release(handle);
        }
        _loadedHandles.Clear();
        Debug.Log("Released all loaded content.");
#endif
    }

    /// <summary>
    /// Gets the number of currently loaded content groups/labels.
    /// </summary>
    public int GetLoadedContentCount()
    {
#if ENABLE_ADDRESSABLES
        return _loadedHandles.Count;
#else
        return 0;
#endif
    }

    /// <summary>
    /// Populates a list with the labels of all currently loaded content, avoiding new allocations.
    /// </summary>
    /// <param name="outputList">The list to clear and populate with loaded labels.</param>
    public void GetLoadedContentLabels(List<string> outputList)
    {
        outputList.Clear();
#if ENABLE_ADDRESSABLES
        foreach (var key in _loadedHandles.Keys)
        {
            outputList.Add(key);
        }
#endif
    }
}