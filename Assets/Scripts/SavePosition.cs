using System.Collections.Generic;
using UnityEngine;

public class SavePosition : MonoBehaviour
{
    public Transform CarPlayer;
    public Transform CarGhost;

    public DataPositionSO DataPosition;


    int i = 0;


    public void ClearData()
    {
        DataPosition.PlayerPosition.Clear();
        DataPosition.PlayerRotation.Clear();
    }

    private void OnEnable()
    {
        if (!DataPosition.isStart)
        {
            ClearData();
        }
        else if (DataPosition.isStart)
        {
            CarGhost.gameObject.SetActive(true);

        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!DataPosition.isStart)
        {

            DataPosition.PlayerPosition.Add(CarPlayer.position);
            DataPosition.PlayerRotation.Add(CarPlayer.rotation);
        }
        else if (DataPosition.isStart)
        {
            if (i <= DataPosition.PlayerPosition.Count)
            {
                CarGhost.position = DataPosition.PlayerPosition[i];
                CarGhost.rotation = DataPosition.PlayerRotation[i];
                i++;
            }
        }
    }



}
