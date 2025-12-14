using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera_Shake : MonoBehaviour
{
    public static Camera_Shake instance;

    [SerializeField] float shake_magnitude;
    [SerializeField] float shake_duration;
     Vector2 shake_offset;
    Vector2 intialposition;
    void Start()
    {

        if(instance == null)
        {
            instance = this;
        }
        intialposition = transform.localPosition;
    }

    void Update()
    {
       

      

       
    }

    public void shake_coroutine()
    {
        StartCoroutine(shake());
    }

  


    IEnumerator shake()
    {
        float Xoofset = Random.Range(-1f, 1f) * shake_magnitude;
        float Yoofset = Random.Range(-1f, 1f) * shake_magnitude;
        shake_offset = new Vector2(Xoofset, Yoofset);

        float elipsed = 0;

        while (elipsed < shake_duration)
        {
            transform.localPosition = intialposition + shake_offset;
            elipsed += Time.deltaTime;
            yield return null;

        }
        transform.localPosition = intialposition;
    }
}
