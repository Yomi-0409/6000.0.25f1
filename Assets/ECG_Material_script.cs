using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
public class LineFadeOut : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private Material lineMaterial;

    public float fadeDuration = 2f;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        // 🔸 ここを sharedMaterial に変更
        lineMaterial = lineRenderer.sharedMaterial;

        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        Color startColor = lineMaterial.color;
        float startAlpha = startColor.a;
        float time = 0f;

        while (time < fadeDuration)
        {
            float t = time / fadeDuration;
            Color newColor = startColor;
            newColor.a = Mathf.Lerp(startAlpha, 0f, t);

            // 🔸 sharedMaterial を更新
            lineMaterial.color = newColor;

            time += Time.deltaTime;
            yield return null;
        }

        Color finalColor = startColor;
        finalColor.a = 0f;
        lineMaterial.color = finalColor;

    }
}
