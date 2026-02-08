using System;
using UnityEngine;

public class PlayerController : MonoBehaviour, IPlayerController
{
    // public int player_mode; // 1は手前,2は奥,3は左側,4は右側
    // public bool yoko = true; //trueなら横の動き,falseなら縦の動き
    // public bool attackmode = false;

    [SerializeField] private float _speed = 5.0f;
    [SerializeField] private AttackSkill _attackSkill;
    [SerializeField] private GameObject _readyColorObject;

    private IMallet _currentMallet;
    private AttackCoolTimer _attackCoolTimer = new();

    /// <summary>
    /// アタックスキルのタイマー管理
    /// ひとまず、内部クラスとして切り出す
    /// </summary>
    private class AttackCoolTimer
    {
        public event Action OnReadyEvent;

        private readonly float _coolTime = 5f;
        private float _leftTime;
        private bool _isReady = false;

        public bool IsCooling => _leftTime > 0;

        public AttackCoolTimer(float coolTime = 5f)
        {
            _coolTime = coolTime;
            _leftTime = coolTime;
        }

        public void Reset()
        {
            _leftTime = _coolTime;
            _isReady = false;
        }

        public void Update(float deltaTime)
        {
            if (_isReady) return;

            _leftTime -= deltaTime;
            if (_leftTime < 0)
            {
                _leftTime = 0;
                _isReady = true;
                OnReadyEvent?.Invoke();
            }
        }
    }

    #region ### MonoBehaviour Events ###

    private void Awake()
    {
        _attackCoolTimer.OnReadyEvent += HandleTimerReady;
        _readyColorObject.SetActive(false);
    }

    private void OnDestroy()
    {
        _attackCoolTimer.OnReadyEvent -= HandleTimerReady;
    }

    private void Update()
    {
        // Mallet が設定されていない場合は処理しない
        // Update でログを出すと大量に出力されてしまうのでログ出力は行わない
        if (_currentMallet == null) return;

        if (TryGetMoveValue(out Vector2 power))
        {
            _currentMallet.Move(power);
        }

        // TODO: アタックスキル側にこうした処理を委譲することを検討する
        // アタックスキルの判断
        _attackCoolTimer.Update(Time.deltaTime);
        bool needsAttack = Input.GetKeyDown(KeyCode.Space);
        if (needsAttack)
        {
            PerformAttack();
        }

        // NOTE: player_mode についてはあとで考える
        // if (player_mode == 2)
        // {
        //     left = Input.GetKey("a");
        //     right = Input.GetKey("d");
        //     attack = Input.GetKeyDown("w");
        // }
        // else if (player_mode == 1)
        // {
        //     left = Input.GetKey("left");
        //     right = Input.GetKey("right");
        //     attack = Input.GetKeyDown(KeyCode.Space);
        // }
        // else if (player_mode == 3)
        // {
        //     left = Input.GetKey("a");
        //     right = Input.GetKey("d");
        //     attack = Input.GetKeyDown("w");
        // }
        // else if (player_mode == 5)
        // {
        //     float x = CrossPlatformInputManager.GetAxis("Horizontal");
        //     if (x > 0.3f)
        //     {
        //         right = true;
        //         left = false;
        //     }
        //     else if (x < -0.3f)
        //     {
        //         right = false;
        //         left = true;
        //     }
        //     else
        //     {
        //         left = true;
        //         right = true;
        //     }
        //
        //     attack = CrossPlatformInputManager.GetButtonDown("Jump");
        // }

        // if (yoko)
        // {
        //     if (player_mode == 1 || isAI || player_mode == 5 || player_mode == 2)
        //     {
        //         if (left && right)
        //         {
        //         }
        //         else if (left)
        //         {
        //             transform.position += Vector3.right * -speed * Time.deltaTime;
        //         }
        //         else if (right)
        //         {
        //             transform.position += Vector3.right * speed * Time.deltaTime;
        //         }
        //
        //         if (transform.position.x <= 1.8f)
        //         {
        //             transform.position = new Vector3(1.8f, transform.position.y, transform.position.z);
        //         }
        //
        //         if (transform.position.x >= 8.2f)
        //         {
        //             transform.position = new Vector3(8.2f, transform.position.y, transform.position.z);
        //         }
        //     }
        // }
        // else
        // {
        //     if (player_mode == 3)
        //     {
        //         if (left && right)
        //         {
        //         }
        //         else if (left)
        //         {
        //             transform.position += Vector3.forward * speed * Time.deltaTime;
        //         }
        //         else if (right)
        //         {
        //             transform.position += Vector3.forward * -speed * Time.deltaTime;
        //         }
        //
        //         if (transform.position.z <= 1.8f)
        //         {
        //             transform.position = new Vector3(transform.position.x, transform.position.y, 1.8f);
        //         }
        //
        //         if (transform.position.z >= 8.2f)
        //         {
        //             transform.position = new Vector3(transform.position.x, transform.position.y, 8.2f);
        //         }
        //     }
        //     else if (player_mode == 4)
        //     {
        //         if (left && right)
        //         {
        //         }
        //         else if (left)
        //         {
        //             transform.position += Vector3.forward * -speed * Time.deltaTime;
        //         }
        //         else if (right)
        //         {
        //             transform.position += Vector3.forward * speed * Time.deltaTime;
        //         }
        //
        //         if (transform.position.z <= 1.8f)
        //         {
        //             transform.position = new Vector3(transform.position.x, transform.position.y, 1.8f);
        //         }
        //
        //         if (transform.position.z >= 8.2f)
        //         {
        //             transform.position = new Vector3(transform.position.x, transform.position.y, 8.2f);
        //         }
        //     }
        // }

        // color.SetActive((timer <= 0));
    }

    #endregion ### MonoBehaviour Events ###

    /// <summary>
    /// クールダウンタイマーのイベントハンドラ
    /// クールダウンが終了 = スキル使用可能とする
    /// </summary>
    private void HandleTimerReady()
    {
        _readyColorObject.SetActive(true);
    }

    /// <summary>
    /// ユーザ操作に応じて移動を実行
    /// </summary>
    /// <param name="power">移動速度の力</param>
    /// <returns>移動が必要な場合は true</returns>
    private bool TryGetMoveValue(out Vector2 power)
    {
        bool left = Input.GetKey("left");
        bool right = Input.GetKey("right");

        bool noHorizontalInput = !left && !right;
        if (noHorizontalInput)
        {
            power = Vector2.zero;
            return false;
        }

        int dir = left ? -1 : 1;
        power = (Vector3.right * dir) * (_speed * Time.deltaTime);
        return true;
    }

    /// <summary>
    /// アタックスキルを使用する
    /// </summary>
    private void PerformAttack()
    {
        // クールダウン中に呼ばれた場合のガード
        if (_attackCoolTimer.IsCooling) return;

        // source.clip = clip[1];
        // source.Play();
        // attackmode = true;

        _ = _attackSkill.AttackAsync();

        _readyColorObject.SetActive(false);

        _attackCoolTimer.Reset();
    }

    public void PushAttack()
    {
        // if (isAI)
        // {
        //     attack = true;
        // }
    }

    public void NoAttack()
    {
        // if (isAI)
        // {
        //     attack = false;
        // }
    }

    #region ### IPlayerController Interface ###

    public void SetMallet(IMallet mallet)
    {
        _currentMallet = mallet;
    }

    #endregion ### IPlayerController Interface ###
}