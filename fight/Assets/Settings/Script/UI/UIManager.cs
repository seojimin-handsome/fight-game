using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
   
    public static UIManager Instance;
    [SerializeField] private GameObject star_Btn;
    [SerializeField] private GameObject pennel;
    public bool player_ready1 = false;
    public bool player_ready2 = false;
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        star_Btn.SetActive(false);
        Time.timeScale = 0;
      

    }

    public void Player_Ready1()
    {
        player_ready1 = true;
        if(player_ready2)
        {
            star_Btn.SetActive(true);
        }
    }

    public void Player_Ready2()
    {

        player_ready2 = true;
        if (player_ready2)
        {
            star_Btn.SetActive(true);
        }
    }

    public void Start_Game()
    {
       pennel.SetActive(false);
                    Time.timeScale = 1;
        
        
        
    }



   
}
