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

        switch (type)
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

    public void Setup(Spawner spawnerRef, Transform seat, bool pSeat)
    {
        spawner = spawnerRef;
        mySeat = seat;
        ispSeat = pSeat;
    }
    public void Interact()
    {
        if (isFinished) return;
        isFinished = true;

        if (GameStatus.Instance != null)
            GameStatus.Instance.KillCount(type);

        if (Stress.instance != null)
            Stress.instance.Win(winStress);

        if (spawner != null)
        {
            spawner.VillainDead(mySeat, ispSeat);
        }
        Destroy(gameObject);
    }
    public void Fail()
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
   

    // Update is called once per frame
    void Update()
    {
        
    }
}
