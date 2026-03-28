using UnityEngine;

/// <summary>
/// アタックスキル
///
/// アタック中にボールに接触した場合に力を増幅して与える
/// </summary>
public class AttackSkill : MonoBehaviour
{
    [SerializeField, Tooltip("攻撃スキル有効期間")] private float _attackDuration = 0.5f;
    [SerializeField] private float _attackPower = 9f;
    [SerializeField] private GameObject _skillEffect;
    [SerializeField] private GameObject _readyColorObject;

    private AttackCooldownTimer _attackCooldownTimer = new();
    private bool _attackMode;

    #region ### MonoBehaviour Events ###

    private void Awake()
    {
        _skillEffect.SetActive(false);
        _readyColorObject.SetActive(false);
        _attackCooldownTimer.OnReadyEvent += HandleTimerReady;
    }

    private void OnDestroy()
    {
        _attackCooldownTimer.OnReadyEvent -= HandleTimerReady;
    }

    private void Update()
    {
        _attackCooldownTimer.Update(Time.deltaTime);
    }

    private void OnTriggerStay(Collider col)
    {
        if (!_attackMode) return;

        if (col.gameObject.CompareTag("Ball"))
        {
            // TODO: 力を与える処理は Ball 側に持たせたいがいったん処理の範囲は変えない
            Shot(col.gameObject);
        }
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

    public async Awaitable AttackAsync()
    {
        // すでにアタック中は無視
        if (_attackMode) return;
        
        // クールダウン中に呼ばれた場合のガード
        if (_attackCooldownTimer.IsCooling) return;

        // TODO: スキル発動可能を示すクラスを別途定義してそちらに委譲したい
        _readyColorObject.SetActive(false);

        // TODO: エフェクト用クラスを作ってそちらに委譲したい
        _skillEffect.SetActive(true);

        _attackMode = true;
        await Awaitable.WaitForSecondsAsync(_attackDuration);
        _attackMode = false;

        _skillEffect.SetActive(false);
        _attackCooldownTimer.Reset();
    }

    private void Shot(GameObject ball)
    {
        Rigidbody ball_rb = ball.GetComponent<Rigidbody>();
        Vector3 v = (ball.transform.position - transform.position).normalized;
        ball_rb.linearVelocity = v * _attackPower;
    }
}