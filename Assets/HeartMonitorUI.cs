// HeartMonitorUI.cs (鼓動アニメーション)
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HeartMonitorUI : MonoBehaviour
{
    [SerializeField] private LSLreceiver lslReceiver;
    [SerializeField] private Image heartImage;
    [SerializeField] private Image heartEcho;
    [SerializeField] private float beatDuration = 0.2f;

    private float nextBeatTime = 0f;

    void Start() { if (heartEcho != null) heartEcho.gameObject.SetActive(false); }

    void Update()
    {
        if (lslReceiver == null || !lslReceiver.IsStreamConnected) return;

        float bpm = lslReceiver.CurrentHeartRate;
        if (bpm <= 0) return;

        if (Time.unscaledTime >= nextBeatTime)
        {
            StopAllCoroutines();
            StartCoroutine(PlayBeatAnimation(bpm));
            nextBeatTime = Time.unscaledTime + (60f / bpm);
        }
    }

    IEnumerator PlayBeatAnimation(float bpm)
    {
        float elapsed = 0f;
        if (bpm >= 100 && heartEcho != null) heartEcho.gameObject.SetActive(true);

        while (elapsed < beatDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / beatDuration;
            float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.2f;
            heartImage.transform.localScale = Vector3.one * scale;
            yield return null;
        }
        heartImage.transform.localScale = Vector3.one;
        if (heartEcho != null) heartEcho.gameObject.SetActive(false);
    }
}