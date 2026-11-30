using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _torqueForce;
    [SerializeField] private Rigidbody _ballRigidbody;
    [SerializeField] private Rigidbody _playerRigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jump;
    [SerializeField] private float _mouseSensitivity;

    private Transform _cameraTrans;
    private float _rotationX;
    private float _rotationY;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _cameraTrans = Camera.main.transform;
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        // Rotates the player based on where the mouse is pointed.
        // You don't need to change this code.
        float mouseY = Input.GetAxis("Mouse Y");
        _rotationY += mouseY * _mouseSensitivity;
        _rotationY = Mathf.Clamp(_rotationY, -60.0f, 60.0f);

        float mouseX = Input.GetAxis("Mouse X");
        _rotationX += mouseX * _mouseSensitivity;

        _cameraTrans.localEulerAngles = new Vector3(-_rotationY, 0, 0);
        transform.localEulerAngles = new Vector3(0, _rotationX, 0);

        // Code the player's left/right movement and jump using the veritcal
        //      and horizontal input.
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        
        // left right 
        Vector3 movement = (transform.forward * vertical) + (transform.right * horizontal);
        _playerRigidbody.MovePosition(_playerRigidbody.position + movement.normalized * _moveSpeed * Time.deltaTime);
    
        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded) {
            // jump
            _playerRigidbody.AddForce(Vector3.up * _jump, ForceMode.Impulse);
            _isGrounded = false;
            _animator.SetTrigger("Jump");
        }

        // This rotates the ball as you move.
        // You don't need to change this code.
        _ballRigidbody.AddTorque((
            ((horizontal + mouseX * _mouseSensitivity) * transform.forward) +
            (vertical * transform.right))
            * _torqueForce
        );

        _animator.SetBool("IsGrounded", _isGrounded);
        _animator.SetFloat("Speed", movement.magnitude);
    }

    // ------------------------------------------------------------------------
    // Utilize a COLLISION method to prevent the player from double jumping.
    // The player should only be able to jump after making contact with the ground.

    private void OnCollisionEnter(Collision collision) {
        // Debug.Log("COLLISION WITH: " + collision.gameObject.name);
        // this wasnt working so i was debugging lol

        if (collision.gameObject.CompareTag("Ground")) {
            _isGrounded = true;
            // Debug.Log("GROUNDED!");
        }
    }

    private void OnCollisionExit(Collision collision) {
        if (collision.gameObject.CompareTag("Ground")) {
            _isGrounded = false;
        }
    }
}

