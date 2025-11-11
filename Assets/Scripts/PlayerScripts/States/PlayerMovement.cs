using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speedModifier;
    [SerializeField] private float offset = 0.25f;
    [SerializeField] private float yOffset = 0.33f;
    private GameObject hook;
    private float speed;
    private float screenWidth;
    private float screenHalfWidth;
    private SpriteRenderer spriteRenderer;
    private PlayerInput input;
    private InputAction playerMove;
    private float direction;
    public float Direction
    {
        get { return direction; }
        set { direction = value; }
    }
    
    void Start()
    {
        screenHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        screenWidth = screenHalfWidth * 2;
        hook = GameObject.Find("Hook");
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        input = GetComponent<PlayerInput>();
        direction = this.transform.position.x + offset;
        playerMove = input.PlayerMovement;
    }

    public void MovementLogic()
    {
        hook.GetComponent<BoxCollider2D>().enabled = false;
        speed = PlayerInput() * speedModifier;
        transform.Translate(speed * Time.deltaTime * Vector2.right, Space.Self);
        hook.transform.position = new Vector3(direction, this.transform.position.y - yOffset, 0f);
        if (speed < 0)
        {
            spriteRenderer.flipX = true;
            direction = this.transform.position.x - offset;
        }
        if (speed > 0)
        {
            spriteRenderer.flipX = false;
            direction = this.transform.position.x + offset;
        }
    }

    public float PlayerInput() => playerMove.ReadValue<float>();

    public float ClampedPosition() => Mathf.Clamp(transform.position.x,
                                                  -screenHalfWidth, screenHalfWidth);
}
