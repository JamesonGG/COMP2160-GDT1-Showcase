using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCatch : MonoBehaviour
{
    private bool returned;
    public bool Returned
    {
        get { return returned; }
        set { returned = value; }
    }
    private int carry;
    public int Carry
    {
        get { return carry; }
        set { carry = value; }
    }
    [SerializeField] private int carryLimit;
    public int CarryLimit
    {
        get { return carryLimit; }
        set { carryLimit = value; }
    }
    private GameObject hook;
    private SpriteRenderer spriteRenderer;
    private int playerLayer;
    [SerializeField] private float returnSpeed;
    private PlayerDropHook hookDropScript;
    private bool isCatching;

    void Start()
    {
        returned = false;
        hook = GameObject.Find("Hook");
        spriteRenderer = GameObject.Find("Hook").GetComponentInChildren<SpriteRenderer>();
        hookDropScript = GetComponent<PlayerDropHook>();
        playerLayer = LayerMask.NameToLayer("Player");
        isCatching = false;
    }

    public void CatchLogic()
    {
        GetComponent<BoxCollider2D>().enabled = true;
        transform.Translate(returnSpeed * Time.deltaTime * Vector3.up);
        isCatching = true;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == playerLayer && isCatching)
        {
            returned = true;
            isCatching = false;
            spriteRenderer.enabled = false;
            hook.transform.position = hookDropScript.ResetHookPosition();
            carry = 0;
        }
    }
}
