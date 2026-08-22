using Unity.Mathematics;
using Unity.VectorGraphics;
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
    [SerializeField] float _cameraSpeed;
    [SerializeField] GameObject _midPointObj;
    [SerializeField] GameObject _quarterPointObj;
    [SerializeField] GameObject _thirdQuartPointObj;
    int num;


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
        MoveCamera();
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

            _playerVelocity.y = math.sqrt(_jumpHeight * -2 * _gravity);
        }


        // Character in free fall, gravity
        if (!_charController.isGrounded)
        {
            _playerVelocity.y += _gravity * Time.deltaTime;

        }

        _playerVelocity = (MoveInput.x * transform.right * _playerSpeed) + (_playerVelocity.y * transform.up);
    }

    private void MoveCamera()
    {
        ////
        /// Camera movement notes from watching mario 1-1 for a minute
        /// Camera does not initially move until mario is about 40% across the screen from the left going right
        /// while mario's x velocity = 0, or is blocked by some object, or is negative the camera does not move
        /// otherwise the camera keeps mario about halfway through the screen x direction
        /// does not allow backtracking, this might be changed to fit our gameplay. need to find appropiate threshold for that
        /// could do a check for velocity.x being either - or + to indicate we are going backwards in the level that tells the camera which way to go.
        /// 
        float screenX = Screen.width;
        float screenY = Screen.height;
        // 10 because the camera's z position is -10
        Vector3 midPoint = _cam.ScreenToWorldPoint(new Vector3(screenX/2, screenY/10, 10));
        Vector3 quarterPoint = _cam.ScreenToWorldPoint(new Vector3(screenX / 4, screenY / 10, 10));
        Vector3 thirdQuarterPoint = _cam.ScreenToWorldPoint(new Vector3(screenX - screenX/4, screenY / 10, 10));
        //Vector3 playerScreenPosition = _cam.WorldToScreenPoint(this.transform.position);

        // if player is standing still
        if (_playerVelocity.x == 0)
        {
            // camera stays still if the player is standing still
            
            // checks if player is between the midpoint and 1/4 of the screen horizontally
            

            // if the player is going left we need to check how close to the edge of the camera view they are so that we can move the camera to the left
        }
        // checks if player is moving to the right
        if (_playerVelocity.x > 0)
        {
            // this part also needs work, the camera moves when player is not close to the middle of the screen. the threshold needs to be smaller
            if (this.transform.position.x > quarterPoint.x && this.transform.position.x <= midPoint.x)
            {
                Debug.Log("Should be within Threshold");
                _cam.transform.position += _playerSpeed * _cam.transform.right * Time.deltaTime;
            }
        }
        // checks if player is going left
        /*  This part needs work, camera does not move left
         */
        if( _playerVelocity.x < 0)
        {
            // should check to see if the player is not in between the midpoint (0) and the 3/4 point (4.44445) so that we can speed the camera up and move the player to the right
            // side of the screen
  
            if(this.transform.position.x > quarterPoint.x && this.transform.position.x <= midPoint.x)
            {
                Debug.Log("Player is in the first quadrant and moving left");
                _cam.transform.position += _playerSpeed * -1.5f * _cam.transform.right * Time.deltaTime;
            }
        }
        
        /*if(num < 1)
        {
            num++;
            Debug.Log("IM ABOUT TO INSTANTIATE UUGHGUHG");
            Instantiate(_midPointObj,midPoint, quaternion.identity);
            // this line needs work with positioning correctly look at line 79 to change the position
            Instantiate(_thirdQuartPointObj,thirdQuarterPoint, quaternion.identity);
            Instantiate(_quarterPointObj, quarterPoint, quaternion.identity);

            Debug.Log(midPoint.x);
            Debug.Log(quarterPoint.x);
            Debug.Log(thirdQuarterPoint.x);
        }*/


        //basic movement figured out, need to set camera speed depending on player velocity.
        //_cam.transform.position += _cameraSpeed * _cam.transform.right * Time.deltaTime;
    }
}
