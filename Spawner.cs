using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject zombie;
    [SerializeField] float x_max;
    [SerializeField] float x_min;
    [SerializeField] float z_max;
    [SerializeField] float z_min;
    [SerializeField] float y_position;

    int max_zombies;
    // Start is called before the first frame update
    void Start()
    {
        max_zombies = Random.Range(10, 15);
        if (EventManager.Instance != null) 
        {
            EventManager.Instance.Remaining_enemies(max_zombies);
        }
        

        for (int i = 0; i < max_zombies; i++)
        {

            float x_pos = Random.Range(x_min, x_max);
            float z_pos = Random.Range(z_min, z_max);

            Instantiate(zombie, new Vector3(x_pos, y_position, z_pos), Quaternion.identity);

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
