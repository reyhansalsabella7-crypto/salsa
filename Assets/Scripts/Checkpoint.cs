using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public CheckpointManager manager;
    public Renderer[] markers;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<CarController>()) manager.Hit(this);
    }

    public void SetColor(Color c)
    {
        foreach (Renderer r in markers) r.material.color = c;
    }
}
