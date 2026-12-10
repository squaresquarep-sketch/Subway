using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Stress : MonoBehaviour
{
    public static Stress instance;

    public float maxStress = 100f;
    public float startStress = 0f;
    

    public Slider stressSlider;
    private bool isGameOver = false;

    void Awake()
    {
        instance = this;
    }
    
    
    void Update()
    {
        if (isGameOver) return;
        if (stressSlider != null)
        {
            stressSlider.value = startStress / maxStress;
        }

        if (startStress >= maxStress)
        {
            startStress = maxStress;
            isGameOver = true;
            if (GameStatus.Instance != null)
            {
                GameStatus.Instance.EndGame();
            }
        }
    }

    public void AddStress(float amount) //빌런 처치 실패했을 떄
    {
        if (isGameOver) return;
        startStress = Mathf.Clamp(startStress + amount, 0f, maxStress);
   
        
    }

    public void Win(float amount) //빌런 처치하면 스트레스 깎아줌
    {
        if (isGameOver) return;
        startStress=Mathf.Clamp(startStress - amount,0f, maxStress);
    }
}
