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

    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "AI")
        {
            col.gameObject.SendMessage("Add", this.gameObject);
        }

        if (col.gameObject.tag == "AI3")
        {
            col.gameObject.SendMessage("Add", this.gameObject);
        }

        if (col.gameObject.tag == "AI4")
        {
            col.gameObject.SendMessage("Add", this.gameObject);
        }
    }

    void OnTriggerExit(Collider col)
    {
        if (col.gameObject.CompareTag("AI"))
        {
            col.gameObject.SendMessage("Remove", this.gameObject);
        }

        if (col.gameObject.tag == "AI3")
        {
            col.gameObject.SendMessage("Remove", this.gameObject);
        }

        if (col.gameObject.tag == "AI4")
        {
            col.gameObject.SendMessage("Remove", this.gameObject);
        }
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