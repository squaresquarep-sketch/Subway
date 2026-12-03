using UnityEngine;

public class VillainLooks : MonoBehaviour
{
    [Header("빌런")]
    public Renderer faceRenderer; //빌런 머리
    public Renderer[] upclothRenderer; //빌런 옷 (몸통, 팔 두짝)
    public Renderer[] pantsRenderer; // 빌런 바지 (다리)
    [Header("랜덤 material")]
    public Material[] faceMaterial; // 빌런 표정
    public Material[] clothMaterial; //옷 색
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (faceRenderer != null && faceMaterial.Length >0) //얼굴 랜덤 생성 부분
        {
            int randomFaceIndex=Random.Range(0, faceMaterial.Length); //랜덤 범위
            faceRenderer.material= faceMaterial[randomFaceIndex]; //
        }

        if (upclothRenderer != null && clothMaterial.Length>0)
        {
            int randomClothIndex=Random.Range(0, clothMaterial.Length);
            Material cloth = clothMaterial[randomClothIndex];

            foreach (Renderer part in upclothRenderer) //foreach- 반복문 for문 보다 간단하게 쓸 수 있음
            {
                if (part != null)
                {
                    part.material = cloth;
                }
            }
        }

        if (pantsRenderer != null && clothMaterial.Length >0)
        {
            int randomPantsIndex = Random.Range(0, clothMaterial.Length);
            Material pants = clothMaterial[randomPantsIndex];

            foreach (Renderer part in pantsRenderer)
            {
                if (part != null)
                {
                    part.material = pants;
                }
            }
        }
    }
}
