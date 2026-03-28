using UnityEngine;

public class Mallet : MonoBehaviour, IMallet
{
    [SerializeField] private AudioClip[] _clips;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private float _speed = 5.0f;

    #region ### MonoBehaviour Events ###

    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.tag == "Ball")
        {
            PlayHitSe();
        }
    }

    #endregion ### MonoBehaviour Events ###

    private void PlayHitSe()
    {
        _audioSource.clip = _clips[0];
        _audioSource.Play();
    }

    #region ### IMallet Interface ###

    public float Speed => _speed;

    public void Move(Vector2 moveDelta)
    {
        transform.position += new Vector3(moveDelta.x, 0, moveDelta.y);

        // NOTE: 端の確認は別の仕組みで解決したいが、いったんフォーカス外なのでハードコードしておく
        if (transform.position.x <= 1.8f)
        {
            transform.position = new Vector3(1.8f, transform.position.y, transform.position.z);
        }

        if (transform.position.x >= 8.2f)
        {
            transform.position = new Vector3(8.2f, transform.position.y, transform.position.z);
        }
    }

    #endregion ### IMallet Interface ###
}