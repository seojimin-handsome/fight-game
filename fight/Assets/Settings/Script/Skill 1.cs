using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Prefabsskill : MonoBehaviour
{
    public Transform FirePoint;
    [SerializeField] private Prefabsskill SkillV1Prefab;
    [SerializeField] private PlayerMove playerMovement;


    public Animator anim;
    public Rigidbody2D rigid;
    public float skillspeed = 5;
    public Vector2 skillDir;

    void Start()
    {
        Debug.Log("생성됨: " + gameObject.name);
        Destroy(gameObject, 3f);
    }

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
    }
    private void OnEnable()
    {
        anim.SetBool("sk1", true);
    }
    public void Init(Vector2 dir)
    {
        skillDir = dir;
        rigid.linearVelocity = skillDir * skillspeed;
        
        Destroy(gameObject, 3f);
    }
    private void Update()
    {
        float moveDir = Input.GetAxisRaw("Horizontal");

        if (moveDir > 0)
        {
            playerMovement.isright = true;
        }
        else if (moveDir < 0)
        {
            playerMovement.isright = false;
        }
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Prefabsskill skill = Instantiate(SkillV1Prefab, FirePoint.position, FirePoint.rotation);
            skill.Init(playerMovement.isright ? Vector2.right : Vector2.left);
            Destroy(gameObject, 3f);
        }
    }

}
