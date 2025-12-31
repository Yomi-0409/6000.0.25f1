using UnityEngine;

public class sessionmanager : MonoBehaviour
{
    [Header("使用するスクリプトの参照")]
    [SerializeField] private HeartRateDataLogger logger;
    [SerializeField] private HeartRateGraphGenerator graphGenerator;

    [Header("操作設定")]
    [SerializeField] private KeyCode toggleKey = KeyCode.L;

    private bool isLogging = false;

    void Update()
    {
        // Active Input Handling を 'Both' に設定している場合に動作
        if (Input.GetKeyDown(toggleKey))
        {
            if (!isLogging)
                StartSession();
            else
                StopSession();
        }
    }

    public void StartSession()
    {
        if (logger == null || isLogging) return;

        string timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
        logger.StartLogging(timestamp);
        isLogging = true;
        Debug.Log("<color=cyan>【セッション開始】CSV保存を開始しました。</color>");
    }

    public void StopSession()
    {
        if (logger == null || !isLogging) return;

        logger.StopLogging();
        isLogging = false;
        Debug.Log("<color=green>【セッション終了】CSVを保存し、グラフを生成します。</color>");

        if (graphGenerator != null)
        {
            graphGenerator.GenerateGraph();
        }
    }
}