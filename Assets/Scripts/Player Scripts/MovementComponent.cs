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
        /* Mario Jump Mechs
        ////
        /// Camera movement notes from watching mario 1-1 for a minute
        /// Camera does not initially move until mario is about 40% across the screen from the left going right
        /// while mario's x velocity = 0, or is blocked by some object, or is negative the camera does not move
        /// otherwise the camera keeps mario about halfway through the screen x direction
        /// does not allow backtracking, this might be changed to fit our gameplay. need to find appropiate threshold for that
        /// could do a check for velocity.x being either - or + to indicate we are going backwards in the level that tells the camera which way to go.
        /// 
        */
        float screenX = Screen.width;
        float screenY = Screen.height;
        // 10 because the camera's z position is -10
        float camZOffset = math.abs(_cam.transform.position.z);
        Vector3 midPoint = _cam.ScreenToWorldPoint(new Vector3(screenX/2, screenY/10, camZOffset));
        Vector3 quarterPoint = _cam.ScreenToWorldPoint(new Vector3(screenX / 4, screenY / 10, camZOffset));
        Vector3 thirdQuarterPoint = _cam.ScreenToWorldPoint(new Vector3(screenX - screenX/4, screenY / 10, camZOffset));


        // if player is standing still
        /* should be unneeded
        if (_playerVelocity.x == 0)
        {
            // camera stays still if the player is standing still
            
            // checks if player is between the midpoint and 1/4 of the screen horizontally
            

            // if the player is going left we need to check how close to the edge of the camera view they are so that we can move the camera to the left
        }
        */

        // checks if player is moving to the right and if total distance from midpoint is smaller than .5f just so that the camera doesnt move with them being too far from center
        if (_playerVelocity.x > 0 && (midPoint.x - this.transform.position.x) <= math.abs(.5f))
        {
            // this should check to see if player is on the right hand side of the screen
            if (this.transform.position.x > quarterPoint.x && this.transform.position.x <= midPoint.x)
            {

                _cam.transform.position += _playerSpeed * _cam.transform.right * Time.deltaTime;
            }
            // this checks to see if the player is on the right hand side of the screen
            if (this.transform.position.x > midPoint.x && this.transform.position.x < thirdQuarterPoint.x)
            {
                _cam.transform.position += _playerSpeed * 2 * _cam.transform.right * Time.deltaTime;
            }
        }
        // checks if player is going left

        if( _playerVelocity.x < 0 && (midPoint.x - this.transform.position.x) <= math.abs(.5f))
        {
            Debug.Log("GETS IN HERE AT THE VERY LEAST");
            /*if((midPoint.x - this.transform.position.x) <= math.abs(.5f))
            {
                Debug.Log("GOES LEFT AND DISTANCE IS SMALLER THAN MICHAELS DICK");
            }*/
            /*To do list completed
            // ~~should check to see if the player is not in between the midpoint (0) and the 3/4 point (4.44445) so that we can speed the camera up and move the player to the right
            // side of the screen~~
            // ~~this moves the camera to the left just fine but the player is still on the right hand side~~.
            */

            /// Also need to add a check for if the player is holding the input but their postion is not changing because if the player runs into something then them holding the
            /// input would still move the camera but not the player, leaving the player behind. for both sides
            if(this.transform.position.x > quarterPoint.x && this.transform.position.x <= midPoint.x)
            {
                Debug.Log("Increasing the speed to move player to left side");
                _cam.transform.position += -_playerSpeed * 2 * _cam.transform.right * Time.deltaTime;
            }
            if(this.transform.position.x > midPoint.x && this.transform.position.x < thirdQuarterPoint.x)
            {
                Debug.Log("Player is on the left side, going back to regular speed");
                _cam.transform.position += -_playerSpeed * _cam.transform.right * Time.deltaTime;
            }
        }
        else if (_playerVelocity.x != 0 )
        {
            Debug.Log($"player velocity.x: {_playerVelocity.x}, distance from midpoint: {math.abs(midPoint.x - this.transform.position.x)}");
        }

        /* Not needed but will keep for visual purposes
        if(num < 1)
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
        }


        //basic movement figured out, need to set camera speed depending on player velocity.
        //_cam.transform.position += _cameraSpeed * _cam.transform.right * Time.deltaTime;*/
    }
}
