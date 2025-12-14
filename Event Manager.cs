using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance;

    int Enemies_Left;

    [SerializeField] private Text total_enemies;

    [SerializeField] GameObject victory_Panel;
    [SerializeField] GameObject Defeat_Panel;

    private void Awake()
    {
        Time.timeScale = 1;
    }
    void Start()
    {
        victory_Panel.SetActive(false);
        Defeat_Panel.SetActive(false);

        if(Instance == null)
        {
            Instance = this;
        }
      
        update_UI();
    }

    
    void Update()
    {
        if(Enemies_Left <= 0)
        {
            victory_Panel.SetActive(true);
        }
        
    }
  

   public void Remaining_enemies(int count)
    {
        Enemies_Left = count;
        update_UI() ;
       
    }
    public void Enemy_Dead()
    {
        Enemies_Left = Enemies_Left-1;
        update_UI() ;
    }

    void update_UI()
    {
        total_enemies.text = "Enemies Left: " + Enemies_Left;
    }

  
    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void Exit()
    {
        Application.Quit();
    }
}
