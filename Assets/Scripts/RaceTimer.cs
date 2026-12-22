using UnityEngine;

public class RaceTimer : MonoBehaviour
{
    public float Elapsed { get; private set; }
    bool running;

    public void StartTimer() { Elapsed = 0f; running = true; }
    public void StopTimer() { running = false; }
    void Update() { if (running) Elapsed += Time.deltaTime; }

    public static string Format(float t)
    {
        int cs = Mathf.FloorToInt(t * 100f);
        return string.Format("{0:00}:{1:00}.{2:00}", cs / 6000, cs / 100 % 60, cs % 100);
    }
}
