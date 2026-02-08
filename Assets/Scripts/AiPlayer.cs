using UnityEngine;
using System.Collections.Generic;

public class AiPlayer : MonoBehaviour, IPlayerController
{
    public GameObject player;

    private PlayerController script;
    private List<GameObject> _ballList;
    private float _distination = 5;

    private IMallet _currentMallet;

    #region ### MonoBehaviour Events ###

    private void Start()
    {
        _ballList = new();
        script = player.GetComponent<PlayerController>();
    }

    private void Update()
    {
        float minTime = 9999;
        
        _distination = 5;
        
        if (Score.GAME || player != null)
        {
            if (_ballList.Count != 0)
            {
                float distance = 0;
                if (script.yoko && script.player_mode == 2)
                {
                    foreach (GameObject ball in _ballList)
                    {
                        distance = Abs(ball.transform.position.z - player.transform.position.z);
                        Rigidbody rb = ball.GetComponent<Rigidbody>();
                        float v = rb.linearVelocity.z;
                        float time = Abs(distance / v);
                        if (v > 0)
                        {
                            if (time < minTime)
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
                                    else if (time + 0.2f < (Abs(tmp - player.transform.position.x) / script._speed))
                                    {
                                        //追いつかない
                                        if (!player.GetComponent<PlayerController>().attackmode)
                                        {
                                            _distination = tmp;
                                            minTime = time;
                                        }
                                    }
                                    else
                                    {
                                        _distination = tmp;
                                        minTime = time;
                                    }
                                }
                            }
                        }

                        if (_distination > 10.0f)
                        {
                            float sa = _distination - 10.0f;
                            _distination = 10.0f - sa;
                        }
                        else if (_distination < 0)
                        {
                            float sa = 0 - _distination;
                            _distination = 0 + sa;
                        }
                    }

                    if (Abs(player.transform.position.x - _distination) < 0.15f)
                    {
                        Stop();
                    }
                    else if (player.transform.position.x <= _distination)
                    {
                        MoveRight();
                    }
                    else
                    {
                        MoveLeft();
                    }
                }
                else if (!script.yoko)
                {
                    foreach (GameObject ball in _ballList)
                    {
                        distance = Abs(ball.transform.position.x - player.transform.position.x);
                        Rigidbody rb = ball.GetComponent<Rigidbody>();
                        float v = rb.linearVelocity.x;
                        float time = Abs(distance / v);
                        if ((v < 0 && script.player_mode == 3) || (v > 0 && script.player_mode == 4))
                        {
                            if (time < minTime)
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
                                    else if (time + 0.2f < (Abs(tmp - player.transform.position.z) / script._speed))
                                    {
                                        //追いつかない
                                        if (!player.GetComponent<PlayerController>().attackmode)
                                        {
                                            _distination = tmp;
                                            minTime = time;
                                        }
                                    }
                                    else
                                    {
                                        _distination = tmp;
                                        minTime = time;
                                    }
                                }
                            }
                        }

                        if (_distination > 10.0f)
                        {
                            float sa = _distination - 10.0f;
                            _distination = 10.0f - sa;
                        }
                        else if (_distination < 0)
                        {
                            float sa = 0 - _distination;
                            _distination = 0 + sa;
                        }
                    }

                    if (Abs(player.transform.position.z - _distination) < 0.15f)
                    {
                        Stop();
                    }
                    else if (player.transform.position.z <= _distination)
                    {
                        if (script.player_mode == 3)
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
                        if (script.player_mode == 3)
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

    #endregion ### MonoBehaviour Events ###

    #region ### IPlayerController Interface ###

    public void SetMallet(IMallet mallet)
    {
        _currentMallet = mallet;
    }

    #endregion ### IPlayerController Interface ###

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
        // script.left = true;
        // script.right = false;
    }

    private void MoveRight()
    {
        // script.left = false;
        // script.right = true;
    }

    private void Stop()
    {
        // script.left = true;
        // script.right = true;
    }
}