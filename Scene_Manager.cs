using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene_Manager : MonoBehaviour
{

    public void Start_Game()
    {

        SceneManager.LoadScene(1);
    }
    public void Exit()
    {
        Application.Quit();
    }
}
