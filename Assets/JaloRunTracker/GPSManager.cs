
using System;
using System.Collections;
using UnityEngine;

public class GPSManager : MonoBehaviour
{
    // uses Unity's location service to track the user's GPS location and calculate distance traveled.
    // It also provides a method for native Android/iOS implementations to submit location data.
    [Header("GPS Settings")]
    [SerializeField] private float desiredAccuracy = 5f;
    [SerializeField] private float updateDistance = 1f;
    [SerializeField] private float maxAccuracy = 25f;

    [Header("Movement Filtering")]
    [SerializeField] private float maxRunningSpeed = 12f;
    [SerializeField] private float minMovementDistance = 2f;
    [SerializeField] private float maxLocationGap = 30f;

    [Header("Tracking Source")]
    [SerializeField] private bool useUnityLocationService = true;

    public float TotalDistance { get; private set; }

    public bool IsTracking { get; private set; }

    public event Action<float> OnDistanceUpdated;

    private double previousLatitude;
    private double previousLongitude;
    private double previousTimestamp;

    private bool hasPreviousLocation;

    private Coroutine trackingCoroutine;

    // Starts GPS tracking.
    public void StartTracking()
    {
        if (IsTracking)
            return;

        IsTracking = true;

        if (useUnityLocationService)
        {
            trackingCoroutine = StartCoroutine(
                StartUnityGPS()
            );
        }

        // If using native tracking, your Android/iOS
        // bridge should start its location service here.
    }

    // Stops GPS tracking.
    public void StopTracking()
    {
        if (!IsTracking)
            return;

        IsTracking = false;

        if (trackingCoroutine != null)
        {
            StopCoroutine(trackingCoroutine);
            trackingCoroutine = null;
        }

        if (useUnityLocationService &&
            Input.location.status != LocationServiceStatus.Stopped)
        {
            Input.location.Stop();
        }

        hasPreviousLocation = false;
    }

    // Unity GPS implementation for foreground tracking.
    private IEnumerator StartUnityGPS()
    {
        if (!Input.location.isEnabledByUser)
        {
            Debug.LogError("GPS is disabled by the user.");
            IsTracking = false;
            yield break;
        }

        Input.location.Start(
            desiredAccuracy,
            updateDistance
        );

        int wait = 20;

        while (Input.location.status ==
               LocationServiceStatus.Initializing && wait > 0)
        {
            yield return new WaitForSeconds(1);
            wait--;
        }

        if (Input.location.status !=
            LocationServiceStatus.Running)
        {
            Debug.LogError("Could not initialize GPS.");

            IsTracking = false;
            yield break;
        }

        while (IsTracking)
        {
            LocationInfo location = Input.location.lastData;

            SubmitLocation(
                location.latitude,
                location.longitude,
                location.timestamp,
                location.horizontalAccuracy
            );

            yield return new WaitForSeconds(1f);
        }
    }

    // Shared location input.
    // Android and iOS native implementations should call this method.
    public void SubmitLocation(
        double latitude,
        double longitude,
        double timestamp,
        float accuracy)
    {
        if (!IsTracking)
            return;

        // Reject inaccurate GPS readings.
        if (accuracy < 0 || accuracy > maxAccuracy)
            return;

        // First location establishes our starting position.
        if (!hasPreviousLocation)
        {
            SetPreviousLocation(
                latitude,
                longitude,
                timestamp
            );

            return;
        }

        double timeDifference =
            timestamp - previousTimestamp;

        if (timeDifference <= 0)
            return;

        // Avoid calculating distance across large GPS gaps.
        if (timeDifference > maxLocationGap)
        {
            SetPreviousLocation(
                latitude,
                longitude,
                timestamp
            );

            return;
        }

        float distance = CalculateDistance(
            previousLatitude,
            previousLongitude,
            latitude,
            longitude
        );

        float speed = distance / (float)timeDifference;

        // Reject unrealistic GPS jumps.
        if (speed > maxRunningSpeed)
        {
            SetPreviousLocation(
                latitude,
                longitude,
                timestamp
            );

            return;
        }

        // Ignore small movements caused by GPS drift.
        if (distance >= minMovementDistance)
        {
            TotalDistance += distance;

            OnDistanceUpdated?.Invoke(TotalDistance);
        }

        SetPreviousLocation(
            latitude,
            longitude,
            timestamp
        );
    }

    private void SetPreviousLocation(
        double latitude,
        double longitude,
        double timestamp)
    {
        previousLatitude = latitude;
        previousLongitude = longitude;
        previousTimestamp = timestamp;

        hasPreviousLocation = true;
    }

    // Haversine formula.
    private float CalculateDistance(
        double lat1,
        double lon1,
        double lat2,
        double lon2)
    {
        const double EarthRadius = 6371000.0;

        double dLat =
            (lat2 - lat1) * Math.PI / 180.0;

        double dLon =
            (lon2 - lon1) * Math.PI / 180.0;

        double a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(lat1 * Math.PI / 180.0) *
            Math.Cos(lat2 * Math.PI / 180.0) *
            Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c =
            2 * Math.Atan2(
                Math.Sqrt(a),
                Math.Sqrt(1 - a)
            );

        return (float)(EarthRadius * c);
    }

    // Resets distance for a new run.
    public void ResetDistance()
    {
        TotalDistance = 0f;
        hasPreviousLocation = false;

        OnDistanceUpdated?.Invoke(TotalDistance);
    }
    public void ResetDistanceReference()
    {
        hasPreviousLocation = false;
    }
    private void OnDestroy()
    {
        StopTracking();
    }
}
