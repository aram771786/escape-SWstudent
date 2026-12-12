
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMainButton : MonoBehaviour
{
    // 홈화면 버튼을 클릭하면 실행
    public void GoToMain()
    {
        Debug.Log("메인 화면으로 이동!");

        // Main 씬 불러오기
        SceneManager.LoadScene("Main");
    }
}
