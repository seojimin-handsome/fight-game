using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerHealth player1;
    public PlayerHealth player2;

    public Text roundText;
    public Text resultText;
    public GameObject resultPanel;

    // 각 플레이어 시작 위치 (Inspector에서 자동 저장됨)
    private Vector3 p1StartPos;
    private Vector3 p2StartPos;

    private int p1Score = 0;
    private int p2Score = 0;
    private int round = 1;
    private bool roundOver = false;

    void Awake()
    {
        Instance = this;
        // 시작 위치 저장
        p1StartPos = player1.transform.position;
        p2StartPos = player2.transform.position;

        if (resultPanel != null) resultPanel.SetActive(false);
        if (roundText != null) roundText.text = "Round 1";
    }

    public void ReportDeath(GameObject deadPlayer)
    {
        if (roundOver) return;
        roundOver = true;

        if (deadPlayer == player1.gameObject)
            p2Score++;
        else
            p1Score++;

        if (p1Score >= 2)
        {
            SetPlayersMovement(false);
            resultPanel.SetActive(true);      // 직접 호출
            resultText.text = "Player 1 승리!";
            Time.timeScale = 0;
        }
        else if (p2Score >= 2)
        {
            SetPlayersMovement(false);
            resultPanel.SetActive(true);      // 직접 호출
            resultText.text = "Player 2 승리!";
            Time.timeScale = 0;
        }
        else
            StartCoroutine(NextRoundRoutine());
    }

    IEnumerator NextRoundRoutine()
    {
        // 플레이어 이동 막기
        SetPlayersMovement(false);

        yield return new WaitForSeconds(2f);

        // 위치 리셋 + 체력 리셋
        player1.transform.position = p1StartPos;
        player2.transform.position = p2StartPos;
        player1.ResetHP();
        player2.ResetHP();

        round++;
        if (roundText != null) roundText.text = "Round " + round;

        roundOver = false;

        // 플레이어 이동 다시 허용
        SetPlayersMovement(true);
    }

    IEnumerator ShowResult(string message)
    {
        Debug.Log("ShowResult 호출됨: " + message); // ← 추가
        Debug.Log("resultPanel: " + resultPanel);   // ← 추가
        // 플레이어 이동 막기
        SetPlayersMovement(false);

        yield return new WaitForSeconds(1f); // 1초 뒤에 결과 표시

        if (resultPanel != null) resultPanel.SetActive(true);
        if (resultText != null) resultText.text = message;

    
    }

    void SetPlayersMovement(bool enabled)
    {
        PlayerMove pm1 = player1.GetComponent<PlayerMove>();
        PlayerMove pm2 = player2.GetComponent<PlayerMove>();

        if (pm1 != null) pm1.enabled = enabled;
        if (pm2 != null) pm2.enabled = enabled;

        // 이동 막을 때 속도도 0으로
        if (!enabled)
        {
            Rigidbody2D rb1 = player1.GetComponent<Rigidbody2D>();
            Rigidbody2D rb2 = player2.GetComponent<Rigidbody2D>();
            if (rb1 != null) rb1.linearVelocity = Vector2.zero;
            if (rb2 != null) rb2.linearVelocity = Vector2.zero;
        }
    }
}