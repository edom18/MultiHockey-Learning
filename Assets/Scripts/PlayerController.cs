using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject playerProvider;

    public GameObject child;
    private float _attackModeTimer;
    private AttackScript _attackScript;
    public AudioClip[] clip;
    private AudioSource _source;
    public GameObject color;
    public GameObject skill;

    private IPlayer _player;
    private Vector3 _moveVelocity;

    private void Awake()
    {
        _attackScript = child.GetComponent<AttackScript>();
        _source = GetComponent<AudioSource>();
        _player = playerProvider.GetComponent<IPlayer>();
    }

    private void OnEnable()
    {
        _player.OnMove += HandleMove;
        _player.OnAttack += HandleAttack;
    }

    private void OnDisable()
    {
        _player.OnMove -= HandleMove;
        _player.OnAttack -= HandleAttack;
    }

    private void HandleMove(Vector3 input)
    {
        _moveVelocity = input;
    }

    private void HandleAttack()
    {
        if (_attackModeTimer <= 0)
        {
            _source.clip = clip[1];
            _source.Play();
            _player.IsAttackMode = true;
            _attackModeTimer = 5.0f;
        }
    }

    private void Update()
    {
        if (_player.MoveType == MoveType.Yoko)
        {
            if (_player.PlayerPosition == PlayerPosition.Temae ||
                _player.PlayerPosition == PlayerPosition.Oku)
            {
                transform.position += _moveVelocity * _player.MoveSpeed * Time.deltaTime;

                if (transform.position.x <= 1.8f)
                {
                    transform.position = new Vector3(1.8f, transform.position.y, transform.position.z);
                }

                if (transform.position.x >= 8.2f)
                {
                    transform.position = new Vector3(8.2f, transform.position.y, transform.position.z);
                }
            }
        }
        else
        {
            if (_player.PlayerPosition == PlayerPosition.Hidari)
            {
                transform.position += _moveVelocity * _player.MoveSpeed * Time.deltaTime;

                if (transform.position.z <= 1.8f)
                {
                    transform.position = new Vector3(transform.position.x, transform.position.y, 1.8f);
                }

                if (transform.position.z >= 8.2f)
                {
                    transform.position = new Vector3(transform.position.x, transform.position.y, 8.2f);
                }
            }
            else if (_player.PlayerPosition == PlayerPosition.Migi)
            {
                transform.position += _moveVelocity * _player.MoveSpeed * Time.deltaTime;

                if (transform.position.z <= 1.8f)
                {
                    transform.position = new Vector3(transform.position.x, transform.position.y, 1.8f);
                }

                if (transform.position.z >= 8.2f)
                {
                    transform.position = new Vector3(transform.position.x, transform.position.y, 8.2f);
                }
            }
        }

        if (_attackModeTimer >= 0)
        {
            _attackModeTimer -= Time.deltaTime;
        }

        if (_player.IsAttackMode)
        {
            if (_attackModeTimer <= 0)
            {
                _player.IsAttackMode = false;
            }
        }

        if (_attackModeTimer is > 4.5f and <= 5)
        {
            skill.SetActive(true);
            _attackScript.attackmode = true;
        }
        else
        {
            skill.SetActive(false);
            _attackScript.attackmode = false;
        }

        color.SetActive(_attackModeTimer <= 0);
    }

    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.tag == "Ball")
        {
            _source.clip = clip[0];
            _source.Play();
        }
    }
}
