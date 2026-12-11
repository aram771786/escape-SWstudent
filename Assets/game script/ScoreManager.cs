
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    // ==========================================
    // 1. 점수 매니저 설정
    // ==========================================

    // 다른 스크립트에서도 점수 매니저에 접근할 수 있도록 설정
    public static ScoreManager Instance;

    // 현재 게임 점수
    public int currentScore = 0;

    // 화면에 표시할 TextMeshPro 텍스트
    public TMP_Text scoreText;


    // ==========================================
    // 2. 게임 시작
    // ==========================================

    void Awake()
    {
        // 점수 매니저가 없다면 현재 오브젝트를 등록
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            // 중복된 점수 매니저 제거
            Destroy(gameObject);
        }
    }


    void Start()
    {
        // 게임 시작 시 점수 초기화
        currentScore = 0;

        // 점수 텍스트 갱신
        UpdateScoreText();

        Debug.Log("ScoreManager 시작 완료!");
    }


    // ==========================================
    // 3. 점수 추가
    // ==========================================

    public void AddScore(int amount)
    {
        // 점수 추가 요청 확인
        Debug.Log("AddScore 호출됨! 획득 점수 : " + amount);

        // 현재 점수에 획득 점수 더하기
        currentScore += amount;

        // 현재 총점 출력
        Debug.Log("현재 총점 : " + currentScore);

        // 화면의 점수 텍스트 갱신
        UpdateScoreText();
    }


    // ==========================================
    // 4. 점수 텍스트 갱신
    // ==========================================

    public void UpdateScoreText()
    {
        // 텍스트가 연결되어 있는지 확인
        if (scoreText != null)
        {
            // 점수를 세 자리마다 쉼표를 넣어 표시
            scoreText.text = "SCORE : " + currentScore.ToString("N0");

            Debug.Log("텍스트 변경 완료!");
        }
        else
        {
            // 텍스트가 연결되지 않은 경우 오류 출력
            Debug.LogError(
                "ScoreText가 연결되지 않았습니다! Inspector를 확인하세요."
            );
        }
    }


    // ==========================================
    // 5. 점수 초기화
    // ==========================================

    public void ResetScore()
    {
        // 현재 점수를 0으로 초기화
        currentScore = 0;

        // 화면 갱신
        UpdateScoreText();

        Debug.Log("점수가 초기화되었습니다!");
    }
}
