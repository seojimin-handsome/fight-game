
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerTelpo : MonoBehaviour
{
    [SerializeField] private Player1 p1;
    [SerializeField] private Player2 p2;
    [SerializeField] private int code;
    private void Awake()
    {
        //playerMovement1 = GetComponent<PlayerMove>();
        //playerMovement2 = GetComponent<PlayerMove>();
    }
    [SerializeField] private PlayerMove playerMovement1;
    [SerializeField] private PlayerMove playerMovement2;
    public AudioSource skillsound;
    private float coolTIme = 5f;
    private float elapsedTime1 = 0f;
    private float elapsedTime2 = 0f;

    private void Start()
    {
        elapsedTime1 = coolTIme;
        elapsedTime2 = coolTIme;
    }
    private void Update()
    {
        if(code==1)
        {
            if (p1.code == 3)
            {
                elapsedTime1 += Time.deltaTime;
                if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
                {
                    if (playerMovement1.isright && elapsedTime1 >= coolTIme)
                    {
                        gameObject.transform.position += new Vector3(5, 0, 0);
                        elapsedTime1 = 0f;
                        skillsound.Play();
                    }
                    else if (!playerMovement1.isright && elapsedTime1 >= coolTIme)
                    {
                        gameObject.transform.position += new Vector3(-5, 0, 0);
                        elapsedTime1 = 0f;
                        skillsound.Play();
                    }
                }
            }
        }
        
        if(code==2)
        {
            if (p2.code == 3)
            {
                elapsedTime2 += Time.deltaTime;
                if (Keyboard.current.downArrowKey.wasPressedThisFrame)
                {
                    if (playerMovement2.isright && elapsedTime2 >= coolTIme)
                    {
                        gameObject.transform.position += new Vector3(5, 0, 0);
                        elapsedTime2 = 0f;
                        skillsound.Play();
                    }
                    else if (!playerMovement2.isright && elapsedTime2 >= coolTIme)
                    {
                        gameObject.transform.position += new Vector3(-5, 0, 0);
                        elapsedTime2 = 0f;
                        skillsound.Play();
                    }
                }
            }
        }
        
    }
}
