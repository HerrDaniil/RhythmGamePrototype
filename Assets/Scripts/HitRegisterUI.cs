using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HitRegisterUI : MonoBehaviour
{
    public static HitRegisterUI Instance;

    public RectTransform hitRegisterPanel;
    public GameObject hitMarkerPrefab;
    public int maxMarkers = 15;
    public float fadeDuration = 0.5f;

    private Queue<GameObject> markerQueue = new Queue<GameObject>();

    private void Start()
    {
        if (Instance == null)
            Instance = this;
    }
    public void RegisterHit(float timingOffset, float maxOffset)
    {
        float normalized = Mathf.Clamp(timingOffset / maxOffset, -1f, 1f);
        float posX = normalized * (hitRegisterPanel.rect.width / 2f);

        GameObject marker = Instantiate(hitMarkerPrefab, hitRegisterPanel);
        marker.GetComponent<RectTransform>().anchoredPosition = new Vector2(posX, 0f);

        markerQueue.Enqueue(marker);

        if (markerQueue.Count > maxMarkers)
        {
            GameObject old = markerQueue.Dequeue();
            StartCoroutine(FadeOutAndDestroy(old));
        }

        UpdateFades();
    }

    private void UpdateFades()
    {
        int i = 0;
        foreach (GameObject marker in markerQueue)
        {
            Image img = marker.GetComponent<Image>();
            if (img == null) continue;

            if ((i + 1) % 3 == 0)
            {
                Color c = img.color;
                c.a = 0.3f;
                img.color = c;
            }
            else
            {
                Color c = img.color;
                c.a = 1f;
                img.color = c;
            }
            i++;
        }
    }

    private System.Collections.IEnumerator FadeOutAndDestroy(GameObject obj)
    {
        Image img = obj.GetComponent<Image>();
        if (img == null)
        {
            Destroy(obj);
            yield break;
        }

        float elapsed = 0f;
        Color original = img.color;

        while (elapsed < fadeDuration)
        {
            float t = elapsed / fadeDuration;
            img.color = new Color(original.r, original.g, original.b, Mathf.Lerp(original.a, 0f, t));
            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(obj);
    }
}
