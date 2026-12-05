using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class DashScript : MonoBehaviour
{
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float doubleTapWindow = 0.3f;

    private Rigidbody2D _rigidbody2D;
    private HW3PlayerDialogue _playerDialogue;
    private Coroutine _dashCoroutine;

    private Vector2 _lastMoveDirection = Vector2.right;
    private Vector2 _dashVelocity;
    private float _lastSpacePressTime = float.NegativeInfinity;
    private bool _isDashing;

    private void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _playerDialogue = GetComponent<HW3PlayerDialogue>();
    }

    private void Update()
    {
        if (_isDashing || IsSpeaking())
        {
            return;
        }

        Vector2 movementDirection = new Vector2(
            Input.GetAxisRaw(HW3Structs.Input.horizontal),
            Input.GetAxisRaw(HW3Structs.Input.vertical));

        if (movementDirection.sqrMagnitude > 0f)
        {
            _lastMoveDirection = movementDirection.normalized;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            float timeSinceLastPress = Time.time - _lastSpacePressTime;

            if (timeSinceLastPress <= doubleTapWindow)
            {
                StartDash();
                _lastSpacePressTime = float.NegativeInfinity;
            }
            else
            {
                _lastSpacePressTime = Time.time;
            }
        }
    }

    private void LateUpdate()
    {
        if (_isDashing)
        {
            _rigidbody2D.velocity = _dashVelocity;
        }
    }

    private void StartDash()
    {
        if (_dashCoroutine != null)
        {
            return;
        }

        _dashCoroutine = StartCoroutine(Dash());
    }

    private IEnumerator Dash()
    {
        _isDashing = true;
        _dashVelocity = _lastMoveDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        _isDashing = false;
        _dashVelocity = Vector2.zero;
        _rigidbody2D.velocity = Vector2.zero;
        _dashCoroutine = null;
    }

    private bool IsSpeaking()
    {
        return _playerDialogue != null && _playerDialogue.IsSpeaking();
    }

    private void OnDisable()
    {
        if (_rigidbody2D != null)
        {
            _rigidbody2D.velocity = Vector2.zero;
        }
    }
}