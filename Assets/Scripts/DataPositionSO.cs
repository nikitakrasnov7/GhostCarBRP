using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data", fileName = "Positions")]
public class DataPositionSO : ScriptableObject
{
    public List<Vector3> PlayerPosition = new List<Vector3>();
    public List<Quaternion> PlayerRotation = new List<Quaternion>();
    public bool isStart;
}
