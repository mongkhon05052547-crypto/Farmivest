using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EnemyBasic : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] Animator anim;
    [SerializeField] float dieAnimation;

    public int maxHp;
    public int currentHp;
    public int speedMove;
    public float stopDistan;
    public int damage;
    public float delayDoDamage;
    public float delayNextDoDamage;


    #region Die
    bool isDie;
    bool onGrinder;
    bool canHarvest;
    Coroutine coProgressHoldHavest;
    [Header("Die")]
    [SerializeField] bool onHoldHavest;
    [Header("Effect Havest Bar")]
    [SerializeField] GameObject progressBarHavestObj;
    [SerializeField] Image progressBarHavest;

    Vector3 pointDie;
    #endregion

    PlotController target;

    [SerializeField] GameObject hitEffect;

    Coroutine coSlowMove;
    void Awake()
    {
        currentHp = maxHp;
    }

    void Start()
    {
        GetPlotTarget();
    }

    void GetPlotTarget()
    {
        List<PlotController> _pltC = new List<PlotController>();
        for (int i = 0; i < GameManager.Instance.allPlot.Count; i++)
        {
            if (GameManager.Instance.allPlot[i].havePlant == true)
            {
                _pltC.Add(GameManager.Instance.allPlot[i]);
            }
        }
        if (_pltC.Count == 0) return;
        target = _pltC[Random.Range(0, _pltC.Count)];
        StartCoroutine(MoveToPlant());
        Flip();
    }

    void Flip()
    {
        if (target == null) return;

        Vector3 scale = transform.localScale;
        if (target.transform.position.x > transform.position.x)
        {
            // เป้าหมายอยู่ทางขวา -> หันขวา
            scale.x = Mathf.Abs(scale.x);
        }
        else if (target.transform.position.x < transform.position.x)
        {
            // เป้าหมายอยู่ทางซ้าย -> หันซ้าย
            scale.x = -Mathf.Abs(scale.x);
        }
        transform.localScale = scale;
    }

    IEnumerator MoveToPlant()
    {
        float _distan = 9999;
        anim.SetTrigger("Move");
        Flip();
        while (_distan > stopDistan)
        {
            if (target.havePlant == false)
            {
                GetPlotTarget();
            }
            _distan = Vector3.Distance(transform.position, target.transform.position);
            float _step = speedMove * Time.deltaTime;
            if (GameManager.Instance.enemyCanMove)
            {
                transform.position = Vector3.MoveTowards(transform.position, target.transform.position, _step);
            }
            yield return null;
        }
        StartCoroutine(LoopAttack());
    }

    IEnumerator LoopAttack()
    {
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(delayDoDamage);
        target.TakeDamage(damage);
        yield return new WaitForSeconds(delayNextDoDamage);
        if (target.havePlant == false)
        {
            GetPlotTarget();
            StartCoroutine(MoveToPlant());
            yield break;
        }
        StartCoroutine(LoopAttack());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (canHarvest)
        {
            if (coProgressHoldHavest != null)
            {
                StopCoroutine(coProgressHoldHavest);
                coProgressHoldHavest = null;
                progressBarHavestObj.SetActive(false);
            }

            if (onGrinder)
            {
                if (GameManager.Instance.griCtrl.RequestAddTargetCreateLifeWater())
                {
                    Destroy(gameObject);
                }
                else
                {
                    transform.position = pointDie;
                }
            }
            else
            {
                transform.position = pointDie;
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!isDie)
        {
            coSlowMove = StartCoroutine(DelaySlowFromPlayerHit());
            hitEffect.SetActive(false);
            hitEffect.transform.localScale = new Vector3(Random.Range(0.5f, 1), Random.Range(0.5f, 1), Random.Range(0.5f, 1));
            hitEffect.SetActive(true);
            currentHp--;
            if (currentHp <= 0 && !isDie)
            {
                isDie = true;
                StopAllCoroutines();
                StartCoroutine(CoCallDie(false));
            }
        }
        else
        {
            if (!canHarvest) return;
            coProgressHoldHavest = StartCoroutine(CountDelayHoldHavest());
        }
    }


    IEnumerator DelaySlowFromPlayerHit()
    {
        yield return new WaitForSeconds(2);
    }

    IEnumerator CoCallDie(bool _clear)
    {
        anim.SetTrigger("Die");
        yield return new WaitForSeconds(dieAnimation);
        GameManager.Instance.spawnEnCtr.CallEnemyDie();
        pointDie = transform.position;
        StopAllCoroutines();
        if (_clear)
        {
            Destroy(gameObject);
        }
        else
        {
            canHarvest = true;
        }
    }

    public void DieAndReset()
    {
        StartCoroutine(CoCallDie(true));
    }

    #region Die
    IEnumerator CountDelayHoldHavest()
    {
        yield return new WaitForSeconds(0f);

        progressBarHavestObj.SetActive(true);
        float _time = 0;
        while (_time < 1f)
        {
            _time += Time.deltaTime;
            progressBarHavest.fillAmount = _time / 1f;
            yield return null;
        }
        onHoldHavest = true;
        progressBarHavestObj.SetActive(false);

        while (onHoldHavest)
        {
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            // 2. แปลงเป็นพิกัดในเกมผ่านกล้อง Main Camera
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
            worldPos.z = 0f; // ล็อคแกน Z ไว้ที่ 0 ให้ตรงกับระนาบ 2D
                             // 3. ย้ายตำแหน่งเมาส์ Sprite
            transform.position = worldPos;
            yield return null;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        onGrinder = true;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        onGrinder = false;
    }
    #endregion
}
