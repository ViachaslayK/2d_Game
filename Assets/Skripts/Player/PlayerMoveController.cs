using Assets.Skripts.Enemy;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
public class PlayerMoveController : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    //[SerializeField] private float _jumpForce = 5f;
    [SerializeField] private float _rayDistance = 1f;
    [SerializeField] private float _rayDistanceRight = 1f;
    [SerializeField] private LayerMask _groundLayerMask;
    [SerializeField] private LayerMask _enamyLayerMask;
    [SerializeField] private Transform _transformRaycast;

    private IInputContains _input;
    private IRaycastContains _raycast;
    private IAnimatorContains _animator;
    private IPhysicsConteins _physics;
    private Rigidbody2D _rb;
    private Vector2 _raycastStart;
    private SpriteRenderer _renderer;
    private SpriteRenderer _spriteRenderer;
    private Animator _anima;
    private bool isPunching = false;
    private float _punchTime = 0f;
    private bool _damageDealtThisPunch = false;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (_rb == null)
        {
            Debug.LogError("Rigidbody2D required on " + gameObject.name);
            enabled = false;
            return;
        }

        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer required on " + gameObject.name);
            enabled = false;
            return;
        }

        _anima = GetComponent<Animator>();
        if (_anima == null)
        {
            Debug.LogError("Animator required on " + gameObject.name);
            enabled = false;
            return;
        }

        _renderer = _spriteRenderer;
    }

    private void Start()
    {
        _input = new PlayerInputContains();
        _physics = new PlayerRigidbodyContains(_rb);
        _animator = new PlayerAnimatorContains(_anima);
        _raycast = new PlayerRaycastContains(_transformRaycast, _rayDistance, _rayDistanceRight, _groundLayerMask, _enamyLayerMask);
    }

    private void Update()
    {
        MovementAnimation();
        CheckPunch();
        FindStartReycast();
        FlipedPayer();
    }

    private void FixedUpdate()
    {
        ApplyMovement();
    }

    private void MovementAnimation()
    {
        Vector2 movement = _input.GetMovementInput();
        _animator.SetRunSpeed(movement.magnitude);
    }

    private void CheckPunch()
    {
        if (_input.GetPunchInput() && !isPunching)
        {
            _animator.SetPunch(1f);
            isPunching = true;
            _punchTime = 0f;
            _damageDealtThisPunch = false;
        }

        if (isPunching)
        {
            _punchTime += Time.deltaTime;
            if (_punchTime >= 0.1f && !_damageDealtThisPunch)
            {
                CheckPunckHit();
                _damageDealtThisPunch = true;
            }

            if (_punchTime >= 0.2f)
            {
                _animator.SetPunch(0f);
                isPunching = false;
                _punchTime = 0f;
            }
        }
    }

    private void CheckPunckHit()
    {
        if (isPunching && _punchTime >= 0.02f)
        {
            if (_raycast.IsEnemyHit(out RaycastHit2D hit))
            {
                EnemyHeals enemyHealth = hit.collider.GetComponent<EnemyHeals>();
                if (enemyHealth != null)
                {
                    enemyHealth.ReceiveHit();
                }
            }
        }
    }

    private void ApplyMovement()
    {
        Vector2 inputDir = _input.GetMovementInput();
        _physics.Rigidbody.linearVelocity = new Vector2(inputDir.x * _moveSpeed, inputDir.y);
    }

    private void FlipedPayer()
    {
        Vector2 inputDir = _input.GetMovementInput();
        if (inputDir.x > 0)
        {
            _renderer.flipX = false;
        }
        else if (inputDir.x < 0)
        {
            _renderer.flipX = true;
        }
    }

    private void FindStartReycast()
    {
        _raycastStart = _transformRaycast.position;
    }

    private void OnDrawGizmos()
    {
        if (_renderer == null || _transformRaycast == null) return;
        Gizmos.color = Color.red;

        Vector2 punchDirection = _renderer.flipX ? Vector2.left : Vector2.right;
        Vector2 rayEnd = _raycastStart + punchDirection * _rayDistanceRight;

        Gizmos.DrawLine(_raycastStart, rayEnd);
        //Gizmos.DrawLine(_raycastStart, _raycastStart + Vector2.down * _rayDistance);
    }

    //private bool IsGrounded()
    //{
    //    RaycastHit2D hit = Physics2D.Raycast(
    //        _raycastStart,
    //        Vector2.down,
    //        _rayDistance,
    //        _groundLayerMask);

    //    if (hit.collider)
    //    {
    //        return true;
    //    }

    //    return false;
    //}

    //void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Ground"))
    //    {
    //        _groundOn = true;
    //    }
    //}

    //void OnCollisionExit2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Ground"))
    //    {
    //        _groundOn = false;
    //    }
    //}

    //private void jump()
    //{
    //    if (Input.GetButtonDown("Jump") && IsGrounded())
    //    {
    //        _rb.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
    //    }
    //}
}
