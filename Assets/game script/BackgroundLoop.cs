
using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    // ==========================================
    // 1. 배경 설정
    // ==========================================

    [Header("배경 설정")]

    // 처음 배치되어 있는 배경 이미지
    public SpriteRenderer backgroundA;

    // 카메라
    public Camera mainCamera;


    // ==========================================
    // 2. 배경 관련 변수
    // ==========================================

    // 두 번째 배경 이미지
    private SpriteRenderer backgroundB;

    // 배경 이미지의 실제 너비
    private float backgroundWidth;

    // 배경 A의 처음 위치
    private Vector3 startPositionA;

    // 배경 B의 처음 위치
    private Vector3 startPositionB;

    // 카메라의 처음 X 위치
    private float startCameraX;

    // 이전 프레임의 카메라 X 위치
    private float previousCameraX;


    // ==========================================
    // 3. 게임 시작
    // ==========================================

    void Start()
    {
        // 카메라 자동 연결
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        // 필수 오브젝트 확인
        if (backgroundA == null || mainCamera == null)
        {
            Debug.LogError("배경 또는 카메라가 연결되지 않았습니다!");
            enabled = false;
            return;
        }

        // 배경 너비 계산
        backgroundWidth = backgroundA.bounds.size.x;

        if (backgroundWidth <= 0)
        {
            Debug.LogError("배경 이미지의 너비가 0입니다!");
            enabled = false;
            return;
        }

        // 두 번째 배경 생성
        GameObject copy = Instantiate(backgroundA.gameObject);

        copy.name = "Background_B";

        backgroundB = copy.GetComponent<SpriteRenderer>();

        // 첫 번째 배경 오른쪽에 두 번째 배경 배치
        float rightEdge = backgroundA.bounds.max.x;

        Vector3 secondPosition = backgroundB.transform.position;

        secondPosition.x = rightEdge + backgroundWidth / 2f;

        backgroundB.transform.position = secondPosition;

        // 처음 위치 저장
        startPositionA = backgroundA.transform.position;
        startPositionB = backgroundB.transform.position;

        // 카메라 처음 위치 저장
        startCameraX = mainCamera.transform.position.x;

        previousCameraX = startCameraX;

        Debug.Log("배경 초기 설정 완료!");
    }


    // ==========================================
    // 4. 무한 배경 처리
    // ==========================================

    void LateUpdate()
    {
        if (backgroundA == null ||
            backgroundB == null ||
            mainCamera == null)
        {
            return;
        }

        // 현재 카메라 X 위치
        float currentCameraX = mainCamera.transform.position.x;

        // ======================================
        // 4-1. 카메라가 뒤로 순간 이동했는지 확인
        // ======================================

        // 카메라가 이전 위치보다 크게 뒤로 이동했다면
        if (currentCameraX < previousCameraX - 0.5f)
        {
            // 카메라가 처음 위치에서 얼마나 이동했는지 계산
            float cameraOffset = currentCameraX - startCameraX;

            // 배경 A 위치 재설정
            Vector3 positionA = startPositionA;

            positionA.x += cameraOffset;

            backgroundA.transform.position = positionA;

            // 배경 B 위치 재설정
            Vector3 positionB = startPositionB;

            positionB.x += cameraOffset;

            backgroundB.transform.position = positionB;

            Debug.Log("카메라 뒤로 이동 감지! 배경 재배치 완료!");
        }

        // 현재 카메라 위치 저장
        previousCameraX = currentCameraX;


        // ======================================
        // 4-2. 카메라 화면 왼쪽 위치 계산
        // ======================================

        float cameraLeft =
            currentCameraX -
            mainCamera.orthographicSize * mainCamera.aspect;


        // ======================================
        // 4-3. 배경 A 이동
        // ======================================

        if (backgroundA.bounds.max.x < cameraLeft)
        {
            float rightEdge = backgroundB.bounds.max.x;

            Vector3 newPosition = backgroundA.transform.position;

            newPosition.x = rightEdge + backgroundWidth / 2f;

            backgroundA.transform.position = newPosition;
        }


        // ======================================
        // 4-4. 배경 B 이동
        // ======================================

        if (backgroundB.bounds.max.x < cameraLeft)
        {
            float rightEdge = backgroundA.bounds.max.x;

            Vector3 newPosition = backgroundB.transform.position;

            newPosition.x = rightEdge + backgroundWidth / 2f;

            backgroundB.transform.position = newPosition;
        }
    }


    // ==========================================
    // 5. 배경 위치 초기화
    // ==========================================

    public void ResetBackground()
    {
        if (backgroundA == null ||
            backgroundB == null ||
            mainCamera == null)
        {
            Debug.LogWarning("배경 초기화에 필요한 오브젝트가 없습니다!");
            return;
        }

        // 현재 카메라가 처음 위치에서 얼마나 이동했는지 계산
        float cameraOffset =
            mainCamera.transform.position.x - startCameraX;

        // 배경 A 위치 초기화
        Vector3 positionA = startPositionA;

        positionA.x += cameraOffset;

        backgroundA.transform.position = positionA;

        // 배경 B 위치 초기화
        Vector3 positionB = startPositionB;

        positionB.x += cameraOffset;

        backgroundB.transform.position = positionB;

        // 카메라 위치 기록 갱신
        previousCameraX = mainCamera.transform.position.x;

        Debug.Log("배경 초기화 완료!");
    }
}
