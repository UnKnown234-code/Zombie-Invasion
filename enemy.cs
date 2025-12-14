using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class enemy : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] float speed;
    [SerializeField] int hit_points;
    int hit_count;

    Animator anim;

    AudioSource ads;


    NavMeshAgent nm;

    Transform Target;

    Player Player_script;
    public float attackRange;

    public enum AIstate { idel, chase, attack, die };

    public AIstate aistate = AIstate.idel;
    //public float moveSpeed;
    void Start()
    {
        //transform.Translate(0, 0,moveSpeed );
        hit_count = 0;
        anim = GetComponent<Animator>();
        nm = GetComponent<NavMeshAgent>();
        ads = GetComponent<AudioSource>();


        if (Target == null)
        {
            Target = GameObject.FindGameObjectWithTag("Player").transform;
        }
        StartCoroutine(Think());
    }

 

    public void Bullet_Hit()
    {

        hit_count++;

    }
    IEnumerator Think()
    {
        while (true)
        {
            switch (aistate)
            {
                case AIstate.idel:

                    float dist = Vector3.Distance(transform.position, Target.position);
                    if (dist < attackRange)
                    {
                        ads.PlayOneShot(ads.clip);
                        aistate = AIstate.chase;

                    }
                    if (hit_count >= hit_points)
                    {
                        aistate = AIstate.die;
                    }
                    anim.SetBool("Run", false);
                    nm.SetDestination(transform.position);
                    break;

                case AIstate.chase:
                    float distance = Vector3.Distance(transform.position, Target.position);
                    if (distance > attackRange)
                    {
                        aistate = AIstate.idel;
                      
                    }
                    if (hit_count >= hit_points)
                    {
                        aistate = AIstate.die;
                        if (EventManager.Instance != null)
                        {
                            EventManager.Instance.Enemy_Dead();
                        }
                    }
                  
                    anim.SetBool("Run", true);
                    nm.SetDestination(Target.position);
                    if (!ads.isPlaying)
                    {
                        ads.PlayOneShot(ads.clip);
                    }
                    break;

                case AIstate.die:
                
                    anim.SetTrigger("Die");
                    Destroy(gameObject, 0.7f);
                 
                    break;

                default:
                    break;

            }
            yield return null;
        }
        
    }
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Player_script == null)
            {
                Player_script = collision.gameObject.GetComponent<Player>();
                Debug.Log("Player hit");
                StartCoroutine(damage());
            }
        }
    }

    IEnumerator damage()
    {
        Player_script.damage();
        yield return new WaitForSeconds(2.5f);
    }



}
