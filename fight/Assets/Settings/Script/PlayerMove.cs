using UnityEngine;


public class PlayerMove : MonoBehaviour
{
    public bool isright = true;
    // 조작키 설정
    [SerializeField] private PlayerHealth hp;
    [SerializeField] private Punch pd;
   
    public KeyCode jumpKey = KeyCode.W;
    public KeyCode leftKey = KeyCode.A;
    public KeyCode rightKey = KeyCode.D;
    private float jumppower;
    [SerializeField] private Player1 p1;
    [SerializeField] private Player2 p2;
    [SerializeField] private int code_player;
    // 이동 및 제한 설정
    private float moveSpeed;
   
    public float minX, maxX; 
    //  배경 밖으로 못 나가게 제한하는 벽 좌표

    private bool isGrounded = true;
    private Animator anim;
    private Rigidbody2D rb;
    
    private SpriteRenderer spriteRenderer; //  좌우 뒤집기용 컴포넌트

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>(); //  시작할 때 컴포넌트 가져오기

        moveSpeed = 10f;
        jumppower = 7f;
    }
    public void Setting()
    {
        Debug.Log("함수실행");
        if (code_player == 1)
        {
            Debug.Log($"[Setting] 플레이어 1 조건 진입. p1.code 번호: {p1.code}");
            switch (p1.code)
            {
                case 1:
                    {
                        moveSpeed = 10;
                        jumppower = 7;
                        hp.maxHP = 250;
                        pd.punchDamage = 20;
                        Debug.Log("★ [성공] 플레이어1 - 케이스 1 적용 완료!");
                        break;
                    }
                case 2:
                    {
                        moveSpeed = 10;
                        jumppower = 7;
                        hp.maxHP = 350;
                        pd.punchDamage = 15;
                        break;
                    }
                case 3:
                    {
                        moveSpeed = 10;
                        jumppower = 7;
                        hp.maxHP = 280;
                        pd.punchDamage = 15;

                        break;
                    }
                case 4:
                    {
                        moveSpeed = 20;
                        jumppower = 7;
                        hp.maxHP = 280;
                        break;
                    }
            }
            hp.ResetHP();
        }
        if (code_player == 2)
        {
            switch (p2.code)
            {
                case 1:
                    {
                        moveSpeed = 10;
                        jumppower = 7;
                        hp.maxHP = 250;
                        pd.punchDamage = 20;

                        break;
                    }
                case 2:
                    {
                        moveSpeed = 10;
                        jumppower = 7;
                        hp.maxHP = 350;
                        pd.punchDamage = 15;
                        break;
                    }
                case 3:
                    {
                        moveSpeed = 10;
                        jumppower = 7;
                        hp.maxHP = 280;
                        pd.punchDamage = 15;

                        break;

                    }
                case 4:
                    {
                        moveSpeed = 20;
                        jumppower = 7;
                        hp.maxHP = 280;
                        break;
                    }
            }
        }
        hp.ResetHP();
    }

    void Update()
    {
       
        // 1. 좌우 이동 및 애니메이션 처리
        float moveInput = 0f;
        anim.SetFloat("MoveSpeed", 0f); // 기본 상태는 멈춤

        if (Input.GetKey(rightKey))
        {
            moveInput = 1f;
            isright = true;
            anim.SetFloat("MoveSpeed", 1f); // 걷기 애니메이션 
            spriteRenderer.flipX = false;   // 오른쪽 보기
        }
        else if (Input.GetKey(leftKey))
        {
            moveInput = -1f;
            isright = false;
            anim.SetFloat("MoveSpeed", 1f); // 걷기 애니메이션 
            spriteRenderer.flipX = true;    // 왼쪽 보기 (이미지 뒤집기)
        }

       
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);//이동로직

        // 2. 점프로직
        if (Input.GetKeyDown(jumpKey) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumppower);
            isGrounded = false;

            if (anim != null)
            {
                anim.SetTrigger("doJump");
                anim.SetBool("isGrounded", false);
            }
        }

        // 3. 맵 밖으로 못 나가가게
        float xPos = Mathf.Clamp(transform.position.x, minX, maxX);
        transform.position = new Vector2(xPos, transform.position.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;

            if (anim != null)
            {
                anim.SetBool("isGrounded", true);//바닥에닿아있으면 참으로바꿈
            }
        }
    }

     
}
