
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalFlag : MonoBehaviour
{
    // 플레이어가 깃발에 닿았는지 확인
    private bool isGoal = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 이미 골인했다면 실행하지 않음
        if (isGoal) return;

        // 플레이어 찾기
        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        // 플레이어가 아니면 종료
        if (player == null) return;

        // 골인 처리
        isGoal = true;

        Debug.Log("깃발 도착! 게임 종료!");

        // 플레이어 움직임 멈추기
        Rigidbody2D rb =
            player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Over 씬으로 이동
        SceneManager.LoadScene("Over");
    }
}
