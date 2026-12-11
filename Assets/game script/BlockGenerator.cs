
using UnityEngine;
using System.Collections.Generic;

public class BlockGenerator : MonoBehaviour
{
    // ==========================================
    // 1. 기본 설정
    // ==========================================

    [Header("기본 설정")]

    // 발판 프리팹
    public GameObject blockPrefab;

    // 플레이어
    public Transform player;

    // 메인 카메라
    public Camera mainCamera;

    // 처음 시작하는 발판
    public Transform startingBlock;


    // ==========================================
    // 2. 발판 길이 설정
    // ==========================================

    [Header("발판 길이 설정")]

    public float minBlockLength = 0.7f;
    public float maxBlockLength = 1.5f;


    // ==========================================
    // 3. 발판 간격 설정
    // ==========================================

    [Header("발판 간격 설정")]

    public float minGap = 0.8f;
    public float maxGap = 1.5f;


    // ==========================================
    // 4. 발판 높이 설정
    // ==========================================

    [Header("발판 높이 설정")]

    public float maxHeightUp = 0.5f;
    public float maxHeightDown = 0.5f;
    public float screenMargin = 1.0f;


    // ==========================================
    // 5. 발판 생성 및 삭제
    // ==========================================

    [Header("발판 생성 및 삭제")]

    public float spawnAheadDistance = 8.0f;
    public float deleteBehindDistance = 12.0f;


    // ==========================================
    // 6. 재시작 감지 설정
    // ==========================================

    [Header("재시작 감지 설정")]

    // 플레이어가 뒤로 이동했을 때 재시작 감지
    public float resetDistance = 2.0f;

    // 이전 프레임 플레이어 위치
    private float previousPlayerX;


    // ==========================================
    // 7. 아이템 프리팹 설정
    // ==========================================

    [Header("아이템 프리팹 설정")]

    public GameObject[] itemPrefabs;

    [Range(0f, 1f)]
    public float itemSpawnChance = 0.6f;

    public float itemHeightOffset = 0.5f;

    public float itemHorizontalMargin = 0.3f;


    // ==========================================
    // 8. 깃발 설정
    // ==========================================

    [Header("깃발 설정")]

    // 깃발 프리팹
    public GameObject flagPrefab;

    // 깃발을 발판 위에서 띄우는 높이
    public float flagHeightOffset = 0.5f;

    // 몇 번째 발판에 깃발을 생성할지 설정
    public int targetBlockCount = 100;

    // 지금까지 생성한 발판 개수
    private int generatedBlockCount = 0;

    // 깃발이 이미 생성되었는지 확인
    private bool flagSpawned = false;

    // 생성한 깃발 오브젝트
    private GameObject generatedFlag;


    // ==========================================
    // 9. 내부 변수
    // ==========================================

    private float nextSpawnX;
    private float previousY;

    private float screenLeft;
    private float screenRight;
    private float screenBottom;
    private float screenTop;

    // 생성한 발판 목록
    private List<GameObject> generatedBlocks =
        new List<GameObject>();


    // ==========================================
    // 10. 게임 시작
    // ==========================================

    void Start()
    {
        // 카메라 자동 연결
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        // 필수 오브젝트 확인
        if (mainCamera == null ||
            player == null ||
            blockPrefab == null ||
            startingBlock == null)
        {
            Debug.LogError(
                "BlockGenerator의 오브젝트 연결을 확인해주세요!"
            );

            enabled = false;
            return;
        }

        // 깃발 프리팹 확인
        if (flagPrefab == null)
        {
            Debug.LogError(
                "Flag Prefab을 연결해주세요!"
            );
        }

        // 처음 플레이어 위치 저장
        previousPlayerX = player.position.x;

        // 화면 범위 계산
        UpdateScreenBounds();

        // 시작 발판 초기화
        ResetBlockPosition();

        // 화면에 발판 미리 생성
        GenerateBlocksUntilScreenFilled();
    }


    // ==========================================
    // 11. 매 프레임 실행
    // ==========================================

