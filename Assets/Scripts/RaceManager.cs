using UnityEngine;

public class RaceManager : MonoBehaviour
{
    public GameObject[] carPrefabs;
    public Transform spawnPoint;
    public CameraFollow cameraFollow;
    public RaceTimer timer;
    public ScoreManager score;
    public UIManager ui;
    public AudioManager sound;

    CarController car;
    float speedSum, speedTime;
    public bool IsRacing { get; private set; }
    public bool IsFinished { get; private set; }

    void Start()
    {
        int i = Mathf.Clamp(GameManager.SelectedCar, 0, carPrefabs.Length - 1);
        car = Instantiate(carPrefabs[i], spawnPoint.position, spawnPoint.rotation).GetComponent<CarController>();
        cameraFollow.target = car.transform;
        sound.car = car;
    }

    public void StartRace()
    {
        if (IsRacing || IsFinished) return;
        IsRacing = true;
        car.canDrive = true;
        timer.StartTimer();
        ui.HideStartButton();
    }

    void Update()
    {
        if (!car) return;
        if (IsRacing) { speedSum += car.SpeedKmh * Time.deltaTime; speedTime += Time.deltaTime; }
        ui.SetHud(timer.Elapsed, car.SpeedKmh);
    }

    public void FinishRace()
    {
        IsRacing = false;
        IsFinished = true;
        car.canDrive = false;
        timer.StopTimer();
        GameManager.LastTime = timer.Elapsed;
        GameManager.LastScore = score.Calculate(timer.Elapsed, speedSum / Mathf.Max(0.01f, speedTime));
        GameManager.LastStatus = score.Status(timer.Elapsed);
        ui.ShowMessage("FINISH!");
        Invoke(nameof(ShowResult), 2f);
    }

    void ShowResult() { GameManager.Load("Result"); }
}
