
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // =====================================================
    // 1. 카메라가 따라갈 캐릭터
    // =====================================================

    [Header("카메라 추적 대상")]

    public Transform target;


    // =====================================================
    // 2. 카메라 이동 설정
    // =====================================================

    [Header("카메라 이동 설정")]

    // 카메라가 부드럽게 이동하는 시간
    public float smoothTime = 0.2f;

    // 캐릭터와 카메라 사이의 X축 거리
    private float offsetX;

    // 카메라의 Y축 위치 고정
    private float fixedY;

    // 카메라의 Z축 위치 고정
    private float fixedZ;

    // 카메라의 X축 이동 속도 계산
    private float velocityX = 0f;

    // 카메라의 처음 위치 저장
    private Vector3 startCameraPosition;


    // =====================================================
    // 3. 게임 시작 시 한 번 실행
    // =====================================================

    void Start()
    {
        // 카메라의 처음 위치 저장
        startCameraPosition = transform.position;

        // 처음 Y축 위치 저장
        fixedY = transform.position.y;

        // 처음 Z축 위치 저장
        fixedZ = transform.position.z;

        // Student와 카메라 사이의 거리 저장
        if (target != null)
        {
            offsetX = transform.position.x - target.position.x;
        }
        else
        {
            Debug.LogError(
                "카메라가 따라갈 Student가 연결되지 않았습니다!"
            );
        }
    }


    // =====================================================
    // 4. 카메라 이동 처리
    // =====================================================

    void LateUpdate()
    {
        // 추적 대상이 없으면 실행하지 않음
        if (target == null)
        {
            return;
        }

        // Student의 X축 위치를 기준으로 목표 위치 계산
        float targetX = target.position.x + offsetX;

        // 현재 위치에서 목표 위치까지 부드럽게 이동
        float newX = Mathf.SmoothDamp(
            transform.position.x,
            targetX,
            ref velocityX,
            smoothTime
        );

        // 카메라의 X축만 이동
        transform.position = new Vector3(
            newX,
            fixedY,
            fixedZ
        );
    }


    // =====================================================
    // 5. 카메라 위치 초기화
    // =====================================================

    public void ResetCamera()
    {
        // 카메라를 처음 위치로 되돌림
        transform.position = startCameraPosition;

        // 카메라 이동 속도 초기화
        velocityX = 0.0f;

        Debug.Log("카메라 위치 초기화 완료!");
    }
}
