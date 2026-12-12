using System;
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
    private attackState state = attackState.Roam;

    public float stareDistance = 15;
    public float soundDistance = 15;

    public GameObject roamPlayer;
    public AudioClip[] clips;
    private AudioSource source;
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        source = roamPlayer.GetComponent<AudioSource>();
        Stare();
        StartCoroutine(Roam());
    }

    private void Update()
    {
        transform.LookAt(player.transform);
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
}
