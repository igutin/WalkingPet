
using System;
// data class for the run
[Serializable]
public class RunData
{
    public string startTime;
    public string endTime;

    public float distanceMeters;
    public float durationSeconds;

    public RunData(
        string start,
        string end,
        float distance,
        float duration)
    {
        startTime = start;
        endTime = end;
        distanceMeters = distance;
        durationSeconds = duration;
    }
}
