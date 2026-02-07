using UnityEngine;

public class Mallet : MonoBehaviour, IMallet
{
    public void Move(Vector2 moveDelta)
    {
        transform.position += new Vector3(moveDelta.x, 0, moveDelta.y);
    }
}
