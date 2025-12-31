using UnityEngine;
using System;
using System.IO;
using System.Collections;
using System.Text;

public class HeartRateDataLogger : MonoBehaviour
{
    [SerializeField] private LSLreceiver lslReceiver;
    private StringBuilder _csvBuffer;
    private bool _isLogging = false;
    private string _currentCsvPath;
    private float _startRealTime;

    public string CurrentCsvPath => _currentCsvPath;

    public void StartLogging(string timestamp)
    {
        string rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "HeartRate_Experiment", "Data");
        if (!Directory.Exists(rootPath)) Directory.CreateDirectory(rootPath);

        _currentCsvPath = Path.Combine(rootPath, $"HeartRateLog_{timestamp}.csv");
        _csvBuffer = new StringBuilder();
        _csvBuffer.AppendLine("ElapsedTime (s),HeartRate (BPM)");

        _startRealTime = Time.unscaledTime;
        _isLogging = true;
        StartCoroutine(LogLoop());
    }

    private IEnumerator LogLoop()
    {
        int nextSecond = 0;
        while (_isLogging)
        {
            float elapsed = Time.unscaledTime - _startRealTime;
            if (elapsed >= nextSecond)
            {
                float hr = (lslReceiver != null && lslReceiver.IsStreamConnected) ? lslReceiver.CurrentHeartRate : 0;
                _csvBuffer.AppendLine($"{nextSecond}.0,{hr:F1}");
                nextSecond++;
            }
            yield return null;
        }
    }

    public void StopLogging()
    {
        if (!_isLogging) return;
        _isLogging = false;

        if (_csvBuffer != null)
        {
            try
            {
                File.WriteAllText(_currentCsvPath, _csvBuffer.ToString(), Encoding.UTF8);
            }
            catch (Exception e)
            {
                Debug.LogError($"CSV•Û‘¶Ž¸”s: {e.Message}");
            }
            _csvBuffer = null;
        }
    }
}