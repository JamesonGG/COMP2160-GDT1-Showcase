using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private PlayerActions actions;
    private InputAction dropHook;
    public InputAction DropHook
    {
        get { return dropHook; }
        set { dropHook = value; }
    }
    private InputAction playerMovement;
    public InputAction PlayerMovement 
    {
        get { return playerMovement; }
        set { playerMovement = value; }
    }
    void Awake()
    {
        actions = new PlayerActions();
        dropHook = actions.Actions.dropHook;
        playerMovement = actions.Actions.playerMove;
    }

    void OnEnable()
    {
        dropHook.Enable();
        playerMovement.Enable();
    }

    void OnDisable()
    {
        dropHook.Disable();
        playerMovement.Disable();
    }
}
