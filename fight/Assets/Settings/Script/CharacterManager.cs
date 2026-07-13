using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance;

    // 인스펙터에서 프리팹들을 등록
    public GameObject[] characterPrefabs;

    // 1P와 2P가 최종 선택한 캐릭터의 인덱스 번호 (-1은 아직 안 골랐다는 뜻)
    public int player1SelectedIdx = -1;
    public int player2SelectedIdx = -1;

    void Awake()
    {
        // 씬이 바뀌어도 이 오브젝트와 데이터는 유지
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}