using UnityEngine;

public class ElevatorManager : MonoBehaviour
{
    public static ElevatorManager instance;

    public ElevatorController[] elevators;

    void Awake()
    {
        instance = this;
    }

    public void CallElevator(int floor)
    {
        ElevatorController nearestElevator = FindNearestElevator(floor);
        nearestElevator.AddRequest(floor);
    }

    ElevatorController FindNearestElevator(int floor)
    {
        ElevatorController bestElevator = elevators[0];
        int shortestDistance = Mathf.Abs(elevators[0].currentFloor - floor);

        foreach (ElevatorController elevator in elevators)
        {
            int distance = Mathf.Abs(elevator.currentFloor - floor);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                bestElevator = elevator;
            }
        }

        return bestElevator;
    }
}