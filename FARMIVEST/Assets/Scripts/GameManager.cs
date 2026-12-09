using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum ImprintQusets
{
    None, LifeWater, KillBug, AntiPoison, PlayMusic, AntiReverse, HpPotion
}

public enum MainUiState
{
    MainGamePlay, DataInPlot, Planding
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlantDataController plantDataCtr;
    public ToolsController toolsCtr;
    public HouseController houseCtr;
    public ShopController shopCtr;
    public HarvestController harvestCtr;
    public HowToPlayController howToplayCtr;
    public EventStarterHowToPlayEventController eventStarterCtr;
    public SpawnEnemyController spawnEnCtr;
    public SetUpPlotInStartRoundController plandingCtrl;
    public GrinderController griCtrl;

    [Header("CinemachineCamera")]
    [SerializeField] CinemachineCamera vcamMain;
    [SerializeField] CinemachineCamera vcamZoom;

    [Header("UiZone")]
    [SerializeField] GameObject mainGamePlayUiPanal;
    [SerializeField] GameObject dataInPlotPanal;
    [SerializeField] GameObject plandingStatePabal;

    [Header("UiConfirmHavest")]
    public GameObject panalConfirmHavestObj;
    public Button confirmHavestBtn;
    public Button notConfirmHavestBtn;
    public bool confirmHavest;

    [Header("PlotAndSeed")]
    public Sprite[] seedLV123List;
    public Sprite[] plantLV123List;
    public List<PlotController> allPlot;
    public PlotController currentPlotSelect;

    [Header("Warning")]
    Coroutine coWaring;
    [SerializeField] GameObject warningObj;
    [SerializeField] TMP_Text warningText;

