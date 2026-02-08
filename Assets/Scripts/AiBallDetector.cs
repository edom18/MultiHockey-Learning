using UnityEngine;

/// <summary>
/// AI Player 向けのボール検知システム
/// コライダを介してボールを登録する
/// </summary>
public class AiBallDetector : MonoBehaviour
{
    [SerializeField] private AiPlayer _aiPlayer;
    
    #region ### MonoBehaviour Events ###

    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.CompareTag("Ball"))
        {
            _aiPlayer.AddBall(col.gameObject);
        }
    }

    void OnTriggerExit(Collider col)
    {
        if (col.gameObject.CompareTag("Ball"))
        {
            _aiPlayer.RemoveBall(col.gameObject);
        }
    }

    #endregion ### MonoBehaviour Events ###
}