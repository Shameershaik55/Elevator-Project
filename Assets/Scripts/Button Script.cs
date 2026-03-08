using UnityEngine;

public class FloorButton : MonoBehaviour
{
    public int floorNumber;

    public void PressButton()
    {
        ElevatorManager.instance.CallElevator(floorNumber);
    }
}