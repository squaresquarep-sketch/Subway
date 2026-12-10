using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TitleUI : MonoBehaviour
{
    public TMP_Text bestText;
    public string gameSceneName = "Run";
    public string gameSceneName1 = "Tutorial";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState= CursorLockMode.None;
        Cursor.visible = true;

        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);
        int bestKill = PlayerPrefs.GetInt("BestKills", 0);

        //시간 바꾸는 것 AI에게 질문함
        int minutes = Mathf.FloorToInt(bestTime / 60f); //초로만 표시되는 걸 분, 초 형태로 바꿈
        int secomnds = Mathf.FloorToInt(bestTime % 60f);

        bestText.text = "최대 생존 시간 : " +minutes + "분 "+secomnds+"초" + "\n" + "최대 빌런 퇴치 수 : " + bestKill;
    }

    public void ClickStart()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void ClickTutorial()
    {
        SceneManager.LoadScene(gameSceneName1);
    }

    //게임 아예 종료하기 기능 AI에게 질문함
    public void ClickQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // 에디터 플레이 모드 종료
#else
        Application.Quit(); // 실제 빌드(.exe) 게임 종료
#endif
    }
}
