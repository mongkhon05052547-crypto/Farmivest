using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopController : MonoBehaviour
{
    [Header("Player Status In Shop")]
    [SerializeField] int point;

    [Header("Tools")]
    [SerializeField] Button toolsSctionBtn;
    [SerializeField] GameObject toolsSctionObj;
    [SerializeField] Button selectWaterOfLifebtn;
    [SerializeField] Button selectRemoveInsectDebuffsbtn;
    [SerializeField] Button selectRemovePoisonDebuffsbtn;
    [SerializeField] Button selectMusicbtn;
    [SerializeField] Button selectRemoveRegressionDebuffbtn;
    [SerializeField] Button selectWaterOfLifeMagnifyingGlassbtn;
    [SerializeField] Button selectBloodBoostingbtn;

    [Header("Upgrade")]
    [SerializeField] Button upgradeSectionBtn;
    [SerializeField] GameObject upgradeSectionObj;

    void Awake()
    {
        toolsSctionBtn.onClick.AddListener(() => ChangeSction(1));
        upgradeSectionBtn.onClick.AddListener(() => ChangeSction(2));
    }
    void Start()
    {
        ChangeSction(0);
    }

    void ChangeSction(int _section)
    {
        toolsSctionBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-445, -135);
        upgradeSectionBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-228.7f, -135);
        toolsSctionObj.SetActive(false);
        upgradeSectionObj.SetActive(false);
        if (_section == 1)
        {
            toolsSctionBtn.GetComponent<RectTransform>().anchoredPosition += new Vector2(0, 20f);
            toolsSctionObj.SetActive(true);
        }
        if (_section == 2)
        {
            upgradeSectionBtn.GetComponent<RectTransform>().anchoredPosition += new Vector2(0, 20f);
            upgradeSectionObj.SetActive(true);
        }
    }
}