    void Update()
    {
        // 플레이어가 시작 위치로 돌아갔는지 확인
        CheckPlayerReset();

        // 카메라 화면 범위 갱신
        UpdateScreenBounds();

        // 플레이어 앞쪽에 발판 생성
        GenerateBlocksUntilScreenFilled();

        // 플레이어 뒤쪽 발판 삭제
        DeleteOldBlocks();

        // 현재 플레이어 위치 저장
        previousPlayerX = player.position.x;
    }


    // ==========================================
    // 12. 플레이어 재시작 감지
    // ==========================================

    void CheckPlayerReset()
    {
        // 플레이어가 뒤로 크게 이동했는지 확인
        if (player.position.x <
            previousPlayerX - resetDistance)
        {
            Debug.Log("플레이어 재시작 감지!");

            // 발판 초기화
            ResetGeneratedBlocks();
        }
    }


    // ==========================================
    // 13. 발판 초기화
    // ==========================================

    void ResetGeneratedBlocks()
    {
        // 기존 발판 전부 삭제
        for (int i = generatedBlocks.Count - 1; i >= 0; i--)
        {
            if (generatedBlocks[i] != null)
            {
                Destroy(generatedBlocks[i]);
            }
        }

        // 발판 목록 비우기
        generatedBlocks.Clear();


        // 기존 깃발 삭제
        if (generatedFlag != null)
        {
            Destroy(generatedFlag);
        }

        generatedFlag = null;


        // 발판 개수 초기화
        generatedBlockCount = 0;

        // 깃발 생성 여부 초기화
        flagSpawned = false;


        // 시작 발판 기준으로 위치 초기화
        ResetBlockPosition();

        // 새로운 발판 생성
        GenerateBlocksUntilScreenFilled();

        Debug.Log("발판 초기화 완료!");
    }


    // ==========================================
    // 14. 시작 발판 기준 위치 설정
    // ==========================================

    void ResetBlockPosition()
    {
        // 시작 발판의 SpriteRenderer 가져오기
        SpriteRenderer startRenderer =
            startingBlock.GetComponentInChildren<SpriteRenderer>();

        if (startRenderer == null)
        {
            Debug.LogError(
                "시작 발판에 SpriteRenderer가 없습니다!"
            );

            return;
        }

        // 시작 발판 오른쪽 끝을 다음 생성 위치로 설정
        nextSpawnX = startRenderer.bounds.max.x;

        // 시작 발판 높이 저장
        previousY = startingBlock.position.y;
    }


    // ==========================================
    // 15. 화면 범위 계산
    // ==========================================

    void UpdateScreenBounds()
    {
        float cameraDistance =
            Mathf.Abs(
                mainCamera.transform.position.z -
                player.position.z
            );

        Vector3 bottomLeft =
            mainCamera.ViewportToWorldPoint(
                new Vector3(0, 0, cameraDistance)
            );

        Vector3 topRight =
            mainCamera.ViewportToWorldPoint(
                new Vector3(1, 1, cameraDistance)
            );

        screenLeft = bottomLeft.x;
        screenRight = topRight.x;

        screenBottom = bottomLeft.y;
        screenTop = topRight.y;
    }


    // ==========================================
    // 16. 발판 생성
    // ==========================================

    void GenerateBlocksUntilScreenFilled()
    {
        while (nextSpawnX <
            screenRight + spawnAheadDistance)
        {
            CreateRandomBlock();
        }
    }


    // ==========================================
    // 17. 랜덤 발판 생성
    // ==========================================

