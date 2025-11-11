using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterFall : MonoBehaviour
{
    private int floorLayer;
    private bool hasLanded;
    public bool HasLanded
    {
        get { return hasLanded; }
        set { hasLanded = value; }
    }
    [SerializeField] private float speed = 1.5f;

    void Start()
    {
        hasLanded = false;
        floorLayer = LayerMask.NameToLayer("Floor");
    }

    public void FallLogic() => transform.Translate(speed * Time.deltaTime * Vector3.down);

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == floorLayer)
        {
            hasLanded = true;
        }
    }
}
