
using System;
using UnityEngine;
using TMPro;
// the run part's controls are to get from here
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
    private bool isPaused = false;

    private float pausedDuration = 0f;
    private DateTime pauseStartTime;
    private void Start()
    {
        gpsManager.OnDistanceUpdated += UpdateDistance;

        UpdateDistance(0f);
        UpdateTimerDisplay();

        statusText.text = "Not running";
    }
    // the run tracker is only updated when the app is running, and the time is updated in real time
    private void Update()
    {
        if (!IsRunning || isPaused)
            return;

        elapsedTime = (float)(
        DateTime.UtcNow - startTime.ToUniversalTime()
    ).TotalSeconds - pausedDuration;

        UpdateTimerDisplay();
    }
    // attached to the start button, when pressed, it will start the run and reset the previous data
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
    // attached to the stop button, when pressed, it will stop the run and save the data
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


    
    // pauses the run when the app is paused, and resumes it when the app is resumed
    // pause happens with a button, and resume happens with the same button, but the text changes to "Resume" when paused
    public void TogglePauseRun()
    {
        if (!IsRunning)
            return;

        if (!isPaused)
        {
            // Pause GPS tracking.
            gpsManager.StopTracking();

            // Record pause start.
            pauseStartTime = DateTime.UtcNow;

            isPaused = true;
            statusText.text = "Paused";
        }
        else
        {
            // Resume GPS tracking.
            gpsManager.ResetDistanceReference();
            gpsManager.StartTracking();

            // Calculate how long the run was paused.
            pausedDuration += (float)(
                DateTime.UtcNow - pauseStartTime
            ).TotalSeconds;

            isPaused = false;
            statusText.text = "Running";
        }
    }
    
    // Update the distance display in the UI.
    private void UpdateDistance(float distance)
    {
        CurrentDistance = distance;

        // Convert meters to kilometers.
        float kilometers = distance / 1000f;

        distanceText.text =
            kilometers.ToString("F2") + " km";
    }
    // Update the timer display in the UI.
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
