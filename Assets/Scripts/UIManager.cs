using UnityEngine;
using TMPro;

// Dipakai di semua scene; field yang tidak dipakai boleh kosong
public class UIManager : MonoBehaviour
{
    public TMP_Text timeText, speedText, checkpointText, messageText, resultText, volumeText;
    public GameObject startButton, settingsPanel;

    void Start()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("volume", 0.8f);
        UpdateVolume();
        if (resultText)
            resultText.text = GameManager.LastStatus + "\nWaktu: " + RaceTimer.Format(GameManager.LastTime)
                + "\nSkor: " + GameManager.LastScore;
    }

    public void SetHud(float time, float speed)
    {
        timeText.text = RaceTimer.Format(time);
        speedText.text = Mathf.RoundToInt(speed) + " km/jam";
    }
    public void SetCheckpoint(int n, int total) { checkpointText.text = "Checkpoint " + n + "/" + total; }
    public void HideStartButton() { startButton.SetActive(false); }
    public void ShowMessage(string m)
    {
        messageText.text = m;
        CancelInvoke(nameof(ClearMessage));
        Invoke(nameof(ClearMessage), 2f);
    }
    void ClearMessage() { messageText.text = ""; }

    public void Play() { GameManager.Load("GamePlay"); }
    public void SelectCar() { GameManager.Load("CarSelection"); }
    public void MainMenu() { GameManager.Load("MainMenu"); }
    public void ToggleSettings() { settingsPanel.SetActive(!settingsPanel.activeSelf); }
    public void VolumeUp() { ChangeVolume(0.1f); }
    public void VolumeDown() { ChangeVolume(-0.1f); }
    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void ChangeVolume(float d)
    {
        AudioListener.volume = Mathf.Clamp01(AudioListener.volume + d);
        PlayerPrefs.SetFloat("volume", AudioListener.volume);
        UpdateVolume();
    }
    void UpdateVolume()
    {
        if (volumeText) volumeText.text = "Volume: " + Mathf.RoundToInt(AudioListener.volume * 100) + "%";
    }
}
