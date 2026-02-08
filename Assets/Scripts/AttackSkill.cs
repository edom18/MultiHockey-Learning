using System;
using UnityEngine;

public class AttackSkill : MonoBehaviour
{
    [SerializeField, Tooltip("攻撃スキル有効期間")] private float _attackDuration = 0.5f;
    [SerializeField] private GameObject _skillEffect;

    private bool _attackMode;

    // public GameObject player;

    #region ### MonoBehaviour Events ###

    private void Awake()
    {
        _skillEffect.SetActive(false);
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

    public async Awaitable AttackAsync()
    {
        // すでにアタック中は無視
        if (_attackMode) return;
        
        // TODO: エフェクト用クラスを作ってそちらに委譲したい
        _skillEffect.SetActive(true);

        _attackMode = true;
        await Awaitable.WaitForSecondsAsync(_attackDuration);
        _attackMode = false;
        
        _skillEffect.SetActive(false);
    }

    private void Shot(GameObject ball)
    {
        Rigidbody ball_rb = ball.GetComponent<Rigidbody>();
        Vector3 v = (ball.transform.position - transform.position).normalized;
        ball_rb.linearVelocity = v * 9.0f;
    }

    // public void Touch()
    // {
    //     if (SceneManager.GetActiveScene().name != "Easy_1" && SceneManager.GetActiveScene().name != "Easy_1_4")
    //     {
    //         player.SendMessage("PushAttack");
    //     }
    // }
}