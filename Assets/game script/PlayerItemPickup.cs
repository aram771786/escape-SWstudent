

using UnityEngine;

public class PlayerItemPickup : MonoBehaviour
{
    // ==========================================
    // 1. 아이템 충돌 감지
    // ==========================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("아이템 충돌 감지!");

        // 충돌한 오브젝트에서 ItemCollect 찾기
        ItemCollect item = other.GetComponent<ItemCollect>();

        // 부모 오브젝트에서도 찾기
        if (item == null)
        {
            item = other.GetComponentInParent<ItemCollect>();
        }

        // ItemCollect가 없다면 종료
        if (item == null)
        {
            Debug.LogWarning("ItemCollect를 찾을 수 없습니다!");
            return;
        }

        // ScoreManager가 있는지 확인
        if (ScoreManager.Instance == null)
        {
            Debug.LogError("ScoreManager가 존재하지 않습니다!");
            return;
        }

        // 획득 점수 저장
        int earnedScore = item.scoreValue;

        // 점수 추가
        ScoreManager.Instance.AddScore(earnedScore);

        Debug.Log("아이템 획득 성공! +" + earnedScore + "점");

        // 아이템 삭제
        Destroy(item.gameObject);
    }
}
