using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private AudioClip _clip;
    
    private AudioSource _source;

    #region ### MonoBehaviour Events ###

    private void Start()
    {
        _source = GetComponent<AudioSource>();
        _source.clip = _clip;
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