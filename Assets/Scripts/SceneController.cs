using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public DataPositionSO data;

    
    public void StartGame()
    {
        SceneManager.LoadScene("City Map");
        data.isStart = false;
    }

    public void ExitFirstRace()
    {
        SceneManager.LoadScene("Start Menu");
    }
    public void GhostRace()
    {
        SceneManager.LoadScene("City Map");
        data.isStart = true;
    }
}
