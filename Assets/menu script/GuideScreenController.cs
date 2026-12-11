
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GuideScreenController : MonoBehaviour
{
    // 이미 클릭했는지 확인하는 변수
    private bool isClicked = false;

    void Update()
    {
        // 마우스 왼쪽 버튼 클릭 확인
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            // 중복 클릭 방지
            if (isClicked) return;

            isClicked = true;

            // Game 씬으로 이동
            SceneManager.LoadScene("Game");
        }
    }
}
