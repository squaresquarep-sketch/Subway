using UnityEngine;
using UnityEngine.SceneManagement;
public class TutorialUI : MonoBehaviour
{
    public string titleSceneName = "Title";

    void Update()
    {
        // 스페이스바를 누르면 타이틀 씬으로 이동
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(titleSceneName);
        }
    }
}