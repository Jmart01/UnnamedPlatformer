using Unity.Mathematics;
using UnityEngine;

public class MovementComponent : MonoBehaviour
{
    CharacterController _charController;
    Vector2 _moveInput;
    Vector3 _playerVelocity;
    float _gravity = -9.81f;
    Camera _cam;

    [SerializeField] float _playerSpeed;
    [SerializeField] float _jumpHeight;



    private void Start()
    {
        _charController = GetComponent<CharacterController>();
        _cam = Camera.main;
    }
    public Vector2 MoveInput
    {
        get { return _moveInput; } set { _moveInput = value; }
    }

    private void Update()
    {
        CalculateVelocity();
        _charController.Move(_playerVelocity *  Time.deltaTime);
    }

    private void CalculateVelocity()
    {

        // just to keep grounded stable
        if (_charController.isGrounded && MoveInput.y <= 0) 
        {
            _playerVelocity.y = -2f;
        }
        // character wants to jump from ground
        if (_charController.isGrounded && _moveInput.y > 0) 
        {
            Debug.Log("IS GETTING INSIDE THE JUMP PART");
            _playerVelocity.y = math.sqrt(_jumpHeight * -2 * _gravity);
        }


        // Character in free fall, gravity
        if (!_charController.isGrounded)
        {
            _playerVelocity.y += _gravity * Time.deltaTime;
            Debug.Log("NOT GROUNDED");
        }

        _playerVelocity = (MoveInput.x * transform.right * _playerSpeed) + (_playerVelocity.y * transform.up);
    }
}
