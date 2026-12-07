using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GrinderController : MonoBehaviour
{
    [SerializeField] Animator anim;

    [SerializeField] public int currentTargetStack;
    [SerializeField] public int maxTargetStack;
    [SerializeField] public float durationCreateLiftWater;

    [SerializeField] GameObject progressBarCreateLifeWaterObj;
    [SerializeField] Image progressBarCreateLifeWater;
    [SerializeField] TMP_Text targetStackText;

    Coroutine coOnProgress;
    void Awake()
    {
        UpdateTextStackTarget();
    }

    public bool RequestAddTargetCreateLifeWater()
    {
        bool _canAdd = false;
        if (currentTargetStack < maxTargetStack)
        {
            AddTargetCreateLifeWater();
            _canAdd = true;
        }
        return _canAdd;
    }

    void AddTargetCreateLifeWater()
    {
        currentTargetStack++;
        UpdateTextStackTarget();
        if (coOnProgress == null)
        {
            coOnProgress = StartCoroutine(ProgressCreateLifeWater());
        }
    }

    IEnumerator ProgressCreateLifeWater()
    {
        progressBarCreateLifeWaterObj.SetActive(true);
        while (currentTargetStack > 0)
        {
            anim.SetBool("OnPreceed", true);
            anim.SetTrigger("Preceed");
            float _time = 0;
            while (_time < durationCreateLiftWater)
            {
                _time += Time.deltaTime;
                progressBarCreateLifeWater.fillAmount = _time / durationCreateLiftWater;
                yield return null;
            }
            anim.SetTrigger("Finish");
            GameManager.Instance.toolsCtr.AddLifeWater(1);
            currentTargetStack--;
            UpdateTextStackTarget();
        }
        anim.SetBool("OnPreceed", false);
        currentTargetStack = 0;
        UpdateTextStackTarget();
        progressBarCreateLifeWaterObj.SetActive(false);
        coOnProgress = null;
    }

    void UpdateTextStackTarget()
    {
        targetStackText.text = currentTargetStack.ToString() + " / " + maxTargetStack;
    }

}
