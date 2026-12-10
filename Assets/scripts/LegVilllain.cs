using UnityEngine;

public class LegVilllain : MonoBehaviour
{
    [Header("다리")]
    public Transform[] leg;

    public float legPower = 15f; //빌런이 다리 벌리는 힘 (테스트 후 값 조정할 것)
    public float spacePower = 8f; // 플레이어가 스페이스로 오므리게 하는 힘 (테스트 후 값 조정할 것)
    public float maxAngle = 35f;
    public float minAngle = -15f;

    private float currentAngle = 50f;
    private bool isDefeated = false;
    private VillainCommon common;

    void Start()
    {
        common = GetComponent<VillainCommon>();
        if (leg == null || leg.Length <2 )
        {
            Debug.LogError("빌런 다리를 연결하세요");
            return;
        }
    }

    public void Attack()
    {
        if (isDefeated) return;
        currentAngle -= spacePower;
        if(currentAngle <= 0f )
        {
            currentAngle = 0f;
            UpdateLeg();
            DefeatVillain();
        }
    }
    // Update is called once per frame

    //코드 작성 후 잘못된 부분 없는지 AI에게 확인받음
    void Update()
    {
        if (isDefeated || leg == null || leg.Length < 2) return;

        currentAngle += legPower * Time.deltaTime;
        currentAngle= Mathf.Clamp(currentAngle, 0f, 100f);

        UpdateLeg();
    }

    //다리 각도 계산 AI에게 질문함
    void UpdateLeg()
    {
        float ratio = currentAngle / 100f; //0~100을 0.0~1.0 비율로 변환해줌
        float angle = Mathf.Lerp(minAngle, maxAngle, ratio);

        leg[0].localRotation = Quaternion.Euler(0f, -angle, 0f);//왼쪽 다리임
        leg[1].localRotation = Quaternion.Euler(0f, angle, 0f);//오른쪽
    }
    void DefeatVillain()
    {
        isDefeated = true;
        Debug.Log("쩍벌 빌런 퇴치");

        if (common != null)
        {
            common.Interact();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
