using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class AttackScript : MonoBehaviour
{
    public bool attackmode;
    public GameObject player;

    public void Shot(GameObject ball)
    {
        Rigidbody ball_rb = ball.GetComponent<Rigidbody>();
        if (attackmode)
        {
            Vector3 v = (ball.transform.position - transform.position).normalized;
            ball_rb.linearVelocity = v * 9.0f;
        }
    }

    public void Touch()
    {
        if (SceneManager.GetActiveScene().name != "Easy_1" && SceneManager.GetActiveScene().name != "Easy_1_4")
        {
            player.SendMessage("PushAttack");
        }
    }
}