using System.Collections.Generic;
using UnityEngine;

public class AnimAndFootsteps : MonoBehaviour
{
    public List<AudioClip> snowFootsteps = new List<AudioClip>();
    public List<AudioClip> woodFootsteps = new List<AudioClip>();

    public Transform rayStart;
    public float maxRayDistance;

    RaycastHit hit;

    AudioSource source;
    Animator animator;
    Rigidbody rb;

    bool isMoving = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if(rb.linearVelocity.magnitude >= 0.5)
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }


        if (isMoving)
        {
            animator.speed = 1;
        }
        else
        {
            animator.speed = 0;
        }
    }

    public void PlayFootstep()
    {
        bool hasHit = Physics.Raycast(rayStart.position, Vector3.down, out hit, maxRayDistance);

        if(hasHit)
        {
            source.pitch = 1f + Random.Range(-.1f, .1f);
            if (hit.transform.CompareTag("WoodFloor"))
            {
                source.PlayOneShot(woodFootsteps[Random.Range(0, woodFootsteps.Count)]);
            }
            else
            {
                source.PlayOneShot(snowFootsteps[Random.Range(0, snowFootsteps.Count)]);
            }
        }
    }
}
