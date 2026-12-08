using UnityEngine;


public class VillainSpawner : MonoBehaviour
{
    [Header("빌런")]
    public GameObject[] villainPrefab;
    [Header("임산부석 빌런")]
    public GameObject[] pSeatPrefab;
    [Header("스폰 위치")]
    public Transform[] seats;

    public enum GameMode { Play, Hard }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (villainPrefab == null || villainPrefab.Length == 0)
        {
            Debug.LogError("villain Prefabs를 연결하세요"); 
            return;
        }
        if (pSeatPrefab == null || pSeatPrefab.Length == 0)
        {
            Debug.LogError("pSeatvillain Prefabs를 연결하세요");
            return;
        }
        if (seats == null || seats.Length == 0)
        {
            Debug.LogError("seats를 연결하세요");
            return;
        }
        Invoke("SpawnV", 1f);
    }

    void SpawnV()
    {
        if (!GameManager.instance.IsPlaying())
        {
            Invoke("SpawnOne", 0.5f);
            return;
        }

        
        int seatsIndex = Random.Range(0, seats.Length); //자리 랜덤 선택
        Transform seat = seats[seatsIndex];

        int villainIndex = Random.Range(0, villainPrefab.Length);
        GameObject villain = villainPrefab[villainIndex];
        GameObject villainSpawn = Instantiate(villain, seat.position, seat.rotation); //빌런 소환하기

        
    }

}
