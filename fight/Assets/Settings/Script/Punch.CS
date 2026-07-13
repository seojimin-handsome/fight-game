using UnityEngine;



public class Punch : MonoBehaviour
{
    public float attackRange = 1.5f;
    public LayerMask enemyLayers;
    public float punchDamage = 10f;
    public KeyCode attackKey = KeyCode.Z;


    
    private Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();

    }

    void Update()
    {
        if (Input.GetKeyDown(attackKey))
        {
            PunchAction(); // 
        }
    }

    void PunchAction()
    {
        if (anim != null)
        {
            anim.SetTrigger("Punch");
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            PlayerHealth enemyHealth = enemy.GetComponent<PlayerHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(punchDamage, transform.position.x);


            }
            if (enemy.GetComponent<Enemy>() != null)
            {
                // 맞은대상이 샌드백이면 모션
                Debug.Log("타격성공"); //확인용
                Enemy.instance.GetHit();
            }
        }
    }
}