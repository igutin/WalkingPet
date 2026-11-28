
using System;
using UnityEngine;
using TMPro;

public class RunManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GPSManager gpsManager;
    [SerializeField] private RunSaveSystem saveSystem;

    [Header("UI")]
    [SerializeField] private TMP_Text distanceText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text statusText;

    public bool IsRunning { get; private set; }

    public float CurrentDistance { get; private set; }

    private DateTime startTime;
    private float elapsedTime;

    private void Start()
    {
        gpsManager.OnDistanceUpdated += UpdateDistance;

        UpdateDistance(0f);
        UpdateTimerDisplay();

        statusText.text = "Not running";
    }

    private void Update()
    {
        if (!IsRunning)
            return;

        elapsedTime = (float)(
            DateTime.UtcNow - startTime.ToUniversalTime()
        ).TotalSeconds;

        UpdateTimerDisplay();
    }

    public void StartRun()
    {
        if (IsRunning)
            return;

        // Reset previous run data.
        gpsManager.ResetDistance();

        CurrentDistance = 0f;
        elapsedTime = 0f;

        // Record starting time.
        startTime = DateTime.Now;

        // Start GPS.
        gpsManager.StartTracking();

        IsRunning = true;

        UpdateDistance(0f);
        UpdateTimerDisplay();

        statusText.text = "Running";

        Debug.Log("Run started!");
    }

    public void StopRun()
    {
        if (!IsRunning)
            return;

        // Stop GPS tracking.
        gpsManager.StopTracking();

        // Calculate final duration.
        elapsedTime = (float)(
            DateTime.UtcNow - startTime.ToUniversalTime()
        ).TotalSeconds;

        // Create completed run.
        RunData completedRun = new RunData(
            startTime.ToString("o"),
            DateTime.Now.ToString("o"),
            CurrentDistance,
            elapsedTime
        );

        // Save completed run.
        saveSystem.SaveRun(completedRun);

        IsRunning = false;

        UpdateTimerDisplay();

        statusText.text = "Run completed!";

        Debug.Log("Run finished and saved!");
    }

    private void UpdateDistance(float distance)
    {
        CurrentDistance = distance;

        // Convert meters to kilometers.
        float kilometers = distance / 1000f;

        distanceText.text =
            kilometers.ToString("F2") + " km";
    }

    private void UpdateTimerDisplay()
    {
        TimeSpan time = TimeSpan.FromSeconds(elapsedTime);

        timerText.text = string.Format(
            "{0:00}:{1:00}:{2:00}",
            (int)time.TotalHours,
            time.Minutes,
            time.Seconds
        );
    }

    private void OnDestroy()
    {
        if (gpsManager != null)
        {
            gpsManager.OnDistanceUpdated -= UpdateDistance;
        }

        if (IsRunning && gpsManager != null)
        {
            gpsManager.StopTracking();
        }
    }
}
