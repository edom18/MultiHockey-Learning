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
    List<GameObject> ball_list;
    float distination = 5;

    private void Start()
    {
        ball_list = new List<GameObject>();
    }

    private void Update()
    {
        float min_time = 9999;
        distination = 5;
        if (Score.GAME || player != null)
        {
            if (ball_list.Count != 0)
            {
                float distance = 0;
                if (MoveType == MoveType.Yoko && PlayerPosition == PlayerPosition.Oku)
                {
                    foreach (GameObject ball in ball_list)
                    {
                        distance = Abs(ball.transform.position.z - player.transform.position.z);
                        Rigidbody rb = ball.GetComponent<Rigidbody>();
                        float v = rb.linearVelocity.z;
                        float time = Abs(distance / v);
                        if (v > 0)
                        {
                            if (time < min_time)
                            {
                                float tmp = ball.transform.position.x + rb.linearVelocity.x * time;

                                if ((-0.5f < tmp && tmp < 0.5f) || (9.5f < tmp && tmp < 10.5f))
                                {
                                    //壁に当たる
                                }
                                else
                                {
                                    if (time > 2.2f)
                                    {
                                    }
                                    else if (time + 0.2f < (Abs(tmp - player.transform.position.x) / MoveSpeed))
                                    {
                                        //追いつかない
                                        if (!IsAttackMode)
                                        {
                                            distination = tmp;
                                            min_time = time;
                                        }
                                    }
                                    else
                                    {
                                        distination = tmp;
                                        min_time = time;
                                    }
                                }
                            }
                        }

                        if (distination > 10.0f)
                        {
                            float sa = distination - 10.0f;
                            distination = 10.0f - sa;
                        }
                        else if (distination < 0)
                        {
                            float sa = 0 - distination;
                            distination = 0 + sa;
                        }
                    }

                    if (Abs(player.transform.position.x - distination) < 0.15f)
                    {
                        Stop();
                    }
                    else if (player.transform.position.x <= distination)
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
                    foreach (GameObject ball in ball_list)
                    {
                        distance = Abs(ball.transform.position.x - player.transform.position.x);
                        Rigidbody rb = ball.GetComponent<Rigidbody>();
                        float v = rb.linearVelocity.x;
                        float time = Abs(distance / v);
                        if ((v < 0 && PlayerPosition == PlayerPosition.Hidari) || (v > 0 && PlayerPosition == PlayerPosition.Migi))
                        {
                            if (time < min_time)
                            {
                                float tmp = ball.transform.position.z + rb.linearVelocity.z * time;

                                if ((-0.5f < tmp && tmp < 0.5f) || (9.5f < tmp && tmp < 10.5f))
                                {
                                    //壁に当たる
                                }
                                else
                                {
                                    if (time > 2.2f)
                                    {
                                    }
                                    else if (time + 0.2f < (Abs(tmp - player.transform.position.z) / MoveSpeed))
                                    {
                                        //追いつかない
                                        if (!IsAttackMode)
                                        {
                                            distination = tmp;
                                            min_time = time;
                                        }
                                    }
                                    else
                                    {
                                        distination = tmp;
                                        min_time = time;
                                    }
                                }
                            }
                        }

                        if (distination > 10.0f)
                        {
                            float sa = distination - 10.0f;
                            distination = 10.0f - sa;
                        }
                        else if (distination < 0)
                        {
                            float sa = 0 - distination;
                            distination = 0 + sa;
                        }
                    }

                    if (Abs(player.transform.position.z - distination) < 0.15f)
                    {
                        Stop();
                    }
                    else if (player.transform.position.z <= distination)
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
        ball_list.Add(ball);
    }

    public void Remove(GameObject ball)
    {
        ball_list.Remove(ball);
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
