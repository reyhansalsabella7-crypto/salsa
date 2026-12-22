using UnityEngine;

// Suara dibuat lewat kode, jadi tidak perlu file audio
public class AudioManager : MonoBehaviour
{
    [HideInInspector] public CarController car;
    AudioSource engine, brake;

    void Start()
    {
        engine = Create("engine", false, 0.25f);
        brake = Create("brake", true, 0f);
    }

    AudioSource Create(string id, bool noise, float volume)
    {
        float[] data = new float[44100];
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / 44100f;
            data[i] = noise ? Random.Range(-0.5f, 0.5f)
                : 0.5f * Mathf.Sin(2 * Mathf.PI * 60 * t) + 0.25f * Mathf.Sin(2 * Mathf.PI * 120 * t)
                  + 0.15f * Mathf.Sin(2 * Mathf.PI * 180 * t);
        }
        AudioClip clip = AudioClip.Create(id, data.Length, 1, 44100, false);
        clip.SetData(data, 0);
        AudioSource s = gameObject.AddComponent<AudioSource>();
        s.clip = clip; s.loop = true; s.volume = volume; s.Play();
        return s;
    }

    void Update()
    {
        if (!car) return;
        engine.pitch = 0.8f + car.SpeedKmh / car.maxSpeed * 2f;
        brake.volume = car.IsBraking ? 0.2f : 0f;
    }
}
