using UnityEngine;
using LSL;
using System.Collections;

public class LSLreceiver : MonoBehaviour
{
    public float CurrentHeartRate { get; private set; } = 0;
    public bool IsStreamConnected => isConnected;

    [Tooltip("LSL送信側のStream Type（例: HeartRate）")]
    public string streamType = "HeartRate";

    private StreamInlet inlet;
    private float[] sample;
    private bool isConnected = false;
    private float disconnectTimeout = 2f;
    private float lastSampleTime = 0f;

    void Start()
    {
        Debug.Log($"<color=cyan>[LSL] 検索開始: type = {streamType}</color>");
        StartCoroutine(SearchInitialStream());
    }

    void Update()
    {
        if (inlet == null) return;

        double timestamp = inlet.pull_sample(sample, 0.0);

        if (timestamp != 0.0)
        {
            CurrentHeartRate = sample[0];
            lastSampleTime = Time.time;

            if (!isConnected)
            {
                isConnected = true;
                Debug.Log($"<color=green>[LSL] 接続成功: {inlet.info().name()} (BPM: {CurrentHeartRate})</color>");
            }
        }
        else if (isConnected && Time.time - lastSampleTime > disconnectTimeout)
        {
            isConnected = false;
            Debug.LogWarning($"[LSL] 接続タイムアウト: {disconnectTimeout}秒間受信なし。再接続を試みます。");
            CloseInlet();
            StartCoroutine(ReconnectLoop());
        }
    }

    private IEnumerator SearchInitialStream()
    {
        while (inlet == null)
        {
            StreamInfo[] infos = LSL.LSL.resolve_stream("type", streamType, 1, 0.1f);
            if (infos.Length > 0)
            {
                ConnectToStream(infos[0]);
                yield break;
            }
            yield return new WaitForSeconds(1f);
        }
    }

    private IEnumerator ReconnectLoop()
    {
        while (inlet == null)
        {
            StreamInfo[] infos = LSL.LSL.resolve_stream("type", streamType, 1, 0.1f);
            if (infos.Length > 0)
            {
                ConnectToStream(infos[0]);
                yield break;
            }
            yield return new WaitForSeconds(2f);
        }
    }

    private void ConnectToStream(StreamInfo info)
    {
        inlet = new StreamInlet(info);
        sample = new float[inlet.info().channel_count()];
        inlet.open_stream();
        lastSampleTime = Time.time;
        isConnected = true;
        Debug.Log($"<color=green>[LSL] ストリーム '{info.name()}' に接続完了。</color>");
    }

    private void CloseInlet()
    {
        if (inlet != null)
        {
            inlet.close_stream();
            inlet.Dispose();
            inlet = null;
        }
    }

    private void OnDestroy() => CloseInlet();
}