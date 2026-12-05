using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyChasePlayer : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 1.5f;
    [SerializeField] private float stoppingDistance = 0.5f;

    private Rigidbody2D _rigidbody2D;
    private Transform _player;

    private void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        FindPlayer();
    }

    private void FixedUpdate()
    {
        if (_player == null)
        {
            FindPlayer();

            if (_player == null)
            {
                _rigidbody2D.velocity = Vector2.zero;
                return;
            }
        }

        Vector2 directionToPlayer =
            (Vector2)_player.position - _rigidbody2D.position;

        if (directionToPlayer.magnitude <= stoppingDistance)
        {
            _rigidbody2D.velocity = Vector2.zero;
            return;
        }

        _rigidbody2D.velocity =
            directionToPlayer.normalized * movementSpeed;
    }

    private void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            _player = player.transform;
        }
    }

    private void OnDisable()
    {
        if (_rigidbody2D != null)
        {
            _rigidbody2D.velocity = Vector2.zero;
        }
    }
}