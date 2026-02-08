using System;
using UnityEngine;

public class PlayerController : MonoBehaviour, IPlayerController
{
    // public int player_mode; // 1は手前,2は奥,3は左側,4は右側
    // public bool yoko = true; //trueなら横の動き,falseなら縦の動き
    // public bool attackmode = false;

    [SerializeField] private AttackSkill _attackSkill;

    private IMallet _currentMallet;

    #region ### MonoBehaviour Events ###

    private void Update()
    {
        // Mallet が設定されていない場合は処理しない
        // Update でログを出すと大量に出力されてしまうのでログ出力は行わない
        if (_currentMallet == null) return;

        if (TryGetMoveValue(out Vector2 power))
        {
            _currentMallet.Move(power);
        }

        // アタックスキルの判断
        bool needsAttack = Input.GetKeyDown(KeyCode.Space);
        if (needsAttack)
        {
            TryPerformAttack();
        }
    }

    #endregion ### MonoBehaviour Events ###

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
        power = (Vector3.right * dir) * (_currentMallet.Speed * Time.deltaTime);
        return true;
    }

    /// <summary>
    /// アタックスキルを使用を試みる
    /// クールダウン中などの理由で使えない可能性がある点に注意
    /// </summary>
    private void TryPerformAttack()
    {
        _ = _attackSkill.AttackAsync();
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