using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public Checkpoint[] checkpoints; // berurutan
    public Checkpoint finish;
    public RaceManager race;
    int next;

    void Start()
    {
        foreach (Checkpoint c in checkpoints) c.SetColor(Color.red);
        race.ui.SetCheckpoint(0, checkpoints.Length);
    }

    public void Hit(Checkpoint c)
    {
        if (!race.IsRacing) return;
        if (c == finish)
        {
            if (next >= checkpoints.Length) race.FinishRace();
            else race.ui.ShowMessage("Lewati semua checkpoint dulu!");
        }
        else if (next < checkpoints.Length && c == checkpoints[next])
        {
            c.SetColor(Color.green);
            next++;
            race.ui.SetCheckpoint(next, checkpoints.Length);
            race.ui.ShowMessage("Checkpoint!");
        }
        else if (System.Array.IndexOf(checkpoints, c) > next) race.ui.ShowMessage("Urutan salah!");
    }
}
