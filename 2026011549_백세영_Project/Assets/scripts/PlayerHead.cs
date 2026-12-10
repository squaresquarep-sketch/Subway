using UnityEngine;

public class PlayerHead : MonoBehaviour
{
    [Header("Camera")]
    public Transform playerCamera;
    public float mouseSensitivity = 350f;

    [Header("상호작용")]
    public float Distance = 50f; //흰 점 감지 최대 거리
    private float xRotation = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; //중앙에 커서 고정하기
        Cursor.visible = false; //안보이기
    }

    // Update is called once per frame
    void Update()
    {
        CameraControl();
        CheckInteraction();
    }

    void CameraControl() //머리 회전하기
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

    }

    void CheckInteraction()
    {
        Ray ray = new Ray(playerCamera.position, playerCamera.forward); //Raycast 씀
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Distance))
        {
            VillainCommon villain = hit.collider.GetComponentInParent<VillainCommon>();
            if (villain == null) return;
            
            //빌런별 처리 방법 Ai에게 질문함
            if (villain.type == VillainCommon.villainType.leg) //쩍벌 빌런일 때
            {
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    LegVilllain legVillain =villain.GetComponent<LegVilllain>();
                    if (legVillain != null) legVillain.Attack();
                }
            }
            else if (villain.type == VillainCommon.villainType.call) //통화 빌런일 때
            {
                if (hit.collider.CompareTag("CallTarget") && Input.GetMouseButtonDown(0)){
                    CallVillain callVillain = villain.GetComponent<CallVillain>();
                    if (callVillain != null) callVillain.ClickTarget();
                }
                
            }
            else if (villain.type == VillainCommon.villainType.pregS) //임산부석 빌런일 때
            {
                if (Input.GetMouseButtonDown(0))
                {
                    villain.Interact();
                }
            }
        }
    }
}
