using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Menampilkan gambar acak sebentar saat pemain mati.
// Pasang di UI Image bernama "MemeImage" (di dalam Canvas scene Course).
[RequireComponent(typeof(Image))]
public class MemePopup : MonoBehaviour
{
    public static MemePopup Instance;

    [Tooltip("Seret gambar (Sprite) ke sini. Tambah sebanyak yang diinginkan")]
    public Sprite[] memes;

    [Tooltip("Berapa detik gambar tampil")]
    public float showTime = 1.0f;

    [Tooltip("Lama efek membesar saat muncul (detik)")]
    public float popTime = 0.15f;

    Image image;
    Coroutine running;
    int lastIndex = -1;

    void Awake()
    {
        Instance = this;
        image = GetComponent<Image>();
        image.raycastTarget = false;   // supaya tidak menghalangi klik tombol
        image.preserveAspect = true;   // proporsi gambar tidak gepeng
        image.enabled = false;
    }

    public void Show()
    {
        if (memes == null || memes.Length == 0) return;

        if (running != null) StopCoroutine(running);
        running = StartCoroutine(ShowRoutine());
    }

    IEnumerator ShowRoutine()
    {
        // Pilih acak, tapi jangan gambar yang sama dua kali berturut-turut
        int index = Random.Range(0, memes.Length);
        if (memes.Length > 1 && index == lastIndex)
        {
            index = (index + 1) % memes.Length;
        }
        lastIndex = index;

        image.sprite = memes[index];
        image.enabled = true;

        // Efek membesar sedikit saat muncul
        float t = 0f;
        while (t < popTime)
        {
            t += Time.deltaTime;
            float s = Mathf.Lerp(0.6f, 1f, t / popTime);
            transform.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        transform.localScale = Vector3.one;

        yield return new WaitForSeconds(showTime);

        image.enabled = false;
        running = null;
    }
}
