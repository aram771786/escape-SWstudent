

using UnityEngine;

public class ItemCollect : MonoBehaviour
{
    [Header("아이템 점수")]
    public int scoreValue = 250;

    // 플레이어가 아이템에 닿았을 때 실행
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("아이템 충돌 감지! 충돌한 오브젝트 : " + other.name);

        // 1. 충돌한 오브젝트의 Rigidbody2D에서 플레이어 찾기
        PlayerController player = null;

        if (other.attachedRigidbody != null)
        {
            player = other.attachedRigidbody.GetComponent<PlayerController>();
        }

        // 2. Rigidbody2D에서 못 찾았다면 부모 오브젝트에서 찾기
        if (player == null)
        {
            player = other.GetComponentInParent<PlayerController>();
        }

        // 3. 플레이어가 아니라면 종료
        if (player == null)
        {
            Debug.Log("PlayerController를 찾지 못했습니다.");
            return;
        }

        // 4. ScoreManager가 존재하는지 확인
        if (ScoreManager.Instance == null)
        {
            Debug.LogError("ScoreManager가 씬에 없습니다!");
            return;
        }

        // 5. 점수 추가
        ScoreManager.Instance.AddScore(scoreValue);

        Debug.Log("아이템 획득 성공! +" + scoreValue + "점");

        // 6. 획득한 아이템 삭제
        Destroy(gameObject);
    }
}
