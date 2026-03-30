using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CowboyController : MonoBehaviour
{
    private Animator _anim;
    private Transform _transform;

    private float _rotationSpeed = 100f;    //Parameter that controls the rotation
    [SerializeField] private float _translationSpeed = 1.0f; //Parameter for the walking value in the animator
    private float _runningSpeed = 1f;       //Parameter for the running value in the animator

    private Vector3 _movement = Vector3.zero;
    private bool _isMoving = false;
    private float _idleTimer = 30.0f;

    public bool _isGrounded = true;
    private bool _isJumping = false;
    private float _lengthGrounded = 0.1f;
    [SerializeField] private float _lengthToLand = 2.0f;

    private bool _injured = false;

    private InputHandler _handler;

    void Start()
    {
        _anim = GetComponent<Animator>();
        _transform = transform;
        _handler = GetComponent<InputHandler>();
    }

    void Update()
    {
    }

    void FixedUpdate()
    {
        //INJURED
        if (_handler.injured != _injured)
        {
            Debug.Log("InjuredStart");
            _injured = !_injured;
            _anim.SetLayerWeight(0, _injured ? 0f : 1f);
            _anim.SetLayerWeight(1, _injured ? 1f : 0f);
        }

        //MOVEMENT
        float movement = Mathf.Pow(_handler.input.x, 2) + Mathf.Pow(_handler.input.y, 2);

        _movement.x = _handler.input.x * (_handler.action ? 1f : 0.5f);
        _movement.z = _handler.input.y * (_handler.action ? 1f : 0.5f);

        _anim.SetFloat("AxisX", _movement.x, (_isMoving ? 1f : 0.5f), Time.fixedDeltaTime);
        _anim.SetFloat("AxisZ", _movement.z, (_isMoving ? 1f : 0.5f), Time.fixedDeltaTime);
        _anim.SetFloat("Movement", Mathf.Pow(_handler.input.x, 2) + Mathf.Pow(_handler.input.y, 2), 0.3f, Time.fixedDeltaTime);

        _transform.Translate(new Vector3(_anim.GetFloat("AxisX"), 0, _anim.GetFloat("AxisZ")) * _translationSpeed);        

        if (_isMoving && movement < 0.1f)
        {
            _isMoving = false;
        }
        else if(!_isMoving && movement > 0.1f)
        {
            _isMoving = true;
            _idleTimer = 30.0f;
            _anim.SetInteger("Idle", Random.Range(0, 3));
        }

        //TURN
        _transform.Rotate(Vector3.up * (Mathf.Clamp(_handler.turn, -1.0f, 1.0f) * _rotationSpeed * Time.fixedDeltaTime));
        _anim.SetFloat("TurnX", Mathf.Clamp(_handler.turn, -1.0f, 1.0f));

        if(!_isMoving && Mathf.Abs(_handler.turn) < 0.1f) {
            _idleTimer -= Time.fixedDeltaTime;
            if (_idleTimer <= 0.0f)
            {
                _anim.SetInteger("Idle", 3);
            }
        }
        else
        {
            _idleTimer = 30.0f;
            _anim.SetInteger("Idle", Random.Range(0, 3));
        }

        //FALLING
        //Debug.DrawRay(transform.position, -transform.up * _lengthGrounded, Color.red);
        //Debug.DrawRay(transform.position, -transform.up * _lengthToLand, Color.blue);
        if(_isGrounded) {
            if(!Physics.Raycast(transform.position, -transform.up, _lengthGrounded) && this.GetComponent<Rigidbody>().velocity.y < 0.01f) {
                Debug.Log("Falling");
                _isGrounded = false;
                _anim.SetBool("Landing", false);
                _anim.SetBool("Falling", true);
            }
        }
        else
        {
            if (Physics.Raycast(transform.position, -transform.up, _lengthToLand) && this.GetComponent<Rigidbody>().velocity.y < 0.01f)
            {
                _anim.SetBool("Landing", true);
            }
            if (Physics.Raycast(transform.position, -transform.up, _lengthGrounded))
            {
                _isGrounded = true;
                _isJumping = false;
                _anim.SetBool("Falling", false);
                _anim.SetBool("Jumping", false);
            }
        }

        //JUMPING
        if(!_isJumping && _handler.jump)
        {
            _isGrounded = false;
            _isJumping = true;
            _anim.SetBool("Landing", false);
            _anim.SetBool("Jumping", true);
            this.GetComponent<Rigidbody>().AddForce(Vector3.up * 3.5f, ForceMode.Impulse);
        }

    }
}