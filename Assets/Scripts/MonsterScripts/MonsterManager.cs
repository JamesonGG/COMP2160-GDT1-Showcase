using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MonsterMovement))]
[RequireComponent(typeof(MonsterWatch))]
[RequireComponent(typeof(MonsterStrike))]
[RequireComponent(typeof(MonsterFall))]
public class MonsterManager : MonoBehaviour
{
    private GameObject player;
    private MonsterMovement movementState;
    private MonsterWatch watchState;
    private MonsterStrike strikeState;
    private MonsterFall fallState;
    private enum MonsterState
    {
        movementState,
        watchState,
        strikeState,
        fallState
    }
    private MonsterState monsterState;
    private bool playerSeen;
    public bool PlayerSeen
    {
        get { return playerSeen; }
        set { playerSeen = value; }
    }
    [SerializeField] private Vector2 offset;
    public Vector2 Offset
    {
        get { return offset; }
        set { offset = value; }
    }
    private Vector3 playerPos;
    public Vector3 PlayerPos
    {
        get { return playerPos; }
        set { playerPos = value; }
    }

    void Start()
    {
        player = GameObject.Find("Player");
        movementState = GetComponent<MonsterMovement>();
        watchState = GetComponent<MonsterWatch>();
        strikeState = GetComponent<MonsterStrike>();
        fallState = GetComponent<MonsterFall>();

        monsterState = MonsterState.movementState;
        playerSeen = false;
    }

    void Update()
    {
        StateManager();
    }

    void MonsterVision()
    {
        Vector2 startPosition = (Vector2)transform.position + offset;
        Vector2 direction = Vector2.up;
        float distance = 10f;
        LayerMask layerMask = ~(1 << 6) & ~(1 << 8);
        RaycastHit2D hit = Physics2D.Raycast(startPosition, direction, distance, layerMask);
        if (hit.collider != null &&
            LayerMask.LayerToName(hit.collider.gameObject.layer) == "Player")
        {
            Debug.DrawRay(startPosition, direction * distance, Color.red);
            playerSeen = true;
        }  
        else{
            Debug.DrawRay(startPosition, direction * distance, Color.blue);
            playerSeen = false;
        }
    }

    void ResetRotation() => transform.rotation = Quaternion.identity;

    float ResetPosition() => transform.position.y;

    void StateManager() 
    {
        switch (monsterState)
        {
            case MonsterState.movementState:
                fallState.HasLanded = false;
                transform.position = new Vector3(transform.position.x,
                                                 ResetPosition(),
                                                 transform.position.z);
                movementState.MovementLogic();
                watchState.ResetColor();
                MonsterVision();
                if (playerSeen)
                {  
                    monsterState = MonsterState.watchState;    
                }
               break;

            case MonsterState.watchState:
                watchState.WatchLogic();
                if (!playerSeen)
                {
                    monsterState = MonsterState.movementState;
                    ResetRotation();
                }
                if (watchState.Timer() <= 0f)
                {
                    playerPos = player.transform.position;
                    monsterState = MonsterState.strikeState;
                }
                break;

            case MonsterState.strikeState:
                watchState.ResetTimer();
                strikeState.StrikeLogic();
                if (strikeState.HasStruck)
                {
                    monsterState = MonsterState.fallState;
                }
                break;

            case MonsterState.fallState:
                strikeState.HasStruck = false;
                ResetRotation();
                watchState.ResetColor();
                fallState.FallLogic();
                if (fallState.HasLanded)
                {
                    monsterState = MonsterState.movementState;
                }
                break;
        }
    }
}
