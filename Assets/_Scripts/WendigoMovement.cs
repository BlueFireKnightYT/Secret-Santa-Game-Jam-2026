using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

enum attackState
{
    Roam,
    Stare,
    Attack
}

public class WendigoMovement : MonoBehaviour
{
    
    private GameObject player;
    private Rigidbody rb;
    private Collider coll;
    private attackState state = attackState.Roam;

    public float stareDistance = 15;
    public float soundDistance = 15;
    public float retreatDistance = 7;
    public float moveSpeed = 7;

    public GameObject roamPlayer;
    public AudioClip[] clips;
    private AudioSource source;

    private Animator animator;
    private bool running = false;
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        source = roamPlayer.GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        coll = GetComponent<Collider>();
        
        StartCoroutine(Roam());
        
        Despawn();
        
        StartCoroutine(StareCooldown());
    }

    private void Update()
    {
        if(!running)
            transform.LookAt(player.transform);
    }
    
    private void FixedUpdate()
    {
        if (state == attackState.Stare)
        {
            if(Vector3.Distance(transform.position, player.transform.position) < retreatDistance)
            {
                if (!running)
                {
                    transform.Rotate(0, 180, 0);
                    running = true;
                    animator.SetBool("Moving", true);

                    rb.isKinematic = true;
                    coll.enabled = false;
                }
            }
        }

        if (running)
        {
            transform.position += transform.forward * moveSpeed * Time.deltaTime;

            if (Vector3.Distance(transform.position, player.transform.position) > retreatDistance + 20)
            {
                rb.isKinematic = false;
                coll.enabled = true;
                Despawn();
                running = false;
                animator.SetBool("Moving", false);
                state = attackState.Roam;
                StartCoroutine(StareCooldown());
            }
        }
    }

    Vector3 GetRandomDistance(float distance)
    {
        Vector2 ranDis = Random.onUnitCircle * distance;
        Vector3 ranPos = player.transform.position + new Vector3(ranDis.x, 0f, ranDis.y);

        return ranPos;
    }
    
    void Stare()
    {
        Vector3 ranPos = GetRandomDistance(stareDistance);
        transform.position = new Vector3(ranPos.x, 1f, ranPos.z);
    }

    void Despawn()
    {
        transform.position = new Vector3(0, -6, 0);
        transform.rotation = Quaternion.identity;
    }
    
    public IEnumerator Roam()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(25, 40));
            
            if (state == attackState.Stare)
            {
                roamPlayer.transform.position = transform.position;
            }
            else if(state == attackState.Roam)
            {
                roamPlayer.transform.position = GetRandomDistance(soundDistance);
            }
            
            if(state != attackState.Attack)
                source.PlayOneShot(clips[Random.Range(0, clips.Length)]);
        }
    }

    public IEnumerator StareCooldown()
    {
        yield return new WaitForSeconds(Random.Range(40, 65));
        state = attackState.Stare;
        Stare();
    }
}
