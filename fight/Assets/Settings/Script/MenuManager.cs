using UnityEngine;
using UnityEngine.SceneManagement; // 이 줄이 있어야 장면 전환이 된다

public class MenuManager : MonoBehaviour
{
    public void StartGame()
    {
        // "SampleScene"은 연습장 씬 이름

        SceneManager.LoadScene("SampleScene");
    }


    public void GoToMenu()
    {
        
        SceneManager.LoadScene("MainMenu");
    }


}