
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
// saves the run into a json file
public class RunSaveSystem : MonoBehaviour
{
    private string SaveDirectory =>
        Path.Combine(Application.persistentDataPath, "Runs");

    public void SaveRun(RunData run)
    {
        if (!Directory.Exists(SaveDirectory))
        {
            Directory.CreateDirectory(SaveDirectory);
        }

        string filename =
            "Run_" +
            System.DateTime.Parse(run.startTime)
                .ToString("yyyy-MM-dd_HH-mm-ss-fff") +
            ".json";

        string path = Path.Combine(
            SaveDirectory,
            filename
        );

        string json = JsonUtility.ToJson(run, true);

        File.WriteAllText(path, json);

        Debug.Log("Run saved: " + path);
    }

    public List<RunData> LoadRuns()
    {
        List<RunData> runs = new List<RunData>();

        if (!Directory.Exists(SaveDirectory))
            return runs;

        string[] files = Directory.GetFiles(
            SaveDirectory,
            "*.json"
        );

        foreach (string file in files)
        {
            string json = File.ReadAllText(file);

            RunData run = JsonUtility.FromJson<RunData>(json);

            if (run != null)
                runs.Add(run);
        }

        return runs
            .OrderByDescending(run => run.startTime)
            .ToList();
    }
}
