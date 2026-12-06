using System;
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
    [SerializeField] private bool invertMovement;
    private Animator _animator;
    private bool _isJumping;
    [SerializeField] private AudioSource audioSource;
    
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _renderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_moveInput.x * _speed, _rb.linearVelocity.y);
    }

    public void OnMove(InputValue input)
    {
        _moveInput = input.Get<Vector2>();

        if (invertMovement)
        {
            _moveInput.x *= -1;
        }
        
        if (_moveInput.x != 0)
        {
            _renderer.flipX = _moveInput.x < 0f;
        }
        
        _animator.SetBool("isRunning", _moveInput.x != 0);
    }

    public void OnJump(InputValue input)
    {
        if (input.isPressed && !invertMovement)
        {
            TryJump();
        }
    }

    public void OnInvertedJump(InputValue input)
    {
        if (input.isPressed && invertMovement)
        {
            TryJump();
        }
    }

    private void TryJump()
    {
        if (_isGrounded)
        {
            _isGrounded = false;
            _isJumping = true;
            _rb.linearVelocity = Vector2.up * _jumpForce;
            audioSource.Play();
            _animator.SetBool("isJumping", _isJumping);
        }
    }
    

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
            _isJumping = false;
            _animator.SetBool("isJumping", _isJumping);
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
