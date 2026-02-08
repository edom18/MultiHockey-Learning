using UnityEngine;

public class BallScript : MonoBehaviour
{
    private AudioSource _source;
    
    public AudioClip clip;

    #region ### MonoBehaviour Events ###

    private void Start()
    {
        _source = GetComponent<AudioSource>();
        _source.clip = clip;
    }

    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Ball"))
        {
            _source.Play();
        }
    }

    #endregion ### MonoBehaviour Events ###
}