using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameStatus : MonoBehaviour
{
    public static GameStatus Instance;
    [Header("텍스트")]
    public TMP_Text timeText;
    public TMP_Text killVillainText;
    public TMP_Text stressText;

    public string Result = "Result";

    public float survivalTime = 0f;
    public int callVillainCount = 0;
    public int legVillainCount = 0;
    public int pSeatVillainCount = 0;

    private bool isGameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (!isGameOver)
        {
            survivalTime += Time.deltaTime;
            int minutes = Mathf.FloorToInt(survivalTime / 60f);
            int secomnds = Mathf.FloorToInt(survivalTime % 60f);

            int total = callVillainCount + legVillainCount + pSeatVillainCount;
            timeText.text ="버틴 시간 : "+ minutes+" : " + secomnds;
            killVillainText.text = "퇴치한 빌런 : "+total;
            stressText.text = "스트레스 " + Mathf.RoundToInt(Stress.instance.startStress) + " / " + Mathf.RoundToInt(Stress.instance.maxStress);
        }

    }

    public void KillCount(VillainCommon.villainType type) 
    {
        switch (type) //빌런별 퇴치 수 올리기
        {
            case VillainCommon.villainType.call:
                callVillainCount++;
                break;
            case VillainCommon .villainType.leg:
                legVillainCount++;
                break;
            case VillainCommon.villainType.pregS:
                pSeatVillainCount++;
                break;
        }
    }
    public void EndGame()
    {
        if (isGameOver) return;
        isGameOver = true;

        // 0.5초 대기하는 동안 화면에 100 / 100이 확실히 보이도록 강제 갱신하기 AI에게 질문함
        if (stressText != null && Stress.instance != null)
        {
            stressText.text = "Stress : " + Mathf.RoundToInt(Stress.instance.maxStress) + " / " + Mathf.RoundToInt(Stress.instance.maxStress);
        }

        StartCoroutine(EndGameDelay());
    }

    IEnumerator EndGameDelay()
    {
        // 0.8초 동안 꽉 찬 게이지 보여주기 AI에게 질문함
        yield return new WaitForSeconds(0.8f); 

        //커서 제한 풀리고 보이기 AI에게 질문함
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;


        int total = callVillainCount + legVillainCount + pSeatVillainCount;
        PlayerPrefs.SetFloat("Total", total);
        PlayerPrefs.SetFloat("SurvivalTime", survivalTime);
        PlayerPrefs.SetInt("CallCount", callVillainCount);
        PlayerPrefs.SetInt("LegCount", legVillainCount);
        PlayerPrefs.SetInt("PSeatCount", pSeatVillainCount);

        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);
        if (survivalTime > bestTime)
        {
            PlayerPrefs.SetFloat("BestTime", survivalTime);
        }

        int bestKills = PlayerPrefs.GetInt("BestKills", 0);
        if (total > bestKills)
        {
            PlayerPrefs.SetInt("BestKills", total);
        }

        PlayerPrefs.Save();
        SceneManager.LoadScene(Result);
    }
}
   

