using UnityEngine;
using UnityEngine.UI;

public class Progress : MonoBehaviour
{
    public DataPositionSO data;
    private void OnEnable()
    {
        if (data.isStart)
        {
            GetComponent<Button>().interactable = true;
        }
    }
}
