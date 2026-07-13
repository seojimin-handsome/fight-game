using UnityEngine;

public class Playermove : MonoBehaviour
{
   
    
    // 인스펙터에서 플레이어마다 다르게 설정할 조작키
    public KeyCode leftKey;
    public KeyCode rightKey;

    public float moveSpeed = 5f; // 이동 속도
    public float minX, maxX;     // 배경의 왼쪽 끝과 오른쪽 끝 좌표

    private Animator anim;
    private SpriteRenderer spriteRenderer;



    void Start()
    {
        // 게임 시작 시 컴포넌트들을 찾아서 저장
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // 1. 기본 상태
        anim.SetFloat("MoveSpeed", 0f);

        // 2. 오른쪽 키를 누를 때
        if (Input.GetKey(rightKey))
        {
            transform.Translate(moveSpeed * Time.deltaTime, 0, 0); // 오른쪽으로 이동
            anim.SetFloat("MoveSpeed", 1f); // 걷기 애니메이션 켜기
            spriteRenderer.flipX = false;   // 정면(오른쪽) 보기
        }
        // 3. 왼쪽 키를 누를 때
        else if (Input.GetKey(leftKey))
        {
            transform.Translate(-moveSpeed * Time.deltaTime, 0, 0); // 마이너스(-)로 왼쪽 이동
            anim.SetFloat("MoveSpeed", 1f); // 걷기 애니메이션 켜기
            spriteRenderer.flipX = true;    // 왼쪽으로 뒤집기
        }

        // 4. 배경 밖으로 못 나가게 가두기
        float xPos = Mathf.Clamp(transform.position.x, minX, maxX); //플레이어의 좌우위치를 minX,maxX 밖으로 못나가게 제한
        transform.position = new Vector2(xPos, transform.position.y);

      

    }
}