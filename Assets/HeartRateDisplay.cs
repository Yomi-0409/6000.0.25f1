// HeartRateDisplay.cs
using UnityEngine;
using TMPro;

public class HeartRateDisplay : MonoBehaviour
{
    public LSLreceiver hrManager;
    public TMP_Text hrText;

    void Update()
    {
        if (hrManager != null && hrManager.IsStreamConnected)
            hrText.text = hrManager.CurrentHeartRate.ToString("F0");
        else
            hrText.text = "---";
    }
}