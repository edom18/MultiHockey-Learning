using System;
using UnityEngine;
using System.Collections.Generic;

public class AiPlayer : MonoBehaviour, IPlayerController
{
    [SerializeField] private AttackSkill _attackSkill;

    private List<GameObject> _ballList;
    private IMallet _currentMallet;

    #region ### MonoBehaviour Events ###

    private void Start()
    {
        _ballList = new();
    }

    private void Update()
    {
        // ガード節
        if (!Score.GAME) return;
        if (_ballList.Count == 0) return;

        // NOTE: 移動方向については Mallet 側で吸収する予定
        // if (script.yoko && script.player_mode == 2)
        UpdateAiLogic();
    }

    private void OnCollisionEnter(Collision other)
    {
        Debug.Log(other.gameObject.name);
        
        // ぶつかったのがボールだった場合は、無条件にスキルを使う
        if (other.gameObject.CompareTag("Ball"))
        {
            // スキルは、クールダウン中は使えないので安全に呼び出せる
            _ = _attackSkill.AttackAsync();
        }
    }

    #endregion ### MonoBehaviour Events ###

    #region ### IPlayerController Interface ###

    public void SetMallet(IMallet mallet)
    {
        _currentMallet = mallet;
    }

    #endregion ### IPlayerController Interface ###

    /// <summary>
    /// 認識しているボールに応じて Mallet を移動させる処理を行う
    /// </summary>
    private void UpdateAiLogic()
    {
        float minTime = float.MaxValue;
        float distination = 5;
        foreach (GameObject ball in _ballList)
        {
            float distance = Mathf.Abs(ball.transform.position.z - transform.position.z);
            // NOTE: 毎回 GetComponent せずにキャッシュを検討する
            Rigidbody rb = ball.GetComponent<Rigidbody>();
            float velocityZ = rb.linearVelocity.z;
            if (velocityZ > 0)
            {
                // 予測到達時間
                float estimateReachedTime = Mathf.Abs(distance / velocityZ);

                // 一番早く到達するボールを判別
                if (estimateReachedTime < minTime)
                {
                    // チェック時のボールの位置を推測
                    float estimateReachedPosition = ball.transform.position.x + rb.linearVelocity.x * estimateReachedTime;

                    // 壁にぶつかるかをチェック
                    bool willHitWall = (-0.5f < estimateReachedPosition && estimateReachedPosition < 0.5f) ||
                                       (9.5f < estimateReachedPosition && estimateReachedPosition < 10.5f);
                    if (!willHitWall)
                    {
                        // NOTE: 処理意図が不明かつ、なにもしていないのでコメントアウトしておく
                        // if (estimateReachedTime > 2.2f)
                        // {
                        // }

                        bool canTouchBall = estimateReachedTime + 0.2f < (Mathf.Abs(estimateReachedPosition - transform.position.x) / _currentMallet.Speed);
                        if (!canTouchBall)
                        {
                            // 追いつかない
                            distination = estimateReachedPosition;
                            minTime = estimateReachedTime;

                            // NOTE: AI は Attack しない？　ので意図が不明
                            //       そのため、判定処理をせずダイレクトに値を格納する
                            // if (!player.GetComponent<PlayerController>().attackmode)
                            // {
                            //     _distination = estimateReachedPosition;
                            //     minTime = estimateReachedTime;
                            // }
                        }
                        else
                        {
                            distination = estimateReachedPosition;
                            minTime = estimateReachedTime;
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

        // ボール位置に近い場合は停止（移動処理をしない）
        if (Mathf.Abs(transform.position.x - distination) < 0.15f)
        {
            return;
        }

        // 予測位置より左側にいる場合は右に移動
        if (transform.position.x <= distination)
        {
            MoveRight();
        }
        // そうでない場合は左に移動
        else
        {
            MoveLeft();
        }
    }

    /// <summary>
    /// 把握しているボールリストに追加する
    /// </summary>
    /// <param name="ball">ターゲットボール</param>
    public void AddBall(GameObject ball)
    {
        _ballList.Add(ball);
    }

    /// <summary>
    /// 把握ボールリストから削除
    /// </summary>
    /// <param name="ball">削除対象のボール</param>
    public void RemoveBall(GameObject ball)
    {
        _ballList.Remove(ball);
    }

    private void MoveLeft()
    {
        Vector2 power = -Vector3.right * (_currentMallet.Speed * Time.deltaTime);
        _currentMallet.Move(power);
    }

    private void MoveRight()
    {
        Vector2 power = Vector3.right * (_currentMallet.Speed * Time.deltaTime);
        _currentMallet.Move(power);
    }
}