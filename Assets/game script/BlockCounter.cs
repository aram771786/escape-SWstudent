
using UnityEngine;
using UnityEngine.SceneManagement;

public class BlockCounter : MonoBehaviour
{
    [Header("블록 밟기 설정")]

    // 목표로 하는 블록 개수
    public int targetBlockCount = 100;

    // 현재까지 밟은 블록 개수
    public int currentBlockCount = 0;

    // 중복 카운트 방지용
    private GameObject lastBlock;

    // 이미 목표에 도달했는지 확인
    private bool isGoal = false;


    // 플레이어가 블록에 착지했을 때 호출
    public void CountBlock(GameObject block)
    {
        // 이미 골인했다면 실행하지 않음
        if (isGoal) return;

        // 같은 블록에서 중복으로 카운트하지 않음
        if (lastBlock == block) return;

        // 마지막으로 밟은 블록 저장
        lastBlock = block;

        // 블록 개수 증가
        currentBlockCount++;

        Debug.Log("밟은 블록 개수 : " + currentBlockCount);

        // 100개를 밟았는지 확인
        if (currentBlockCount >= targetBlockCount)
        {
            ReachGoal();
        }
    }


    // 목표 블록 개수에 도달했을 때 실행
    private void ReachGoal()
    {
        isGoal = true;

        Debug.Log("100개의 블록을 밟았습니다! 골인!");

        // Over 씬으로 이동
        SceneManager.LoadScene("Over");
    }
}
