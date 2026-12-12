using System.Collections;
using UnityEngine;

public class PlayWind : MonoBehaviour
{
    private AudioSource source;

    public AudioClip clip;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source = GetComponent<AudioSource>();

        StartCoroutine(soundLoop());
    }

    private IEnumerator soundLoop()
    {
        while (true)
        {
            source.PlayOneShot(clip);
            yield return new WaitForSeconds(Random.Range(29, 32));

            source.pitch = 1f + Random.Range(-.1f, .1f);
        }
    }
}
