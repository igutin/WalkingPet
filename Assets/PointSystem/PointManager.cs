using System;
using System.IO;
using UnityEngine;

[Serializable]
public class PlayerWallet
{
    public int totalPoints;
    public int lifetimePointsEarned;
}

public class PointManager : MonoBehaviour
{
    public static PointManager Instance { get; private set; }

    [Header("Earning Rules")]
    [Tooltip("Points awarded per 1 meter run. 0.001 = 1 point per 1 km.")]
    [SerializeField] private float pointsPerMeter = 0.001f;

    [Tooltip("Minimum distance (m) before any points are awarded.")]
    [SerializeField] private float minimumDistance = 0f;

    [Header("Debug")]
    [SerializeField] private bool logEarnings = true;

    [Tooltip("How many meters the debug button simulates.")]
    [SerializeField] private float debugDistanceMeters = 1000f;

    public event Action<int> OnPointsChanged;

    public int TotalPoints => wallet.totalPoints;
    public int LifetimePoints => wallet.lifetimePointsEarned;

    private PlayerWallet wallet = new PlayerWallet();

    private string SavePath =>
        Path.Combine(Application.persistentDataPath, "wallet.json");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadWallet();
    }



    public int AwardPointsForRun(RunData run)
    {
        if (run == null)
        {
            Debug.LogWarning("[PointManager] AwardPointsForRun called with null run.");
            return 0;
        }

        if (run.distanceMeters < minimumDistance)
        {
            Debug.Log($"[PointManager] Skipped: distance {run.distanceMeters:F1}m " +
                      $"< minimum {minimumDistance}m.");
            return 0;
        }

        int earned = Mathf.FloorToInt(run.distanceMeters * pointsPerMeter);

        Debug.Log($"[PointManager] {run.distanceMeters:F1}m × {pointsPerMeter} = " +
                  $"{run.distanceMeters * pointsPerMeter:F3} → {earned} pts.");

        if (earned > 0)
        {
            wallet.totalPoints += earned;
            wallet.lifetimePointsEarned += earned;

            SaveWallet();

            OnPointsChanged?.Invoke(wallet.totalPoints);

            if (logEarnings)
                Debug.Log($"[PointManager] Awarded {earned} pts. " +
                          $"New total: {wallet.totalPoints}");
        }

        return earned;
    }

    // ---------- Debug ----------

    public void DebugSimulateDistance()
    {
        Debug.Log($"[PointManager] DEBUG BUTTON: simulating " +
                  $"{debugDistanceMeters:F1} m...");

        RunData fakeRun = new RunData(
            DateTime.Now.ToString("o"),
            DateTime.Now.ToString("o"),
            debugDistanceMeters,
            0f
        );

        int earned = AwardPointsForRun(fakeRun);

        Debug.Log($"[PointManager] DEBUG DONE. Earned {earned} pts.");
    }


    public void ResetPoints()
    {
        wallet.totalPoints = 0;
        wallet.lifetimePointsEarned = 0;
        SaveWallet();
        OnPointsChanged?.Invoke(wallet.totalPoints);
        Debug.Log("[PointManager] Wallet reset to 0.");
    }

    // ---------- Spending ----------

    public bool CanAfford(int cost) => wallet.totalPoints >= cost;

    public bool TrySpendPoints(int cost)
    {
        if (cost <= 0) return false;
        if (!CanAfford(cost))
        {
            Debug.LogWarning($"[PointManager] Not enough points " +
                             $"({wallet.totalPoints}/{cost}).");
            return false;
        }

        wallet.totalPoints -= cost;
        SaveWallet();
        OnPointsChanged?.Invoke(wallet.totalPoints);

        Debug.Log($"[PointManager] Spent {cost} pts. " +
                  $"Remaining: {wallet.totalPoints}");
        return true;
    }

    public void AddPoints(int amount)
    {
        if (amount <= 0) return;
        wallet.totalPoints += amount;
        wallet.lifetimePointsEarned += amount;
        SaveWallet();
        OnPointsChanged?.Invoke(wallet.totalPoints);
    }

    // ---------- Persistence ----------

    private void LoadWallet()
    {
        if (!File.Exists(SavePath))
        {
            wallet = new PlayerWallet();
            return;
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            wallet = JsonUtility.FromJson<PlayerWallet>(json)
                     ?? new PlayerWallet();
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load wallet: {e.Message}");
            wallet = new PlayerWallet();
        }
    }

    private void SaveWallet()
    {
        try
        {
            string json = JsonUtility.ToJson(wallet, true);
            File.WriteAllText(SavePath, json);
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save wallet: {e.Message}");
        }
    }
}