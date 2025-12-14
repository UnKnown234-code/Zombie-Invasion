using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Player : MonoBehaviour
{
    int hit_points;
    [SerializeField] GameObject Defeat_Panel;

    [SerializeField] Text Health_points;
    private void Start()
    {
        hit_points = 3;
        Update_Health();
        Defeat_Panel.SetActive(false);
    }

    public void damage()
    {
        if (hit_points > 1)
        {
            hit_points--;
            Update_Health();
        }
        else
        {
            Defeat_Panel.SetActive(true);
          Cursor.lockState = CursorLockMode.Confined;

        }
    }

    void Update_Health()
    {
        Health_points.text = "Hit Points: " + hit_points;
    }
}
