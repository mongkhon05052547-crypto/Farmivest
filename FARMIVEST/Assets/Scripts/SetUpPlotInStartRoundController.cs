using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetUpPlotInStartRoundController : MonoBehaviour
{
    [SerializeField] int currentMaxSeed;
    [SerializeField] int[] maxSeedLv;
    [SerializeField] int countLvGame;

    [Header("BtnClickRndSeed")]
    [SerializeField] GameObject rndSeed_Panal;
    [SerializeField] Button getRndSeedBtn;

    [Header("SeedShow")]
    [SerializeField] GameObject showReceiveSeed;
    [SerializeField] GameObject nodeShowIconAllSeedGet;
    [SerializeField] List<Image> iconSeed;
    public float delayShowReceiveSeed = 5;

    [Header("StatSeed")]
    [SerializeField] int[] statSeedGet = new int[15];
    [SerializeField] int nextStatSeedGet = 2;
    [SerializeField] int countAddSeed = 0;
    [SerializeField] int stepUpSeedTire = 6;

    void Awake()
    {
        getRndSeedBtn.onClick.AddListener(OnClickGetSeed);
    }

    public void StartPlandingState()
    {
        GameManager.Instance.ChangeMainUiPanal(MainUiState.Planding);
    }

    void OnClickGetSeed()
    {
        StartCoroutine(ProgressShowReceiveSeed());
    }

    IEnumerator ProgressShowReceiveSeed()
    {
        showReceiveSeed.SetActive(true);
        if (countLvGame > maxSeedLv.Length - 1)
        {
            currentMaxSeed = 15;
        }
        else
        {
            currentMaxSeed = maxSeedLv[countLvGame];
        }
        countLvGame++;

        foreach (Image _mgS in iconSeed)
        {
            _mgS.gameObject.SetActive(false);
        }

        bool upgradedThisRun = false;
        for (int i = 0; i < currentMaxSeed; i++)
        {
            iconSeed[i].gameObject.SetActive(true);
            iconSeed[i].sprite = GameManager.Instance.seedLV123List[statSeedGet[i] - 1];
            GameManager.Instance.plantDataCtr.AddSeed(GameManager.Instance.ChangeIntToSeedTier(statSeedGet[i]));
            countAddSeed = (countAddSeed + 1) % stepUpSeedTire;
            bool _haveSeedUp = false;
            if (!upgradedThisRun && countAddSeed == 0 && nextStatSeedGet <= 3)
            {
                for (int a = 0; a < statSeedGet.Length; a++)
                {
                    if (statSeedGet[a] < nextStatSeedGet)
                    {
                        statSeedGet[a] = nextStatSeedGet;
                        _haveSeedUp = true;
                        upgradedThisRun = true;
                        break;
                    }
                }
                if (!_haveSeedUp)
                {
                    nextStatSeedGet++;
                    upgradedThisRun = true;
                }
            }
        }
        yield return new WaitForSeconds(delayShowReceiveSeed);
        showReceiveSeed.SetActive(false);
        rndSeed_Panal.SetActive(true);
    }

    [ContextMenu("AddIconSeedShowObj")]
    void AddIconSeedShowObj()
    {
        for (int i = 0; i < nodeShowIconAllSeedGet.transform.childCount; i++)
        {
            iconSeed.Add(nodeShowIconAllSeedGet.transform.GetChild(i).GetComponent<Image>());
        }
    }

    [ContextMenu("SetStatSeedGet")]
    void SetStatSeedGet()
    {
        for (int i = 0; i < statSeedGet.Length; i++)
        {
            statSeedGet[i] = 1;
        }
    }
}
