using UnityEngine;
using UnityEngine.SceneManagement;

// Data antar-scene dan perpindahan scene (static, tidak perlu dipasang)
public static class GameManager
{
    public static float LastTime;
    public static int LastScore;
    public static string LastStatus = "-";

    public static int SelectedCar
    {
        get { return PlayerPrefs.GetInt("car", 0); }
        set { PlayerPrefs.SetInt("car", value); }
    }

    public static void Load(string scene)
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(scene);
    }
}
