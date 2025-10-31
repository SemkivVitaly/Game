using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

// If ParticleEffectType is in a different namespace, you might need to add a using statement here
// For example: using YourGame.Particles; 

public class ParticleManager : MonoBehaviour 
{ 
    #region Singleton 
    // A more robust and clear Singleton pattern. 
    public static ParticleManager Instance { get; private set; } 
    
    private void Awake() 
    { 
        if (Instance != null && Instance != this) 
        { 
            Destroy(gameObject); 
            return; 
        } 
        Instance = this; 
        DontDestroyOnLoad(gameObject); 
        InitializePools(); 
    } 
    #endregion 

    [System.Serializable] 
    public class ParticleEffect 
    { 
        [Tooltip("The enum identifier for this effect.")] 
        public ParticleEffectType type; 
        [Tooltip("The Particle System prefab to be instantiated.")] 
        public ParticleSystem prefab; 
    } 

    [Header("Particle Effects Configuration")] 
    [Tooltip("A list of all particle effects managed by this system.")] 
    [SerializeField] private List<ParticleEffect> particleEffects; 

    // A dictionary mapping the enum to its corresponding object pool. 
    private Dictionary<ParticleEffectType, IObjectPool<ParticleSystem>> _particlePools; 
    
    private void InitializePools() 
    { 
        _particlePools = new Dictionary<ParticleEffectType, IObjectPool<ParticleSystem>>(); 
        foreach (var effect in particleEffects) 
        { 
            if (effect.prefab == null) 
            { 
                Debug.LogWarning($"ParticleEffect '{effect.type}' has a null prefab assigned."); 
                continue; 
            } 
            if (_particlePools.ContainsKey(effect.type)) 
            { 
                Debug.LogWarning($"A particle effect pool for '{effect.type}' already exists. Skipping duplicate."); 
                continue; 
            } 
            
            // Create a new pool for this effect type. 
            var pool = new ObjectPool<ParticleSystem>( 
                createFunc: () => CreatePooledParticle(effect.prefab), 
                actionOnGet: (ps) => OnGetFromPool(ps), 
                actionOnRelease: (ps) => OnReleaseToPool(ps), 
                actionOnDestroy: (ps) => Destroy(ps.gameObject), 
                collectionCheck: false, // Set to true for extra error checking, but with a performance cost. 
                defaultCapacity: 10, 
                maxSize: 100 
            ); 
            _particlePools.Add(effect.type, pool); 
        } 
    } 

    /// <summary> 
    /// Plays a particle effect from the pool at a specified position and rotation. 
    /// </summary> 
    /// <param name="effectType">The type of effect to play.</param> 
    /// <param name="position">The world position to play the effect at.</param> 
    /// <param name="rotation">The world rotation for the effect.</param> 
    public void Play(ParticleEffectType effectType, Vector3 position, Quaternion rotation) 
    { 
        if (!_particlePools.TryGetValue(effectType, out var pool)) 
        { 
            Debug.LogWarning($"No particle pool found for effect type '{effectType}'."); 
            return; 
        } 
        
        // Get a particle system from the pool. 
        ParticleSystem particleInstance = pool.Get(); 
        
        // Position and play the effect. 
        particleInstance.transform.position = position; 
        particleInstance.transform.rotation = rotation; 
        particleInstance.Play(); 
    } 

    /// <summary> 
    /// Plays a particle effect from the pool at a specified position with default rotation. 
    /// </summary> 
    /// <param name="effectType">The type of effect to play.</param> 
    /// <param name="position">The world position to play the effect at.</param> 
    public void Play(ParticleEffectType effectType, Vector3 position) 
    { 
        Play(effectType, position, Quaternion.identity); 
    } 

    #region Pool Management Methods 
    private ParticleSystem CreatePooledParticle(ParticleSystem prefab) 
    { 
        ParticleSystem instance = Instantiate(prefab); 
        
        // Configure the particle system to notify us when it's done. 
        var main = instance.main; 
        main.stopAction = ParticleSystemStopAction.Callback; 
        
        // Add the helper component and give it a reference to its pool. 
        var returnToPool = instance.gameObject.AddComponent<ParticleReturnToPool>(); 
        returnToPool.SetPool(_particlePools[GetEffectTypeByPrefab(prefab)]); 
        
        return instance; 
    } 
    
    private void OnGetFromPool(ParticleSystem particleSystem) 
    { 
        particleSystem.gameObject.SetActive(true); 
    } 
    
    private void OnReleaseToPool(ParticleSystem particleSystem) 
    { 
        particleSystem.gameObject.SetActive(false); 
    } 
    
    // Helper to find which enum type a prefab corresponds to. 
    private ParticleEffectType GetEffectTypeByPrefab(ParticleSystem prefab) 
    { 
        foreach (var effect in particleEffects) 
        { 
            if (effect.prefab == prefab) 
            { 
                return effect.type; 
            } 
        } 
        return ParticleEffectType.None; 
    } 
    #endregion 
}