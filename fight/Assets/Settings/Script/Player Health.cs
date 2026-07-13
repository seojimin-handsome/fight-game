using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public float maxHP;
    private float currentHP;
    public Image hpBarFill;
    public float fillSpeed = 5f;
    private Coroutine hpCoroutine;

    //  넉백을 위해 추가된 변수들
    private Rigidbody2D rb;
    public float knockbackForce = 20f; // 튕겨나가는 힘의 세기
    public void Set()
    {

    }
    void Die()
    {
        GameManager.Instance.ReportDeath(gameObject);
    }

    public void ResetHP()
    {
        currentHP = maxHP;
        if (hpBarFill != null) hpBarFill.fillAmount = 1f;
    }
    void Start()
    {
        currentHP = maxHP;
        if (hpBarFill != null) hpBarFill.fillAmount = 1f;

    
        rb = GetComponent<Rigidbody2D>();
    }

    //  매개변수에 공격자의 X 좌표 추가
    public void TakeDamage(float damage, float attackerX)
    {
        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;

        if (hpCoroutine != null) StopCoroutine(hpCoroutine);
        hpCoroutine = StartCoroutine(SmoothHPDecrease());

        // 넉백코드
        if (rb != null)
        {
            // 공격자가 나보다 왼쪽에 있으면 오른쪽(1), 오른쪽에 있으면 왼쪽(-1)으로 방향 결정
            float direction = transform.position.x > attackerX ? 1f : -1f;

            // 순간적으로 기존 속도를 0으로 리셋
            rb.linearVelocity = Vector2.zero;

            // 대각선 위 방향으로 튕겨내기 (오른쪽/왼쪽 힘(20), 위로 뜨는 힘 3)
            rb.AddForce(new Vector2(direction * knockbackForce, 3f), ForceMode2D.Impulse);

            PlayerMove moveScript = GetComponent<PlayerMove>();
            if (moveScript != null)
            {
                StartCoroutine(KnockbackControl(moveScript));
            }

        }
        if (currentHP <= 0) Die();

    }

    IEnumerator KnockbackControl(PlayerMove moveScript)
    {
        moveScript.enabled = false; //이동 스크립트 끄기

        yield return new WaitForSeconds(0.2f); // 0.2초 대기

        moveScript.enabled = true;  // 이동 스크립트 다시 켜기
    }


    IEnumerator SmoothHPDecrease()
    {
        yield return new WaitForSeconds(0.2f);
        float targetFill = currentHP / maxHP;
        while (Mathf.Abs(hpBarFill.fillAmount - targetFill) > 0.001f)
        {
            hpBarFill.fillAmount = Mathf.Lerp(hpBarFill.fillAmount, targetFill, Time.deltaTime * fillSpeed);
            yield return null;
        }
        hpBarFill.fillAmount = targetFill;
    }

  
}