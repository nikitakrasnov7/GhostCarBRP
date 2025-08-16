using UnityEngine;

public class Finish : MonoBehaviour
{
    SceneController controller;
    public DataPositionSO data;
    private void Awake()
    {
        controller = FindAnyObjectByType<SceneController>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            controller.ExitFirstRace();
            data.isStart = true;
        }
    }
}
