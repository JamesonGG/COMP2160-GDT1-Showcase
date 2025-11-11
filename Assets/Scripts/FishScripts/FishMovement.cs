using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishMovement : MonoBehaviour
{
    private float speed;
    public float Speed
    {
        get { return speed; }
        set { speed = value; }
    }
    [SerializeField] private float minRange;
    [SerializeField] private float maxRange;
    [SerializeField] private float minYRange;
    [SerializeField] private float maxYRange;
    private float offset;
    private float baseY;
    private Vector3 directionY;
    private SpriteRenderer spriteRenderer;
    private float currentY;
    private Vector3 direction;
    private int boundaryLayer;
    private int hookLayer;
    private int playerLayer;
    private PlayerData player;
    private FishData fish;
    private GameObject hook;
    private PlayerCatch hookData;

    void Start() 
    {
        hook = GameObject.Find("Hook");
        currentY = transform.position.y;
        boundaryLayer = LayerMask.NameToLayer("Boundary");
        hookLayer = LayerMask.NameToLayer("Hook");
        playerLayer = LayerMask.NameToLayer("Player");
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        player = GameObject.Find("Player").GetComponent<PlayerData>();
        fish = GetComponent<FishData>();
        hookData = hook.GetComponent<PlayerCatch>();
        AssignVariables();
        directionY = Vector3.up;
    }

    void AssignVariables()
    {
        speed = Random.Range(minRange, maxRange);
        if (transform.position.x < 0)
        {
            direction = Vector3.right;
        }
        else
        {
            direction = Vector3.left;
            spriteRenderer.flipX = true;
        }
        baseY = transform.position.y;
        offset = Random.Range (minYRange, maxYRange);
    }

    void Update() 
    {
        transform.Translate(speed * Time.deltaTime * direction);
        transform.Translate(directionY * speed/1.5f * Time.deltaTime);
        if (transform.position.y <= (baseY + -offset))
        {
            directionY = Vector3.up;
        }
        if (transform.position.y >= (baseY + offset))
        {
            directionY = Vector3.down;
        }
    }

    void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision.gameObject.layer == boundaryLayer)
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.layer == hookLayer && hookData.Carry < hookData.CarryLimit)
        {
            hookData.Carry++;
            speed = 0;
            this.transform.SetParent(hook.transform);
            this.transform.position = hook.transform.position;
        }
        if (collision.gameObject.layer == playerLayer)
        {
            player.Score += fish.PointsMod();
            Destroy(gameObject);
        }
    }
}
