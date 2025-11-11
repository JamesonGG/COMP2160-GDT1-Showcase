using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDropHook : MonoBehaviour
{
    [SerializeField] private float dropSpeed;
    private GameObject player;
    private GameObject hook;
    public GameObject Hook
    {
        get { return hook; }
        set { hook = value; }
    }
    private SpriteRenderer spriteRenderer;
    private bool caught;
    public bool Caught
    {
        get { return caught; }
        set { caught = value; }
    }
    private int floorLayer;
    private int obstacleLayer;
    private int monsterLayer;
    private int pickupLayer;

    void Start()
    {
        caught = false;
        player = GameObject.Find("Player");
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        AssignLayers();
    }

    void AssignLayers()
    {
        floorLayer = LayerMask.NameToLayer("Floor");
        obstacleLayer = LayerMask.NameToLayer("Obstacle");
        monsterLayer = LayerMask.NameToLayer("Monster");
        pickupLayer = LayerMask.NameToLayer("Pickup");
    }

    public void DropLogic()
    {
        GetComponent<BoxCollider2D>().enabled = true;
        spriteRenderer.enabled = true;
        transform.Translate(dropSpeed * Time.deltaTime * Vector3.down);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == floorLayer ||
            collision.gameObject.layer == obstacleLayer ||
            collision.gameObject.layer == monsterLayer ||
            collision.gameObject.layer == pickupLayer)
        {
            caught = true;
        }
    }

    public Vector3 ResetHookPosition()
    {
        Vector3 position = transform.position;
        return position;
    }
}
