using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public Camera cam;
    public float fireRate = 10f;
    private float timeBetShots = 0;
    public GameObject impactEffect;
    public float Gun_range;
    public GameObject zombie_imapctEffect;

    enemy Enemy;

    AudioSource Gs;
    

   
    public ParticleSystem flash;

    private void Start()
    {
        Gs = GetComponent<AudioSource>();
        enemy Enemy = GetComponent<enemy>();
    }
    // Update is called once per frame
    void Update()
    {

        Debug.DrawRay(cam.transform.position, cam.transform.forward, Color.white);
        if (Input.GetButton("Fire1") && Time.time >=timeBetShots)
        {
            timeBetShots = Time.time + 1f / fireRate;
           

            shoot();
            
        }
        
        
        
    }
    void shoot()
    {

        RaycastHit hit;
        flash.Play();
        Gs.Play();
        Camera_Shake.instance.shake_coroutine();
        if (Physics.Raycast(cam.transform.position, cam.transform.forward,out hit,Gun_range))
        {

            if (hit.collider.CompareTag("Enemy"))
            {
                if (Enemy == null)
                {
                    Enemy = hit.collider.GetComponent<enemy>();
                }
                Enemy.Bullet_Hit();
                Debug.DrawRay(cam.transform.position, cam.transform.forward * 40, Color.red);
                Debug.Log("Enemy HIT");
                GameObject blood = Instantiate(zombie_imapctEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(blood, 0.3f);
            }
            else
            {
                GameObject g = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(g, 0.1f);
            }



        }
       
    }
}
