using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerManager : MonoBehaviour
{
    private PlayerMovement movementState;
    private PlayerDropHook dropState;
    private PlayerCatch catchState;
    private PlayerInput input;
    private enum PlayerState
    {
        movementState,
        dropState,
        catchState
    }
    private PlayerState playerState;
    private PlayerData playerData;
    private bool hook;
    private InputAction dropHook;
    private LineRenderer lineRenderer;
    private GameObject hookObj;
    private GameObject anchor;
    [SerializeField] private float deathSpeed;
    [SerializeField] private float deathRotSpeed;
    [SerializeField] private float offset;

    void Awake() {
        input = GetComponent<PlayerInput>();
        movementState = GetComponent<PlayerMovement>();
        dropState = GetComponentInChildren<PlayerDropHook>();
        catchState = GetComponentInChildren<PlayerCatch>();
    }

    void Start()
    {
        this.GetComponent<BoxCollider2D>().enabled = true;
        playerState = PlayerState.movementState;
        dropHook = input.DropHook;
        dropState.Caught = false;
        Vector3 desiredLocalPosition = transform.InverseTransformPoint(
                                       new Vector3(movementState.Direction, 0f, 0));
        hookObj = GameObject.Find("Hook");
        hookObj.GetComponentInChildren<SpriteRenderer>().enabled = false;
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = false;
        lineRenderer.SetPosition(0, desiredLocalPosition);
        lineRenderer.SetPosition(1, transform.InverseTransformPoint(hookObj.transform.position));
        playerData = GetComponent<PlayerData>();
        anchor = GameObject.Find("Anchor");
        catchState.Returned = false;
        hook = false;
    }

    void Update()
    {
        Vector3 desiredLocalPosition = transform.InverseTransformPoint(
                                       new Vector3(movementState.Direction, 0, 0));
        desiredLocalPosition.y = -offset;
        lineRenderer.SetPosition(0, desiredLocalPosition);
        StateManager();
    }

    void LateUpdate()
    {
        new Vector3(movementState.ClampedPosition(), transform.position.y,
                                     transform.position.z);
    }

    public void OnDrop()
    {
        if (dropHook.ReadValue<float>() > 0)
        {
            hook = true;
        }
    }

    private void StateManager()
    {
        if (playerData.PlayerHealth > 0)
        {
            switch(playerState)
            {
                case PlayerState.movementState:
                    lineRenderer.enabled = false;
                    catchState.Returned = false;
                    movementState.MovementLogic();
                    OnDrop();
                    if (hook)
                    {
                        playerState = PlayerState.dropState;
                    }
                    break;

                case PlayerState.dropState:
                    lineRenderer.enabled = true;
                    hook = false;
                    dropState.DropLogic();
                    lineRenderer.SetPosition(1, transform.InverseTransformPoint(
                                                hookObj.transform.position));
                    if (dropState.Caught)
                    {
                        playerState = PlayerState.catchState;
                    }
                    break;

                case PlayerState.catchState:
                    dropState.Caught = false;
                    lineRenderer.SetPosition(1, transform.InverseTransformPoint(
                                                hookObj.transform.position));
                    catchState.CatchLogic();
                    if (catchState.Returned)
                    {
                        playerState = PlayerState.movementState;
                    }
                    break;
            }
        }
        else
        {
            OnPlayerDeath();
        }    
    }

    private void OnPlayerDeath()
    {
        hookObj.GetComponent<BoxCollider2D>().enabled = false;
        hookObj.GetComponentInChildren<SpriteRenderer>().enabled = false;
        GetComponent<BoxCollider2D>().enabled = false;
        lineRenderer.enabled = false;
        DeathAnimation();
    }

    void DeathAnimation()
    {
        transform.Rotate(Vector3.forward, deathRotSpeed * Time.deltaTime);
        transform.Translate(deathSpeed * Time.deltaTime * Vector3.down, Space.World);
    }
}