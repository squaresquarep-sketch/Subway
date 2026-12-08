using UnityEngine;

public class LegVilllain : MonoBehaviour
{
    [Header("다리")]
    public GameObject[] leg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (leg == null || leg.Length == 0)
        {
            Debug.LogError("빌런 다리를 연결하세요");
            return;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
