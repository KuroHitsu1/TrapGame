using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Layar berkedip merah sebentar saat pemain mati.
// Pasang di UI Image merah selebar layar bernama "DeathFlash" (di dalam Canvas scene Course).
[RequireComponent(typeof(Image))]
public class DeathFlash : MonoBehaviour
{
    public static DeathFlash Instance;

    [Tooltip("Seberapa pekat merah saat mulai (0 sampai 1)")]
    [Range(0f, 1f)]
    public float startAlpha = 0.5f;

    [Tooltip("Lama memudar (detik)")]
    public float fadeTime = 0.5f;

    Image image;
    Coroutine running;

    void Awake()
    {
        Instance = this;
        image = GetComponent<Image>();
        image.raycastTarget = false;   // supaya tidak menghalangi klik tombol
        SetAlpha(0f);
    }

    public void Flash()
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            SetAlpha(Mathf.Lerp(startAlpha, 0f, t / fadeTime));
            yield return null;
        }

        SetAlpha(0f);
        running = null;
    }

    void SetAlpha(float a)
    {
        Color c = image.color;
        c.a = a;
        image.color = c;
    }
}
