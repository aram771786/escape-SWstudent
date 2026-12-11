
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainStartButton : MonoBehaviour
{
    // ==========================================
    // [1] 버튼 효과음 설정
    // ==========================================

    // 버튼을 클릭했을 때 재생할 AudioSource
    public AudioSource audioSource;


    // ==========================================
    // [2] 중복 클릭 방지
    // ==========================================

    // 버튼을 이미 클릭했는지 확인
    private bool isPressed = false;


    // ==========================================
    // [3] 게임 시작 버튼 함수
    // ==========================================

    public void StartGame()
    {
        Debug.Log("메뉴 이동 버튼 클릭!");

        // 이미 버튼을 눌렀다면 다시 실행하지 않음
        if (isPressed)
        {
            return;
        }

        // 버튼 클릭 상태 변경
        isPressed = true;


        // ======================================
        // 버튼 효과음 재생
        // ======================================

        if (audioSource != null)
        {
            audioSource.Play();

            Debug.Log("버튼 효과음 재생!");
        }
        else
        {
            Debug.LogWarning(
                "AudioSource가 연결되지 않았습니다!"
            );
        }


        // ======================================
        // Menu 씬 이동 코루틴 실행
        // ======================================

        StartCoroutine(LoadMenuScene());
    }


    // ==========================================
    // [4] Menu 씬 이동
    // ==========================================

    private IEnumerator LoadMenuScene()
    {
        // 효과음이 재생 중이라면 끝날 때까지 기다림
        if (audioSource != null && audioSource.isPlaying)
        {
            yield return new WaitWhile(
                () => audioSource.isPlaying
            );
        }

        // Menu 씬으로 이동
        SceneManager.LoadScene("Menu");
    }
}
