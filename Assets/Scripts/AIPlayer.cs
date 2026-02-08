using System;
using UnityEngine;
using System.Collections.Generic;

public class AIPlayer : MonoBehaviour, IPlayer
{
    [SerializeField] private PlayerPosition playerPosition;
    [SerializeField] private MoveType moveType;

    public PlayerPosition PlayerPosition
    {
        get => playerPosition;
        set => playerPosition = value;
    }

    public MoveType MoveType
    {
        get => moveType;
        set => moveType = value;
    }

    public Action<Vector3> OnMove { get; set; }
    public Action OnAttack { get; set; }
    public bool IsAttackMode { get; set; }
    public float MoveSpeed { get; set; } = 5f;

    public GameObject player;
    private List<GameObject> _ballList;
    private float _destination = 5;

    private void Start()
    {
        _ballList = new List<GameObject>();
    }

    private void Update()
    {
        float minTime = 9999;
        _destination = 5;
        if (Score.GAME || player != null)
        {
            if (_ballList.Count != 0)
            {
                float distance = 0;
                if (MoveType == MoveType.Yoko && PlayerPosition == PlayerPosition.Oku)
                {
                    foreach (var ball in _ballList)
                    {
                        distance = Abs(ball.transform.position.z - player.transform.position.z);
                        var rb = ball.GetComponent<Rigidbody>();
                        var v = rb.linearVelocity.z;
                        var time = Abs(distance / v);
                        if (v > 0)
                        {
                            if (time < minTime)
                            {
                                var tmp = ball.transform.position.x + rb.linearVelocity.x * time;

                                if (tmp is > -0.5f and < 0.5f || tmp is > 9.5f and < 10.5f)
                                {
                                    //壁に当たる
                                }
                                else
                                {
                                    if (time > 2.2f)
                                    {
                                    }
                                    else if (time + 0.2f < Abs(tmp - player.transform.position.x) / MoveSpeed)
                                    {
                                        //追いつかない
                                        if (!IsAttackMode)
                                        {
                                            _destination = tmp;
                                            minTime = time;
                                        }
                                    }
                                    else
                                    {
                                        _destination = tmp;
                                        minTime = time;
                                    }
                                }
                            }
                        }

                        if (_destination > 10.0f)
                        {
                            var sa = _destination - 10.0f;
                            _destination = 10.0f - sa;
                        }
                        else if (_destination < 0)
                        {
                            var sa = 0 - _destination;
                            _destination = 0 + sa;
                        }
                    }

                    if (Abs(player.transform.position.x - _destination) < 0.15f)
                    {
                        Stop();
                    }
                    else if (player.transform.position.x <= _destination)
                    {
                        MoveRight();
                    }
                    else
                    {
                        MoveLeft();
                    }
                }
                else if (MoveType == MoveType.Tate)
                {
                    foreach (var ball in _ballList)
                    {
                        distance = Abs(ball.transform.position.x - player.transform.position.x);
                        var rb = ball.GetComponent<Rigidbody>();
                        var v = rb.linearVelocity.x;
                        var time = Abs(distance / v);
                        if ((v < 0 && PlayerPosition == PlayerPosition.Hidari) ||
                            (v > 0 && PlayerPosition == PlayerPosition.Migi))
                        {
                            if (time < minTime)
                            {
                                var tmp = ball.transform.position.z + rb.linearVelocity.z * time;

                                if ((-0.5f < tmp && tmp < 0.5f) || (9.5f < tmp && tmp < 10.5f))
                                {
                                    //壁に当たる
                                }
                                else
                                {
                                    if (time > 2.2f)
                                    {
                                    }
                                    else if (time + 0.2f < Abs(tmp - player.transform.position.z) / MoveSpeed)
                                    {
                                        //追いつかない
                                        if (!IsAttackMode)
                                        {
                                            _destination = tmp;
                                            minTime = time;
                                        }
                                    }
                                    else
                                    {
                                        _destination = tmp;
                                        minTime = time;
                                    }
                                }
                            }
                        }

                        if (_destination > 10.0f)
                        {
                            var sa = _destination - 10.0f;
                            _destination = 10.0f - sa;
                        }
                        else if (_destination < 0)
                        {
                            var sa = 0 - _destination;
                            _destination = 0 + sa;
                        }
                    }

                    if (Abs(player.transform.position.z - _destination) < 0.15f)
                    {
                        Stop();
                    }
                    else if (player.transform.position.z <= _destination)
                    {
                        if (PlayerPosition == PlayerPosition.Hidari)
                        {
                            MoveLeft();
                        }
                        else
                        {
                            MoveRight();
                        }
                    }
                    else
                    {
                        if (PlayerPosition == PlayerPosition.Hidari)
                        {
                            MoveRight();
                        }
                        else
                        {
                            MoveLeft();
                        }
                    }
                }
            }
        }
    }

    public void Add(GameObject ball)
    {
        _ballList.Add(ball);
    }

    public void Remove(GameObject ball)
    {
        _ballList.Remove(ball);
    }

    private float Abs(float n)
    {
        if (n < 0)
        {
            return -n;
        }

        return n;
    }

    private void MoveLeft()
    {
        OnMove?.Invoke(new Vector3(-1f, 0, 0));
    }

    private void MoveRight()
    {
        OnMove?.Invoke(new Vector3(1f, 0, 0));
    }

    private void Stop()
    {
        OnMove?.Invoke(Vector3.zero);
    }
}
