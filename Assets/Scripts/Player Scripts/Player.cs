using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    PlayerInputs _inputs;
    MovementComponent _movementComp;

     
    [Header("Player Stats")]

    [SerializeField] float currenthealth;
    [SerializeField] float MaxHealth;

    

    

    private void Awake()
    {
        _inputs = new PlayerInputs();
    }

    private void OnEnable()
    {
        _inputs.Enable();
    }

    private void OnDisable()
    {
        _inputs.Disable();
    }
    void Start()
    {
        _inputs.Gameplay.Move.performed += MoveInputUpdated;
        _inputs.Gameplay.Move.canceled += MoveInputUpdated;
        _inputs.Gameplay.Sprint.performed += Sprint;
        _inputs.Gameplay.Sprint.canceled += Sprint;
        //_inputs.Gameplay.Shoot.performed += Shoot;
        //_inputs.Gameplay.Aim.performed += CursorMovement;
        _movementComp = GetComponent<MovementComponent>();
    }

    private void Sprint(InputAction.CallbackContext ctx)
    {
        
    }

    private void MoveInputUpdated(InputAction.CallbackContext ctx)
    {
        _movementComp.MoveInput = ctx.ReadValue<Vector2>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    ////
    /// Camera movement notes from watching mario 1-1 for a minute
    /// Camera does not initially move until mario is about 40% across the screen from the left going right
    /// while mario's x velocity = 0, or is blocked by some object, or is negative the camera does not move
    /// otherwise the camera keeps mario about halfway through the screen x direction
    /// does not allow backtracking, this might be changed to fit our gameplay. need to find appropiate threshold for that
    /// could do a check for velocity.x being either - or + to indicate we are going backwards in the level that tells the camera which way to go.


}
