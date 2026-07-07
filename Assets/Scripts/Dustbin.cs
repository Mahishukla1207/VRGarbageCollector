using UnityEngine;

public class Dustbin : MonoBehaviour
{
    public GarbageType acceptedType;

     public AudioClip correctSound;
    public AudioClip wrongSound;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Garbage garbage = other.GetComponent<Garbage>();

        if (garbage == null) return;

        if (garbage.type == acceptedType)
        {
            // Debug.Log("Correct Bin!");
            audioSource.PlayOneShot(correctSound);
            ScoreManager.Instance.AddScore(1);
        }
        else
        {
            audioSource.PlayOneShot(wrongSound);
            ScoreManager.Instance.AddScore(-1);

        }

        Destroy(other.gameObject);
    }
}
