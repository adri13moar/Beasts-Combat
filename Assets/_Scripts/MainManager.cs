using Project.Beasts;
using Project.Moves;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    [SerializeField] private BeastDatabase beastDatabase;
    [SerializeField] private MoveDatabase moveDatabase;
    [SerializeField] private MoveEffectDatabase moveEffectDatabase;
    public BeastDatabase BeastDatabase => beastDatabase; 
    public MoveDatabase MoveDatabase => moveDatabase; 
    public MoveEffectDatabase MoveEffectDatabase => moveEffectDatabase; 
    public static MainManager Instance { get; private set; }
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (beastDatabase == null)
        {
            Debug.LogError("BeastDatabase is not assigned at MainManager");
        }

        if (moveDatabase == null)
        {
            Debug.LogError("MoveDatabase is not assigned at MainManager");
        }

        if (moveEffectDatabase == null)
        {
            Debug.LogError("MoveEffectDatabase is not assigned at MainManager");
        }
    }
}
