using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public GameObject panel;
    public RaceManager race;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) SetPause(!panel.activeSelf);
    }

    void SetPause(bool paused)
    {
        if (paused && race.IsFinished) return;
        panel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;
    }

    public void Pause() { SetPause(true); }
    public void Resume() { SetPause(false); }
    public void Restart() { GameManager.Load("GamePlay"); }
    public void MainMenu() { GameManager.Load("MainMenu"); }
}
