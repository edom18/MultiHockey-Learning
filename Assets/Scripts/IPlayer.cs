using System;
using UnityEngine;

// 1は手前,2は奥,3は左側,4は右側
public enum PlayerPosition
{
    Temae = 1,
    Oku = 2,
    Hidari = 3,
    Migi = 4
}

public enum MoveType
{
    Yoko,
    Tate
}

public interface IPlayer
{
    Action<Vector3> OnMove { get; set; }
    Action OnAttack { get; set; }
    bool IsAttackMode { get; set; }
    float MoveSpeed { get; set; }
    PlayerPosition PlayerPosition { get; set; }
    MoveType MoveType { get; set; }
}
