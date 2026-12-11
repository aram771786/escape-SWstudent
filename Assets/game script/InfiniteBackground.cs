
using UnityEngine;

public class InfiniteBackground : MonoBehaviour
{
    // ==========================================
    // [배경 설정 변수]
    // ==========================================

    // 배경 이미지가 적용된 Material을 저장하는 변수
    // Inspector 창에서 배경 전용 Material을 연결해야 함
    public Material backgroundMaterial;

    // 배경이 이동하는 속도를 설정하는 변수
    // 숫자가 클수록 배경이 빠르게 이동함
    // 예: 0.1 = 느리게 이동
    //     0.5 = 빠르게 이동
    public float scrollSpeed = 0.2f;


    // ==========================================
    // [내부 처리 변수]
    // ==========================================

    // 배경 이미지의 현재 이동 위치를 저장하는 변수
    // 처음에는 0에서 시작함
    private float offset = 0f;


    // ==========================================
    // [초기 설정]
    // ==========================================

    void Start()
    {
        // 배경 Material이 연결되어 있는지 확인
        // 연결되지 않았다면 오류 메시지를 출력함
        if (backgroundMaterial == null)
        {
            Debug.LogError("배경 Material이 연결되지 않았습니다!");
        }
    }


    // ==========================================
    // [매 프레임 실행]
    // ==========================================

    void Update()
    {
        // Material이 연결되지 않았다면
        // 아래 코드를 실행하지 않고 종료함
        if (backgroundMaterial == null)
        {
            return;
        }

        // 현재 배경의 이동 위치를 계산함
        // scrollSpeed : 배경 이동 속도
        // Time.deltaTime : 컴퓨터의 프레임 속도와 관계없이
        //                   일정한 속도로 이동하도록 해주는 값
        offset += scrollSpeed * Time.deltaTime;

        // 배경 이미지의 Texture Offset을 변경함
        // X축(offset) 방향으로 이미지를 이동시킴
        // Y축은 0으로 고정하여 위아래로 움직이지 않게 함
        backgroundMaterial.mainTextureOffset =
            new Vector2(offset, 0);
    }
}