    public bool canPlant;
    public bool enemyCanMove;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        canPlant = true;
        confirmHavestBtn.onClick.AddListener(() => ConfirmHavest(true));
        notConfirmHavestBtn.onClick.AddListener(() => ConfirmHavest(false));
    }

    public void ReturnToMainCam()
    {
        OffAllCam();
        vcamMain.gameObject.SetActive(true);
        currentPlotSelect = null;
        dataInPlotPanal.SetActive(false);
        StartCoroutine(DelayOpenUiDataInPlot(false));
    }

    public void ZoomToPlot(GameObject _targetZoom)
    {
        ResetUiZone();
        OffAllCam();
        vcamZoom.gameObject.SetActive(true);
        vcamZoom.Target.TrackingTarget = _targetZoom.transform;
        StartCoroutine(DelayOpenUiDataInPlot(true));
    }

    IEnumerator DelayOpenUiDataInPlot(bool _input)
    {
        canPlant = false;
        yield return new WaitForSeconds(0.7f);
        if (_input)
        {
            ChangeMainUiPanal(MainUiState.DataInPlot);
        }
        else
        {
            if (enemyCanMove)
            {
                mainGamePlayUiPanal.SetActive(true);
            }
            else
            {
                plandingStatePabal.SetActive(true);
                plandingCtrl.titleQuestPanal.SetActive(true);
            }
        }
        canPlant = true;
    }

    void OffAllCam()
    {
        vcamMain.gameObject.SetActive(false);
        vcamZoom.gameObject.SetActive(false);
    }

    public void WarningTextShow(string _input)
    {
        if (coWaring != null)
        {
            StopCoroutine(coWaring);
        }
        coWaring = StartCoroutine(CallWarningTextShow(_input));
    }
    public IEnumerator CallWarningTextShow(string _input)
    {
        warningObj.SetActive(true);
        warningText.text = _input;
        yield return new WaitForSeconds(3f);
        warningObj.SetActive(false);
        coWaring = null;
    }

    public void StartGame()
    {
        plandingCtrl.StartPlandingState();
    }

    #region Havest
    void ConfirmHavest(bool _valu)
    {
        panalConfirmHavestObj.SetActive(false);
        if (_valu)
        {
            GameObject _plantShow = Instantiate(currentPlotSelect.plantShow.gameObject, currentPlotSelect.plantShow.transform.position,
            currentPlotSelect.plantShow.transform.localRotation);
            _plantShow.transform.localScale = new Vector3(0.7244626f, 0.7244626f, 0.7244626f);
            harvestCtr.AddPointHavest(currentPlotSelect.GetRealPointHavest(), _plantShow);
            currentPlotSelect.plantShow.sprite = null;
            currentPlotSelect.havePlant = false;
            CheckHavePlantInPlot();
        }
        currentPlotSelect.ResetPlantPosition();
        currentPlotSelect = null;
    }

    public void CheckHavePlantInPlot()
    {
        bool _havePlant = false;
        for (int i = 0; i < allPlot.Count; i++)
        {
            if (allPlot[i].havePlant)
            {
                _havePlant = true;
                break;
            }
        }
        if (!_havePlant)
        {
            plandingCtrl.StartPlandingState();
        }
    }
    #endregion

    public int GetSeedTierIndex(SeedTier _tier)
    {
        return System.Array.IndexOf(System.Enum.GetValues(typeof(SeedTier)), _tier);
    }

    public SeedTier ChangeIntToSeedTier(int _input)
    {
        SeedTier tier = SeedTier.Tier1;
        switch (_input)
        {
            case 2:
                tier = SeedTier.Tier2;
                break;
            case 3:
                tier = SeedTier.Tier3;
                break;
        }
        return tier;
    }

    public void ChangeMainUiPanal(MainUiState _state)
    {
        ResetUiZone();
        switch (_state)
        {
            case MainUiState.MainGamePlay:
                ReturnToMainCam();
                break;
            case MainUiState.DataInPlot:
                dataInPlotPanal.SetActive(true);
                break;
            case MainUiState.Planding:
                plandingStatePabal.SetActive(true);
                break;
        }
    }

    public void ResetUiZone()
    {
        mainGamePlayUiPanal.SetActive(false);
        plandingStatePabal.SetActive(false);
        plandingStatePabal.SetActive(false);
    }

    public void OpentAllPlot()
    {
        for (int i = 0; i < allPlot.Count; i++)
        {
            allPlot[i].gameObject.SetActive(false);
        }
        for (int i = 0; i < allPlot.Count; i++)
        {
            allPlot[i].gameObject.SetActive(true);
        }

    }

    public void OpentPlotHavePlants()
    {
        for (int i = 0; i < allPlot.Count; i++)
        {
            if (allPlot[i].havePlant)
            {
                allPlot[i].gameObject.SetActive(true);
            }
            else
            {
                allPlot[i].gameObject.SetActive(false);
            }
        }
    }

    public void StartGamePlayAfterPlanding()
    {
        ChangeMainUiPanal(MainUiState.MainGamePlay);
        OpentPlotHavePlants();
        enemyCanMove = true;
    }

    #region SetPlot
    [Header("SetPlot")]
    public GameObject nodeAllPlot;
    public int maxColumn = 5;
    public float stPosiX = -5;
    public float stPosiY = 0.5f;
    public float xMove = 2;
    public float yMove = -1.5f;
    [ContextMenu("SetAllPlotInFrom")]
    void SetPlotInFrom()
    {
        int _c = nodeAllPlot.transform.childCount;
        allPlot.Clear();
        float _pointX = stPosiX;
        float _pointY = stPosiY;
        int _cCo = 0;
        for (int i = 0; i < _c; i++)
        {
            allPlot.Add(nodeAllPlot.transform.GetChild(i).GetComponent<PlotController>());
            allPlot[i].transform.position = new Vector3(_pointX, _pointY, 0);
            _pointX += xMove;
            _cCo = (_cCo + 1) % maxColumn;
            if (_cCo == 0)
            {
                _pointX = stPosiX;
                _pointY += yMove;
            }
        }
    }
    #endregion


    public void ResetGame()
    {
        SceneManager.LoadScene(0);
    }
}
