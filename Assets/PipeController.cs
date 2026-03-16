using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeController : MonoBehaviour
{
    [Header("Open / Close Control")]
    public float openDistance = 2f;       // How far the pipes move apart when open
    public float openSpeed = 2f;          // How fast they open/close
    public float minToggleTime = 1f;      // Minimum time before switching state
    public float maxToggleTime = 3f;      // Maximum time before switching state
    [Header("Pipe References")]
    public Transform topPipe;
    public Transform bottomPipe;
    private Vector3 openTopPos;
    private Vector3 openBottomPos;
    private Vector3 closedTopPos;
    private Vector3 closedBottomPos;
    private bool isOpen = false;
    private float timer = 0f;
    private float nextToggleTime;
    public bool canMove = false; //randomly decide if this pipe can move or not
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 30% chance pipe is allowed to move (change value as you want)
        canMove = Random.value < 0.3f;

        // Save the OPEN positions from prefab
        openTopPos = topPipe.localPosition;
        openBottomPos = bottomPipe.localPosition;
        // Compute CLOSED positions
        closedTopPos = openTopPos - Vector3.up * openDistance;
        closedBottomPos = openBottomPos - Vector3.down * openDistance;

        if (canMove)
        {
            // Immediately close it at start
            topPipe.localPosition = closedTopPos;
            bottomPipe.localPosition = closedBottomPos;
            isOpen = false;
            // Pick first toggle time
            nextToggleTime = Random.Range(minToggleTime, maxToggleTime);
        }
        else
        {
            // Never move — leave the pipes open as in prefab
            isOpen = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!canMove) return; // static pipe — do nothing
        timer += Time.deltaTime;
        if (timer > nextToggleTime)
        {
            isOpen = !isOpen;
            timer = 0;
            nextToggleTime = Random.Range(minToggleTime, maxToggleTime);
        }
        // Pick target positions based on open/closed state
        Vector3 topTarget = isOpen ? openTopPos : closedTopPos;
        Vector3 bottomTarget = isOpen ? openBottomPos : closedBottomPos;
        // Smooth movement
        topPipe.localPosition = Vector3.Lerp(topPipe.localPosition, topTarget, Time.deltaTime * openSpeed);
        bottomPipe.localPosition = Vector3.Lerp(bottomPipe.localPosition, bottomTarget, Time.deltaTime * openSpeed);
    }
}
