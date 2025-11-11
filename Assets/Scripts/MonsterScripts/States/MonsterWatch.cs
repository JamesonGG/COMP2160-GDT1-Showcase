using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterWatch : MonoBehaviour
{
    private GameObject targetObject;
    private SpriteRenderer spriteRenderer;
    private readonly GameObject playerTarget;
    private MonsterManager monsterManager;
    [SerializeField] private float watchTimer = 3f;
    private float timeRemaining;
    Vector2 offset;
    
    void Start()
    {
        targetObject = GameObject.Find("Player");
        timeRemaining = watchTimer;
        monsterManager = GetComponent<MonsterManager>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        offset = monsterManager.Offset;
    }

    public void WatchLogic()
    {
        spriteRenderer.color = Color.red;
        Timer();
        Rotation();
    }

    void Rotation()
    {
        Vector2 direction = targetObject.transform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
        Vector2 startPosition = (Vector2)transform.position + offset;
        LayerMask layerMask = ~(1 << 6) & ~(1 << 8);
        RaycastHit2D hit = Physics2D.Raycast(startPosition, direction, Mathf.Infinity, layerMask);
        if (hit.collider != null &&
            LayerMask.LayerToName(hit.collider.gameObject.layer) == "Player")
        {
            monsterManager.PlayerSeen = true;
        }  
        else{
            monsterManager.PlayerSeen = false;
            ResetTimer();
        }
    }

    public void ResetColor() => spriteRenderer.color = Color.white;

    public float ResetTimer() => timeRemaining = watchTimer;

    public float Timer() => timeRemaining -= Time.deltaTime;
}
