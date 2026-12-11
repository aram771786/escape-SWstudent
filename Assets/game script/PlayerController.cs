
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    // =====================================================
    // 1. 플레이어 이동 설정
    // =====================================================

    [Header("플레이어 이동 설정")]

    // 플레이어의 오른쪽 이동 속도
    public float playerMoveSpeed = 2.5f;

    // 플레이어의 점프 힘
    public float playerJumpForce = 400f;


    // =====================================================
    // 2. 점프 높이 설정
    // =====================================================

    [Header("점프 높이 설정")]

    // 플레이어가 한 번 점프했을 때 올라갈 수 있는 최대 높이
    public float maxJumpHeight = 3f;

    // 점프를 시작한 위치의 Y값
    private float jumpStartY;

    // 점프 높이 제한이 작동 중인지 확인
    private bool isHeightLimitActive = false;


    // =====================================================
    // 3. 애니메이션 설정
    // =====================================================

    [Header("애니메이션 설정")]

    // 걷기 애니메이션에 사용할 스프라이트
    public Sprite[] walkSprites;

    // 점프할 때 사용할 스프라이트
    public Sprite jumpSprite;

    // 걷기 애니메이션 재생 시간
    public float walkAnimationSpeed = 0.1f;

    // 애니메이션 시간 계산
    private float animationTimer = 0f;

    // 현재 걷기 스프라이트 번호
    private int currentSpriteIndex = 0;


    // =====================================================
    // 4. 컴포넌트 설정
    // =====================================================

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;


    // =====================================================
    // 5. 점프 및 착지 설정
    // =====================================================

    [Header("점프 및 착지 설정")]

    // 플레이어가 발판 위에 있는지 확인
    private bool isGrounded = false;

    // 점프 요청 확인
    private bool jumpRequested = false;

    // 플레이어가 밟고 있는 발판 목록
    private HashSet<GameObject> groundObjects =
        new HashSet<GameObject>();

    // 이미 카운트한 블록 목록
    // 같은 블록을 다시 밟아도 중복 카운트하지 않음
    private HashSet<GameObject> countedBlocks =
        new HashSet<GameObject>();


    // =====================================================
    // 6. 블록 카운트 설정
    // =====================================================

    [Header("블록 카운트 설정")]

    // 블록 개수를 관리하는 스크립트
    private BlockCounter blockCounter;


    // =====================================================
    // 7. 카메라 및 배경 설정
    // =====================================================

    [Header("카메라 및 배경 설정")]

    // 카메라 이동을 관리하는 스크립트
    public CameraFollow cameraFollow;

    // 배경 무한 반복을 관리하는 스크립트
    public BackgroundManager backgroundManager;


    // =====================================================
    // 8. 낙하 설정
    // =====================================================

    [Header("낙하 설정")]

    // 이 높이보다 아래로 떨어지면 시작 위치로 복귀
    public float fallLimitY = -10f;

    // 게임 시작 위치 저장
    private Vector2 startPosition;


    // =====================================================
    // 9. 게임 시작
    // =====================================================

    void Start()
    {
        // Rigidbody2D 가져오기
        rb = GetComponent<Rigidbody2D>();

        // SpriteRenderer 가져오기
        spriteRenderer = GetComponent<SpriteRenderer>();

        // 게임 시작 위치 저장
        startPosition = transform.position;

        // 카메라 자동 찾기
        if (cameraFollow == null)
        {
            Camera mainCamera = Camera.main;

            if (mainCamera != null)
            {
                cameraFollow =
                    mainCamera.GetComponent<CameraFollow>();
            }
        }

        // 블록 카운터 찾기
        blockCounter = FindFirstObjectByType<BlockCounter>();

        // 프레임 속도 60FPS 설정
        Application.targetFrameRate = 60;

        // 플레이어 오른쪽 이동 시작
        rb.linearVelocity =
            new Vector2(playerMoveSpeed, rb.linearVelocity.y);
    }


    // =====================================================
    // 10. Update
    // =====================================================

    void Update()
    {
        // 마우스 왼쪽 버튼 클릭 확인
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            // 발판 위에 있을 때만 점프 가능
            if (isGrounded)
            {
                jumpRequested = true;
            }
        }

        // 플레이어 애니메이션 실행
        UpdateAnimation();

        // 낙하 확인
        CheckFall();
    }


    // =====================================================
    // 11. FixedUpdate
    // =====================================================

    void FixedUpdate()
    {
        // 플레이어가 항상 오른쪽으로 이동하도록 설정
        rb.linearVelocity = new Vector2(
            playerMoveSpeed,
            rb.linearVelocity.y
        );


        // 점프 요청이 있을 때 실행
        if (jumpRequested && isGrounded)
        {
            // 점프 시작 위치 저장
            jumpStartY = transform.position.y;

            // 점프 높이 제한 활성화
            isHeightLimitActive = true;

            // 점프 상태로 변경
            isGrounded = false;

            // 기존 발판 목록 초기화
            groundObjects.Clear();

            // 위쪽으로 점프 힘 적용
            rb.AddForce(Vector2.up * playerJumpForce);

            // 점프 요청 초기화
            jumpRequested = false;
        }


        // 점프 최대 높이 제한
        if (isHeightLimitActive)
        {
            // 현재 플레이어의 높이가 최대 높이에 도달했는지 확인
            if (transform.position.y >=
                jumpStartY + maxJumpHeight)
            {
                // 위로 올라가는 속도만 제거
                if (rb.linearVelocity.y > 0)
                {
                    rb.linearVelocity = new Vector2(
                        rb.linearVelocity.x,
                        0f
                    );
                }

                // 점프 높이 제한 종료
                isHeightLimitActive = false;
            }
        }
    }


    // =====================================================
    // 12. 애니메이션 실행
    // =====================================================

    void UpdateAnimation()
    {
        // SpriteRenderer가 없으면 실행하지 않음
        if (spriteRenderer == null) return;

        // 공중에 있을 때
        if (!isGrounded)
        {
            // 점프 스프라이트 적용
            if (jumpSprite != null)
            {
                spriteRenderer.sprite = jumpSprite;
            }

            return;
        }

        // 걷기 스프라이트가 없으면 실행하지 않음
        if (walkSprites == null ||
            walkSprites.Length == 0)
        {
            return;
        }

        // 애니메이션 시간 증가
        animationTimer += Time.deltaTime;

        // 설정한 시간이 지나면 다음 스프라이트로 변경
        if (animationTimer >= walkAnimationSpeed)
        {
            animationTimer = 0f;

            // 다음 스프라이트 번호
            currentSpriteIndex++;

            // 마지막 스프라이트 다음에는 처음으로 이동
            if (currentSpriteIndex >= walkSprites.Length)
            {
                currentSpriteIndex = 0;
            }

            // 걷기 스프라이트 적용
            spriteRenderer.sprite =
                walkSprites[currentSpriteIndex];
        }
    }


    // =====================================================
    // 13. 발판 착지 확인
    // =====================================================

    void OnCollisionEnter2D(Collision2D collision)
    {
        // 발판 위에 착지했는지 확인
        CheckGroundCollision(collision, true);
    }


    void OnCollisionStay2D(Collision2D collision)
    {
        // 발판 위에 계속 있는지 확인
        CheckGroundCollision(collision, false);
    }


    // 발판 충돌 확인 함수
    void CheckGroundCollision(
        Collision2D collision,
        bool countNewBlock)
    {
        // 접촉 지점 개수만큼 반복
        for (int i = 0; i < collision.contactCount; i++)
        {
            // 접촉 정보 가져오기
            ContactPoint2D contact = collision.GetContact(i);

            // 플레이어가 발판 위에서 착지했는지 확인
            if (contact.normal.y > 0.5f)
            {
                // 발판 이름 확인
                string objectName =
                    collision.gameObject.name.ToLower();

                // ground 또는 block인지 확인
                if (objectName.Contains("ground") ||
                    objectName.Contains("block"))
                {
                    // 착지 상태로 변경
                    groundObjects.Add(collision.gameObject);

                    isGrounded = true;

                    // 새로 충돌한 순간에만 블록 카운트
                    if (countNewBlock)
                    {
                        CountBlock(collision.gameObject);
                    }
                }
            }
        }
    }


    // =====================================================
    // 14. 블록 개수 카운트
    // =====================================================

    void CountBlock(GameObject block)
    {
        // 블록 오브젝트 또는 부모 오브젝트 찾기
        GameObject blockObject = block;

        Transform parent = block.transform;

        while (parent != null)
        {
            if (parent.name.ToLower().Contains("block"))
            {
                blockObject = parent.gameObject;
                break;
            }

            parent = parent.parent;
        }

        // 이미 밟았던 블록이면 카운트하지 않음
        if (countedBlocks.Contains(blockObject))
        {
            return;
        }

        // 밟은 블록 목록에 추가
        countedBlocks.Add(blockObject);

        // 블록 카운터가 존재하는지 확인
        if (blockCounter != null)
        {
            // 블록 개수 증가
            blockCounter.CountBlock(blockObject);
        }
    }


    // =====================================================
    // 15. 발판에서 벗어났을 때
    // =====================================================

    void OnCollisionExit2D(Collision2D collision)
    {
        // 발판 목록에서 제거
        groundObjects.Remove(collision.gameObject);

        // 밟고 있는 발판이 없으면 공중 상태로 변경
        if (groundObjects.Count == 0)
        {
            isGrounded = false;
        }
    }


    // =====================================================
    // 16. 낙하 확인
    // =====================================================

    void CheckFall()
    {
        // 플레이어가 설정한 낙하 높이보다 아래로 떨어졌는지 확인
        if (transform.position.y < fallLimitY)
        {
            // 플레이어 위치를 시작 위치로 이동
            transform.position = startPosition;

            // Rigidbody2D 위치도 초기화
            rb.position = startPosition;

            // 이동 속도 초기화
            rb.linearVelocity = Vector2.zero;

            // 점프 상태 초기화
            isGrounded = false;
            jumpRequested = false;
            isHeightLimitActive = false;

            // 발판 목록 초기화
            groundObjects.Clear();

            // 카메라 초기화
            if (cameraFollow != null)
            {
                cameraFollow.ResetCamera();
            }

            // 배경 초기화
            if (backgroundManager != null)
            {
                backgroundManager.ResetBackground();
            }

            // 걷기 애니메이션 초기화
            currentSpriteIndex = 0;
            animationTimer = 0f;

            if (walkSprites != null &&
                walkSprites.Length > 0)
            {
                spriteRenderer.sprite = walkSprites[0];
            }

            // 오른쪽 이동 다시 시작
            rb.linearVelocity =
                new Vector2(playerMoveSpeed, 0f);
        }
    }
}
