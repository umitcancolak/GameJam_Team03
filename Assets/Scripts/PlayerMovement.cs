using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private Vector2 _moveInput;
    [SerializeField] private float _speed;
    [SerializeField] private float _jumpForce;
    private bool _isGrounded;
    private SpriteRenderer _renderer;
    
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _renderer = GetComponent<SpriteRenderer>();
    }
    
    void Start()
    {
        
    }
    
    void Update()
    {
        
    }
    
    private void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_moveInput.x * _speed, _rb.linearVelocity.y);
    }

    public void OnMove(InputValue input)
    {
        _moveInput = input.Get<Vector2>();
        
        if (_moveInput.x != 0)
        {
            _renderer.flipX = _moveInput.x < 0f;
        }
    }

    public void OnJump(InputValue input)
    {
        if (_isGrounded && input.isPressed)
        {
            _isGrounded = false;
            _rb.linearVelocity = Vector2.up * _jumpForce;
        }
    }
    

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = false;
        }
    }
}
