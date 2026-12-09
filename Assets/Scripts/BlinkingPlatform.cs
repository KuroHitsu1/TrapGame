using UnityEngine;

// Platform yang muncul dan hilang dengan irama tetap.
// Urutan satu siklus: tampil -> berkedip (peringatan) -> hilang -> tampil lagi.
// Pasang di Cube biasa (Box Collider biasa, bukan trigger).
public class BlinkingPlatform : MonoBehaviour
{
    [Tooltip("Lama platform tampil penuh (detik)")]
    public float onTime = 2f;

    [Tooltip("Lama berkedip sebagai peringatan sebelum hilang (detik). Masih bisa diinjak")]
    public float warnTime = 0.6f;

    [Tooltip("Lama platform hilang (detik)")]
    public float offTime = 1.5f;

    [Tooltip("Menggeser irama supaya tiap platform tidak serempak")]
    public float startOffset = 0f;

    [Tooltip("Kecepatan kedip saat peringatan (kedipan per detik)")]
    public float warnBlinkRate = 8f;

    Renderer[] renderers;
    Collider[] colliders;
    float cycle;
    bool lastVisible = true;
    bool lastSolid = true;

    void Start()
    {
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();
        cycle = onTime + warnTime + offTime;
    }

    void Update()
    {
        float t = (Time.time + startOffset) % cycle;

        if (t < onTime)
        {
            SetState(true, true);
        }
        else if (t < onTime + warnTime)
        {
            // Masih padat, tapi tampilannya berkedip
            bool visible = Mathf.FloorToInt((t - onTime) * warnBlinkRate) % 2 == 0;
            SetState(visible, true);
        }
        else
        {
            SetState(false, false);
        }
    }

    void SetState(bool visible, bool solid)
    {
        if (visible != lastVisible)
        {
            foreach (Renderer r in renderers) r.enabled = visible;
            lastVisible = visible;
        }

        if (solid != lastSolid)
        {
            foreach (Collider c in colliders) c.enabled = solid;
            lastSolid = solid;
        }
    }
}