    void CreateRandomBlock()
    {
        // 발판 길이 랜덤 설정
        float randomLength =
            Random.Range(
                minBlockLength,
                maxBlockLength
            );

        // 발판 높이 랜덤 설정
        float randomHeight =
            Random.Range(
                -maxHeightDown,
                maxHeightUp
            );

        float nextY = previousY + randomHeight;

        // 화면 범위 안으로 높이 제한
        nextY = Mathf.Clamp(
            nextY,
            screenBottom + screenMargin,
            screenTop - screenMargin
        );

        // 발판 간격 랜덤 설정
        float randomGap =
            Random.Range(minGap, maxGap);

        // 발판 생성
        GameObject newBlock = Instantiate(
            blockPrefab,
            new Vector3(
                nextSpawnX + randomGap,
                nextY,
                0
            ),
            Quaternion.identity
        );

        // 발판 이름 설정
        newBlock.name = "block";

        // 발판 가로 길이 변경
        Vector3 newScale =
            newBlock.transform.localScale;

        newScale.x *= randomLength;

        newBlock.transform.localScale = newScale;


        // 생성한 발판 목록에 저장
        generatedBlocks.Add(newBlock);

        // 발판 생성 개수 증가
        generatedBlockCount++;

        Debug.Log(
            "생성된 발판 개수 : " + generatedBlockCount
        );


        // 발판의 SpriteRenderer 가져오기
        SpriteRenderer blockRenderer =
            newBlock.GetComponentInChildren<SpriteRenderer>();

        if (blockRenderer != null)
        {
            // 다음 발판 생성 위치 설정
            nextSpawnX = blockRenderer.bounds.max.x;

            // 발판 위에 아이템 생성
            CreateRandomItem(
                blockRenderer.bounds,
                newBlock.transform
            );


            // ==================================
            // 100번째 발판에 깃발 생성
            // ==================================

            if (generatedBlockCount >= targetBlockCount &&
                !flagSpawned)
            {
                // 깃발이 이미 생성되었다고 표시
                flagSpawned = true;

                // 깃발 프리팹이 연결되어 있는지 확인
                if (flagPrefab != null)
                {
                    // 깃발이 나타날 위치 계산
                    Vector3 flagPosition = new Vector3(
                        blockRenderer.bounds.center.x,
                        blockRenderer.bounds.max.y +
                        flagHeightOffset,
                        0f
                    );

                    // 깃발 생성
                    generatedFlag = Instantiate(
                        flagPrefab,
                        flagPosition,
                        Quaternion.identity
                    );

                    Debug.Log(
                        "목표 발판에 깃발 생성 완료!"
                    );
                }
            }
        }
        else
        {
            nextSpawnX += randomGap + randomLength;
        }

        // 다음 발판 높이 저장
        previousY = nextY;
    }


    // ==========================================
    // 18. 랜덤 아이템 생성
    // ==========================================

    void CreateRandomItem(
        Bounds blockBounds,
        Transform blockParent)
    {
        // 아이템 목록 확인
        if (itemPrefabs == null ||
            itemPrefabs.Length == 0)
        {
            return;
        }

        // 아이템 생성 확률 확인
        if (Random.value > itemSpawnChance)
        {
            return;
        }

        // 아이템 랜덤 선택
        int randomIndex =
            Random.Range(0, itemPrefabs.Length);

        GameObject selectedItem =
            itemPrefabs[randomIndex];

        if (selectedItem == null)
        {
            return;
        }

        // 아이템 X 위치 랜덤 설정
        float minX =
            blockBounds.min.x + itemHorizontalMargin;

        float maxX =
            blockBounds.max.x - itemHorizontalMargin;

        float randomX = (minX > maxX)
            ? blockBounds.center.x
            : Random.Range(minX, maxX);

        // 아이템 Y 위치 설정
        float itemY =
            blockBounds.max.y + itemHeightOffset;

        Vector3 itemPosition =
            new Vector3(randomX, itemY, 0);

        // 아이템 생성
        GameObject newItem = Instantiate(
            selectedItem,
            itemPosition,
            Quaternion.identity
        );

        // 발판의 자식으로 설정
        newItem.transform.SetParent(
            blockParent,
            true
        );
    }


    // ==========================================
    // 19. 오래된 발판 삭제
    // ==========================================

    void DeleteOldBlocks()
    {
        for (int i = generatedBlocks.Count - 1;
             i >= 0;
             i--)
        {
            GameObject block = generatedBlocks[i];

            // 이미 삭제된 발판 제거
            if (block == null)
            {
                generatedBlocks.RemoveAt(i);
                continue;
            }

            // 플레이어보다 충분히 뒤에 있으면 삭제
            if (block.transform.position.x <
                player.position.x - deleteBehindDistance)
            {
                Destroy(block);

                generatedBlocks.RemoveAt(i);
            }
        }
    }
}
