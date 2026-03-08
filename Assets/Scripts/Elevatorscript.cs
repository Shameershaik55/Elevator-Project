using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ElevatorController : MonoBehaviour
{
    public int currentFloor = 0;
    public float speed = 2f;

    // Y positions of floors (Ground, 1, 2, 3)
    public float[] floorY = { -3.9f, -1.5f, 1.0f, 3.5f };

    // Sound for elevator movement
    public AudioSource liftSound;

    // Floor display text
    
public TextMeshProUGUI floorText;
    private Queue<int> requestQueue = new Queue<int>();
    private bool isMoving = false;

    void Start()
    {
        UpdateFloorDisplay();
    }

    void Update()
    {
        if (!isMoving && requestQueue.Count > 0)
        {
            int nextFloor = requestQueue.Dequeue();
            StartCoroutine(MoveToFloor(nextFloor));
        }
    }

    public void AddRequest(int floor)
    {
        requestQueue.Enqueue(floor);
    }

    IEnumerator MoveToFloor(int floor)
    {
        isMoving = true;

        // Start elevator sound
        if (liftSound != null && !liftSound.isPlaying)
        {
            liftSound.Play();
        }

        Vector3 target = new Vector3(
            transform.position.x,
            floorY[floor],
            transform.position.z
        );

        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                speed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = target;
        currentFloor = floor;

        // Stop elevator sound
        if (liftSound != null && liftSound.isPlaying)
        {
            liftSound.Stop();
        }

        UpdateFloorDisplay();

        isMoving = false;
    }

    void UpdateFloorDisplay()
    {
        if (floorText == null) return;

        if (currentFloor == 0)
            floorText.text = "G";
        else
            floorText.text = currentFloor.ToString();
    }

    public bool IsIdle()
    {
        return !isMoving;
    }
}