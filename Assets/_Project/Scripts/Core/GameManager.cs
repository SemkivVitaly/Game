using UnityEngine;

// Основной менеджер игры, управляет состоянием игры (в меню, в игре, пауза).
// Синглтон, который существует на протяжении всей игры.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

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
}