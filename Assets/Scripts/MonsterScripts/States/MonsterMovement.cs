using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float offset;
    private float screenWidth;
    private bool movingRight = true;
    
    void Start()
    {
        float screenHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        screenWidth = screenHalfWidth * 2;
    }

    public void MovementLogic()
    {
        float direction = movingRight ? 1f : -1f;
        transform.Translate(direction * speed * Time.deltaTime * Vector3.right);

        if (movingRight && transform.position.x + offset >= screenWidth / 2)
        {
            movingRight = false;
        }
        else if (!movingRight && transform.position.x - offset <= -screenWidth / 2)
        {
            movingRight = true;
        }
    }
}
