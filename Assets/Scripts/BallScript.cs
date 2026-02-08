using UnityEngine;

public class BallScript : MonoBehaviour
{
    // Rigidbody rb;
    private AudioSource source;
    public AudioClip clip;

    private void Start()
    {
        // rb = GetComponent<Rigidbody>();
        source = GetComponent<AudioSource>();
        source.clip = clip;
    }

    // void OnTriggerStay(Collider col)
    // {
    //     if (col.gameObject.tag == "Attack")
    //     {
    //         // col.gameObject.SendMessage("Shot", this.gameObject);
    //         // col.gameObject.SendMessage("Touch");
    //     }
    // }

    void OnTriggerEnter(Collider col)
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

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Ball"))
        {
            source.Play();
        }
    }
}