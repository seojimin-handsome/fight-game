using UnityEngine;
using UnityEngine.SceneManagement; 

public class MainMenuManager : MonoBehaviour
{
    public void GoToBattle()
    {
       
        SceneManager.LoadScene("Battle");

    }
}