using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterStrike : MonoBehaviour
{
    private PlayerData player;
    private bool hasStruck;
    public bool HasStruck
    {
        get { return hasStruck; }
        set { hasStruck = value; }
    }
    private MonsterManager manager;
    private Vector3 targetPosition;
    [SerializeField] private float travelSpeed = 4f;
    private int obstacleLayer;
    private int playerLayer;
    private int surfaceLayer;

    void Start()
    {
        player = GameObject.Find("Player").GetComponent<PlayerData>();
        manager = GetComponent<MonsterManager>();
        hasStruck = false;
        AssignLayerMasks();
    }

    public void AssignLayerMasks()
    {
        obstacleLayer = LayerMask.NameToLayer("Obstacle");
        playerLayer = LayerMask.NameToLayer("Player");
        surfaceLayer = LayerMask.NameToLayer("Surface");
    }

    public void StrikeLogic()
    {
        if (!hasStruck)
        {
            targetPosition = manager.PlayerPos;
            Vector3 direction = (targetPosition - transform.position).normalized;
            Vector3 newPosition = Vector3.MoveTowards(transform.position, targetPosition,
                                                      travelSpeed * Time.deltaTime);
            transform.position = newPosition;
            direction.z = 0;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == surfaceLayer)
        {
            hasStruck = true;
        }
        if (collision.gameObject.layer == playerLayer)
        {
            hasStruck = true;
            DoDamage();
        }
    }

    float DoDamage() => player.PlayerHealth--;
}
