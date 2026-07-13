using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Animator anim;
    private GameObject player; // 플레이어를 한 번만 찾아두기 위한 변수

    public static Enemy instance;

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        anim = GetComponent<Animator>();

        // 시작할 때 "Player" 태그가 붙은 오브젝트를 딱 한 번 찾아서 기억한다
        player = GameObject.FindWithTag("Player");
    }

    void Update()
    {



        if (player != null)
        {
            // 플레이어가 나보다 왼쪽에 있다면?
            if (player.transform.position.x < transform.position.x)
            {
                GetComponent<SpriteRenderer>().flipX = true; // 왼쪽 보기
            }
            else // 플레이어가 나보다 오른쪽에 있다면?
            {
                GetComponent<SpriteRenderer>().flipX = false; // 오른쪽 보기
            }
        }
    }

    // 플레이어가 공격했을 때 이 함수를 호출
    public void GetHit()
    {

        if (anim != null)
        {

            anim.SetTrigger("Hit");
        }
    }
}