using UnityEngine;
using UnityEngine.Pool;

// A helper component to automatically return particles to the pool when they finish playing.
[RequireComponent(typeof(ParticleSystem))]
public class ParticleReturnToPool : MonoBehaviour 
{ 
    private ParticleSystem _particleSystem; 
    private IObjectPool<ParticleSystem> _pool; 
    
    private void Awake() 
    { 
        _particleSystem = GetComponent<ParticleSystem>(); 
    } 
    
    public void SetPool(IObjectPool<ParticleSystem> pool) 
    { 
        _pool = pool; 
    } 
    
    private void OnParticleSystemStopped() 
    { 
        // This is the crucial callback that allows us to know when the effect is done. 
        _pool.Release(this._particleSystem); 
    } 
}