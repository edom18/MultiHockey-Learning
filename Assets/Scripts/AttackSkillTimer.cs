using System;

/// <summary>
/// アタックスキルのタイマー管理
/// </summary>
public class AttackCooldownTimer
{
    public event Action OnReadyEvent;

    private readonly float _coolTime = 5f;
    private float _leftTime;
    private bool _isReady = false;

    public bool IsCooling => _leftTime > 0;

    public AttackCooldownTimer(float coolTime = 5f)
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