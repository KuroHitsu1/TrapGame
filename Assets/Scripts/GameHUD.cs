using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Timer, hitungan mati, dan layar clear.
// Pasang di GameObject kosong bernama "GameHUD", lalu isi semua kolom di Inspector.
public class GameHUD : MonoBehaviour
{
    [Header("Teks di layar")]
    public TMP_Text timerText;
    public TMP_Text deathText;

    [Header("Layar clear (akan dimatikan otomatis saat mulai)")]
    public GameObject clearPanel;
    public TMP_Text clearText;

    float elapsed;
    bool finished;

    void Start()
    {
        if (clearPanel != null) clearPanel.SetActive(false);
    }

    void Update()
    {
        if (finished) return;

        elapsed += Time.deltaTime;
        int min = (int)(elapsed / 60f);
        int sec = (int)(elapsed % 60f);

        timerText.text = $"{min:00}:{sec:00}";
        deathText.text = "Death: " + RespawnManager.Instance.deathCount;
    }

    public void Finish()
    {
        if (finished) return;
        finished = true;
        if (GameAudio.Instance != null) GameAudio.Instance.PlayClear();

        clearPanel.SetActive(true);
        clearText.text = $"CLEAR!\nTime {timerText.text}\nDeath {RespawnManager.Instance.deathCount}x";

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   
    #else
        Application.Quit();                                 
    #endif
    }
    public void BackToTitle()
    {
        SceneManager.LoadScene("Title");
    }
}
