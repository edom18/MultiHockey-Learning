using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ManualPlayer : MonoBehaviour, IPlayer
{
    public Action<Vector3> OnMove { get; set; }
    public Action OnAttack { get; set; }
    public bool IsAttackMode { get; set; }
    public float MoveSpeed => 5f;
    public PlayerPosition PlayerPosition => PlayerPosition.Temae;
    public MoveType MoveType => MoveType.Yoko;

    public void Move(InputAction.CallbackContext context)
    {
        var axis = context.ReadValue<Vector2>();

        if (MoveType == MoveType.Yoko)
        {
            OnMove?.Invoke(new Vector3(axis.x, 0, 0));
        }
        else
        {
            OnMove?.Invoke(new Vector3(0, 0, axis.y));
        }
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnAttack?.Invoke();
        }
    }
}
