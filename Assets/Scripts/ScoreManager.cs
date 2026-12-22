using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public float goldTime = 40f, silverTime = 55f;

    public int Calculate(float time, float averageSpeed)
    {
        return Mathf.Max(0, Mathf.RoundToInt(10000f - time * 100f)) + Mathf.RoundToInt(averageSpeed * 20f);
    }

    public string Status(float time)
    {
        if (time <= goldTime) return "MENANG - EMAS";
        if (time <= silverTime) return "MENANG - PERAK";
        return "MENANG - PERUNGGU";
    }
}
