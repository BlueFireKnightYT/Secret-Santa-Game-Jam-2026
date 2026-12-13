using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class W_Footsteps : MonoBehaviour
{
    public AudioSource source;
    
    public List<AudioClip> snowFootsteps = new List<AudioClip>();

    public void PlayFootstep()
    {
            source.pitch = 1.5f + Random.Range(-.1f, .1f);
            
            source.PlayOneShot(snowFootsteps[Random.Range(0, snowFootsteps.Count)]);
    }
}
