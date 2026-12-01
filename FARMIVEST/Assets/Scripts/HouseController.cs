using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class HouseController : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] CanvasGroup nightFilter;

    bool canCallToNight = true;

    public void OnPointerDown(PointerEventData eventData)
    {
        
    }

    void ToNight()
    {
        canCallToNight = false;
        StartCoroutine(ControlerNightFilter(true));
    }

    void ToNewDay()
    {
        canCallToNight = true;
        StartCoroutine(ControlerNightFilter(false));
    }

    IEnumerator ControlerNightFilter(bool _isNight)
    {
        if (_isNight)
        {
            while (nightFilter.alpha < 1f)
            {
                nightFilter.alpha += Time.deltaTime;
                yield return null;
            }
            nightFilter.alpha = 1f;
        }
        else
        {
            while (nightFilter.alpha > 0f)
            {
                nightFilter.alpha -= Time.deltaTime;
                yield return null;
            }
            nightFilter.alpha = 0f;
        }
    }

}
