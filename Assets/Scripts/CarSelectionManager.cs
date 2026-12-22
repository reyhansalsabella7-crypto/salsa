using UnityEngine;
using TMPro;

public class CarSelectionManager : MonoBehaviour
{
    public GameObject[] carPrefabs;
    public Transform previewPoint;
    public TMP_Text statText;
    int index;
    GameObject preview;

    void Start() { index = Mathf.Clamp(GameManager.SelectedCar, 0, carPrefabs.Length - 1); Show(); }
    void Update() { previewPoint.Rotate(0f, 30f * Time.deltaTime, 0f); }

    public void Next() { index = (index + 1) % carPrefabs.Length; Show(); }
    public void Previous() { index = (index + carPrefabs.Length - 1) % carPrefabs.Length; Show(); }
    public void Select() { GameManager.SelectedCar = index; GameManager.Load("MainMenu"); }

    void Show()
    {
        if (preview) Destroy(preview);
        preview = Instantiate(carPrefabs[index], previewPoint);
        preview.GetComponent<Rigidbody>().isKinematic = true;
        CarController c = preview.GetComponent<CarController>();
        c.enabled = false;
        statText.text = c.carName + "\nKecepatan: " + c.maxSpeed + " km/jam\nAkselerasi: "
            + c.motorTorque + "\nHandling: " + c.steerAngle + " / grip " + c.grip;
    }
}
