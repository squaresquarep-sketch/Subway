using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class VillainCommon : MonoBehaviour
{
    public enum villainType { call, leg, pregS}
    public villainType type;

    [Header("빌런별 스트레스 수치")]
    public float failStress = 15f;
    public float winStress = 10f; 

    public float villainWait = 8f; 
    
    //public Slider timeBar;
    private Spawner spawner;
    private Transform mySeat;
    private bool ispSeat;
    private bool isFinished = false;


    void Start()
    {
        Invoke(nameof(Fail), villainWait);

        switch (type)  //빌런별로 스트레스 지수 다르게 변함
        {
            case villainType.call:
                failStress = 15f;
                winStress = 5f;
                break;
            case villainType.leg:
                failStress = 20f;
                winStress = 10f;
                break;
            case villainType.pregS:
                failStress = 10f;
                winStress = 5f;
                break;
        }
    }

    //ai가 알려준 부분
    public void Setup(Spawner spawnerRef, Transform seat, bool pSeat) //앉은 자리가 임산부석인지, 좌석 위치가 어딘지, 소환한 스포너가 누군지
    {
        spawner = spawnerRef;
        mySeat = seat;
        ispSeat = pSeat;
    }
    //

    public void Interact()  //빌런 공격
    {
        if (isFinished) return;
        isFinished = true;

        if (GameStatus.Instance != null) //gmaestatus 코드에서 killcount쓰기
            GameStatus.Instance.KillCount(type);

        if (Stress.instance != null)
            Stress.instance.Win(winStress);

        if (spawner != null)
        {
            spawner.VillainDead(mySeat, ispSeat);
        }
        Destroy(gameObject);
    }
    public void Fail() //퇴치 실패함
    {
        if (isFinished) return;
        isFinished = true;

        if (Stress.instance != null)
            Stress.instance.AddStress(failStress);

        if (spawner != null)
        {
            spawner.VillainDead(mySeat, ispSeat);
        }
        Destroy(gameObject);
    }
}
