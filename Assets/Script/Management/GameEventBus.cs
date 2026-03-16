using UnityEngine;

public readonly struct PipeRotatedEvent
{
    public PipeRotatedEvent(Cell cell, Pipe pipe)
    {
        Cell = cell;
        Pipe = pipe;
    }

    public Cell Cell { get; }
    public Pipe Pipe { get; }
}

public readonly struct RotationStateChangedEvent
{
    public RotationStateChangedEvent(int usedRotations, int leftRotations, int maxRotations)
    {
        UsedRotations = usedRotations;
        LeftRotations = leftRotations;
        MaxRotations = maxRotations;
    }

    public int UsedRotations { get; }
    public int LeftRotations { get; }
    public int MaxRotations { get; }
}

public readonly struct LevelWonEvent
{
    public LevelWonEvent(GridManager grid)
    {
        Grid = grid;
    }

    public GridManager Grid { get; }
}

public readonly struct LevelLostEvent
{
    public LevelLostEvent(GridManager grid)
    {
        Grid = grid;
    }

    public GridManager Grid { get; }
}

public sealed class GameEventBus : MonoBehaviour
{
    private static GameEventBus instance;

    public static GameEventBus Instance => instance;
    public static bool HasInstance => instance != null;

    public static GameEventBus RuntimeInstance
    {
        get
        {
            if (instance == null)
            {
                GameObject busObject = new("GameEventBus");
                instance = busObject.AddComponent<GameEventBus>();
            }

            return instance;
        }
    }

    public event System.Action<PipeRotatedEvent> PipeRotated;
    public event System.Action<RotationStateChangedEvent> RotationStateChanged;
    public event System.Action<LevelWonEvent> LevelWon;
    public event System.Action<LevelLostEvent> LevelLost;

    public bool HasRotationState { get; private set; }
    public RotationStateChangedEvent LastRotationState { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        _ = RuntimeInstance;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PublishPipeRotated(PipeRotatedEvent payload)
    {
        PipeRotated?.Invoke(payload);
    }

    public void PublishRotationStateChanged(RotationStateChangedEvent payload)
    {
        LastRotationState = payload;
        HasRotationState = true;
        RotationStateChanged?.Invoke(payload);
    }

    public void PublishLevelWon(LevelWonEvent payload)
    {
        LevelWon?.Invoke(payload);
    }

    public void PublishLevelLost(LevelLostEvent payload)
    {
        LevelLost?.Invoke(payload);
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
