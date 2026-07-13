using UnityEngine;
using UnityEngine.UI;

public class GhostHealth : MonoBehaviour
{
    public static GhostHealth Instance;
    [Header("UI")]
    [SerializeField] private Image hpBar;
    [SerializeField] private Image ghostBar;

    [Header("설정")]
    [SerializeField] private float ghostDelay = 0.6f;   // 잔상 시작까지 대기 시간
    [SerializeField] private float ghostSpeed = 2.5f;   // 잔상 줄어드는 속도

    private float maxHp;
    private float currentHp;
    private float ghostValue;      // 잔상 바의 현재 fillAmount
    private float delayTimer;      // 대기 타이머
    private bool isDelaying;       // 대기 중 여부
    public void Awake()
    {
        Instance = this;
    }
    public void Init(float max)
    {
        maxHp = max;
        currentHp = max;
        ghostValue = 1f;
        hpBar.fillAmount = 1f;
        ghostBar.fillAmount = 1f;
    }

    // 데미지 받을 때 호출
    public void TakeDamage(float amount)
    {
        currentHp = Mathf.Max(0f, currentHp - amount);
        hpBar.fillAmount = currentHp / maxHp;

        // 잔상 대기 타이머 리셋
        delayTimer = ghostDelay;
        isDelaying = true;
    }

    private void Update()
    {
        if (!isDelaying) return;

        // 대기 시간 소진
        if (delayTimer > 0f)
        {
            delayTimer -= Time.deltaTime;
            return;
        }

        // 잔상 바를 현재 HP 바까지 서서히 감소
        float target = hpBar.fillAmount;
        if (ghostValue > target)
        {
            ghostValue = Mathf.MoveTowards(ghostValue, target, ghostSpeed * Time.deltaTime);
            ghostBar.fillAmount = ghostValue;
        }
        else
        {
            ghostValue = target;
            ghostBar.fillAmount = ghostValue;
            isDelaying = false;
        }
    }
}