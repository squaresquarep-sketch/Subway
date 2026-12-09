using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;

public class ResultUI : MonoBehaviour
{
    [Header("결과 표시")]
    public TMP_Text timeText;
    public TMP_Text callVillainText;
    public TMP_Text legVillainText;
    public TMP_Text pSeatVillainText;
    public TMP_Text totalVillainText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float survivalTime = PlayerPrefs.GetFloat("SurvivalTime", 0f);
        int callCount = PlayerPrefs.GetInt("CallCount", 0);
        int legCount = PlayerPrefs.GetInt("LegCount", 0);
        int pSeatCount = PlayerPrefs.GetInt("PSeatCount", 0);
        int totalCount = callCount + legCount + pSeatCount;

        int minutes = Mathf.FloorToInt(survivalTime / 60f);
        int secomnds = Mathf.FloorToInt(survivalTime % 60f);


        timeText.text = "버틴 시간 : "+minutes + "분 " + secomnds+"초";
        callVillainText.text = "큰소리 통화 빌런 : " + callCount+"명";
        legVillainText.text = "쩍벌 빌런 : " + legCount + "명";
        pSeatVillainText.text = "임산부석 빌런 : " + pSeatCount + "명";
        totalVillainText.text = "전체 퇴치 빌런 수 :" + totalCount + "명";

    }
    public void Retry()
    {
        SceneManager.LoadScene("Run");
    }

    public void GoTitle()
    {
        SceneManager.LoadScene("Title");
    }
}
