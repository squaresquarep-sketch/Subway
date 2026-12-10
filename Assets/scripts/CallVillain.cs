using UnityEngine;
using System.Collections;
using Unity.Burst.Intrinsics;

public class CallVillain : MonoBehaviour
{
    public GameObject phone;
    public AudioSource callAudio; //소리 일단 코드 넣음
    public int maxClicks = 3;

    private int currentClicks = 0;
    private bool isCleared = false;
    private VillainCommon common;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        common = GetComponent<VillainCommon>();

        if (callAudio != null && !callAudio.isPlaying)
        {
            callAudio.Play();
        }
    }
    public void ClickTarget()
    {
        if (isCleared) return;

        currentClicks++;

        // 3번 클릭 달성!
        if (currentClicks >= maxClicks)
        {
            isCleared = true;
            StartCoroutine(ClearRoutine());
        }

    }
    IEnumerator ClearRoutine()
    {
        if (common != null)
        {
            common.CancelInvoke(nameof(VillainCommon.Fail));
        }
        if (phone != null) phone.SetActive(false);
        if (callAudio != null) callAudio.Stop();

        yield return new WaitForSeconds(0.5f);

        if (common !=null)
        {
            common.Interact();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
