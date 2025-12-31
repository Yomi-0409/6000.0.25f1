using UnityEngine;
using System.IO;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

public class HeartRateGraphGenerator : MonoBehaviour
{
    [SerializeField] private HeartRateDataLogger dataLogger;

    public void GenerateGraph()
    {
        string csvPath = dataLogger.CurrentCsvPath;
        if (string.IsNullOrEmpty(csvPath) || !File.Exists(csvPath)) return;

        string graphPath = csvPath.Replace(".csv", ".png");
        string pythonScriptPath = Path.Combine(Application.temporaryCachePath, "gen_graph_u6.py");

        string script = $@"
import pandas as pd
import matplotlib.pyplot as plt

try:
    df = pd.read_csv(r'{csvPath}')
    if not df.empty:
        plt.figure(figsize=(12, 6))
        plt.plot(df['ElapsedTime (s)'], df['HeartRate (BPM)'], color='red', marker='o', markersize=3)
        plt.xlim(left=0)
        plt.ylim(0, 150)
        plt.title('Heart Rate Session')
        plt.grid(True)
        plt.savefig(r'{graphPath}')
except Exception as e:
    print(e)
";
        File.WriteAllText(pythonScriptPath, script);

        ProcessStartInfo start = new ProcessStartInfo
        {
            FileName = "python",
            Arguments = $"\"{pythonScriptPath}\"",
            UseShellExecute = false,
            CreateNoWindow = true
        };
        Process.Start(start);
    }
}