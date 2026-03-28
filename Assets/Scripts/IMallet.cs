using UnityEngine;

/// <summary>
/// ホッケーのマレットを表現するインターフェース
/// </summary>
public interface IMallet
{
    float Speed { get; }
    void Move(Vector2 moveDelta);
}
