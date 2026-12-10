using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Spawner : MonoBehaviour
{
    [Header("빌런")]
    public GameObject[] villainPrefab;
    public GameObject[] pSeatPrefab;

    [Header("일반 npc")]
    public GameObject[] npcPrefab;

    [Header("스폰 위치")]
    public Transform[] seats;
    public Transform[] pseats;

    // npc스폰, 빌런 리스폰 주기
    public float npcSpawnInterval = 10f;
    public float villainRespawn = 3f;

    public int startVillainCount = 2;
    public int maxVillainCount = 11; //최대로 스폰 가능한 빌런 수
    public float increaseInterval = 20f; //빌런 수가 1명씩 늘어나는 시간
    public float pVillainCheckT = 15f; //임산부석 빌런 등장 체크 시간


    private int targetingVillain;

    //AI에게 질문해 작성한 부분임
    private List<Transform> villains = new List<Transform>(); //현재 빌런이 차지한 좌석
    // 1. 기존 private List<GameObject> NPC = new List<GameObject>(); 지우고 아래로 교체
    private Dictionary<Transform, GameObject> npcBySeat = new Dictionary<Transform, GameObject>(); //현재 npc 오브젝트 목록
    private List<Transform> gotPSeats = new List<Transform>(); //차지된 임산부석
    //


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetingVillain = startVillainCount;
        Invoke("StartSpawning", 0.3f);
    }


   void StartSpawning()
    {
        for (int i = 0; i<targetingVillain; i++)
        {
            SpawnVillain(false);
        }
        if (Random.value <= 0.5f) //50프로 확률로 임산부석 빌런 초기 생성
        {
            SpawnVillain(true);
        }
        RespawnNPC();
        InvokeRepeating("DifficultyIncreasing", increaseInterval, increaseInterval);
        InvokeRepeating("SpawnPSeatVillain", pVillainCheckT, pVillainCheckT);
        //>>타이머 시작하기
    }

    void DifficultyIncreasing()
    {
        if (targetingVillain < maxVillainCount)
        {
            targetingVillain++;
            SpawnVillain(false);
            Debug.Log("난이도 상승, 현재 빌런 수 : " + targetingVillain);
        }
    }

    // 2. RespawnNPC() AI에게 질문함
    void RespawnNPC()
    {
        foreach (var npc in npcBySeat.Values)
        {
            if (npc != null) Destroy(npc);
        }
        npcBySeat.Clear();

        if (npcPrefab != null && npcPrefab.Length > 0)
        {
            List<Transform> freeSnpc = new List<Transform>(seats);
            foreach (Transform got in villains) freeSnpc.Remove(got);

            int npcCount = Mathf.Max(1, freeSnpc.Count / 2);
            for (int i = 0; i < npcCount; i++)
            {
                if (freeSnpc.Count == 0) break;

                int seatIndex = Random.Range(0, freeSnpc.Count);
                Transform selectedSeat = freeSnpc[seatIndex];
                freeSnpc.RemoveAt(seatIndex);

                GameObject newNPC = InstantiateSingle(npcPrefab, selectedSeat);
                npcBySeat[selectedSeat] = newNPC; // 어느 자리에 앉혔는지 기록
            }
        }
        Invoke("RespawnNPC", npcSpawnInterval);
    }

    void SpawnPSeatVillain() //임산부 석이 비어있으면 확률적으로 임산부석 빌런 추가하기
    {
        if(gotPSeats.Count<pseats.Length && Random.value <= 0.6f)
        {
            SpawnVillain(true);
        }
    }

    void SpawnVillain(bool isPregnantSeat)
    {
        if (isPregnantSeat)
            //AI에게 질문한 것 기반으로 적성함
        {
            List<Transform> freePSeats = new List<Transform>(pseats);
            foreach (Transform got in gotPSeats) freePSeats.Remove(got);

            if (freePSeats.Count == 0) return;

            Transform selectePSeat = freePSeats[Random.Range(0, freePSeats.Count)];
            gotPSeats.Add(selectePSeat);

            GameObject villainOBJ = InstantiateSingle(pSeatPrefab, selectePSeat);
            VillainCommon v = villainOBJ.GetComponent<VillainCommon>();
            if (v != null) v.Setup(this, selectePSeat, true);
        }
        else
        {
            //위에서 작성한 if문을 참고해 스스로 작성해봄
            List<Transform> freeSeats = new List<Transform>(seats);
            foreach (Transform got in villains) freeSeats.Remove(got);
            if (freeSeats.Count ==0) return;

            Transform selectedSeat = freeSeats[Random.Range(0, freeSeats.Count)];
            villains.Add(selectedSeat);

            // 빌런이 앉을 자리에 일반 NPC가 있었다면 먼저 제거하게 수정
            if (npcBySeat.ContainsKey(selectedSeat))
            {
                if (npcBySeat[selectedSeat] != null) Destroy(npcBySeat[selectedSeat]);
                npcBySeat.Remove(selectedSeat);
            }

            GameObject villainOBJ = InstantiateSingle(villainPrefab, selectedSeat);
            VillainCommon v = villainOBJ.GetComponent<VillainCommon>();
            if (v != null) v.Setup(this, selectedSeat, false);
        }
    }

    public void VillainDead(Transform freedSeat, bool wasPregnantSeat)
    {
        if (wasPregnantSeat)
        {
            gotPSeats.Remove(freedSeat);
        }
        else
        {
            villains.Remove(freedSeat);
        }
        StartCoroutine(RespawnVillainDelay(villainRespawn, wasPregnantSeat ));
    }

    IEnumerator RespawnVillainDelay(float delay, bool isPregnantSeat)
    {
        yield return new WaitForSeconds(delay);
        SpawnVillain(isPregnantSeat);
    }

    
    GameObject InstantiateSingle(GameObject[] prefab, Transform seat)
    {
        int prefabIndex = Random.Range(0, prefab.Length);
        GameObject spawned = Instantiate(prefab[prefabIndex], seat.position, seat.rotation);
        return spawned;
    }
}
