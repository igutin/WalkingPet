using System;
using UnityEngine;
using TMPro;
// the run part's controls are to get from here
public class RunManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GPSManager gpsManager;
    [SerializeField] private RunSaveSystem saveSystem;
    [SerializeField] private PointManager pointManager;

    [Header("UI")]
    [SerializeField] private TMP_Text distanceText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text pointsText;

    public bool IsRunning { get; private set; }

    public float CurrentDistance { get; private set; }

    private DateTime startTime;
    private float elapsedTime;
    private bool isPaused = false;

    private float pausedDuration = 0f;
    private DateTime pauseStartTime;

    private void Start()
    {
        gpsManager.OnDistanceUpdated += UpdateDistance;

        if (pointManager != null)
            pointManager.OnPointsChanged += UpdatePointsDisplay;

        UpdateDistance(0f);
        UpdateTimerDisplay();

        if (pointsText != null)
            UpdatePointsDisplay(pointManager != null
                ? pointManager.TotalPoints : 0);

        statusText.text = "Not running";
    }

    private void Update()
    {
        if (!IsRunning || isPaused)
            return;

        elapsedTime = (float)(
            DateTime.UtcNow - startTime.ToUniversalTime()
        ).TotalSeconds - pausedDuration;

        UpdateTimerDisplay();
    }

    public void StartRun()
    {
        if (IsRunning)
            return;

        gpsManager.ResetDistance();

        CurrentDistance = 0f;
        elapsedTime = 0f;

        startTime = DateTime.Now;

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

        gpsManager.StopTracking();

        elapsedTime = (float)(
            DateTime.UtcNow - startTime.ToUniversalTime()
        ).TotalSeconds;

        RunData completedRun = new RunData(
            startTime.ToString("o"),
            DateTime.Now.ToString("o"),
            CurrentDistance,
            elapsedTime
        );

        saveSystem.SaveRun(completedRun);

        if (pointManager != null)
            pointManager.AwardPointsForRun(completedRun);

        IsRunning = false;

        UpdateTimerDisplay();

        statusText.text = "Run completed!";

        Debug.Log("Run finished and saved!");
    }

    public void TogglePauseRun()
    {
        if (!IsRunning)
            return;

        if (!isPaused)
        {
            gpsManager.StopTracking();

            pauseStartTime = DateTime.UtcNow;

            isPaused = true;
            statusText.text = "Paused";
        }
        else
        {
            gpsManager.ResetDistanceReference();
            gpsManager.StartTracking();

            pausedDuration += (float)(
                DateTime.UtcNow - pauseStartTime
            ).TotalSeconds;

            isPaused = false;
            statusText.text = "Running";
        }
    }

    private void UpdateDistance(float distance)
    {
        CurrentDistance = distance;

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

    private void UpdatePointsDisplay(int total)
    {
        if (pointsText != null)
            pointsText.text = $"{total} pts";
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

        if (pointManager != null)
            pointManager.OnPointsChanged -= UpdatePointsDisplay;
    }
}