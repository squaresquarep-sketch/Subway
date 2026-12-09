using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TitleUI : MonoBehaviour
{
    public TMP_Text bestText;
    public string gameSceneName = "Run";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState= CursorLockMode.None;
        Cursor.visible = true;

        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);
        int bestKill = PlayerPrefs.GetInt("Bestkills", 0);


        bestText.text = "최대 생존 시간 : " +Mathf.FloorToInt(bestTime) + "\n" + "최대 빌런 퇴치 수 : " + bestKill;
    }

    public void ClickStart()
    {
        SceneManager.LoadScene(gameSceneName);
    }

}
