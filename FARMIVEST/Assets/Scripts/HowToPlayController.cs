using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum StateGif
{
    Plant, Harvest, CreateWater, KillEnemy
}

public class HowToPlayController : MonoBehaviour
{
    [Header("ShowGif")]
    [SerializeField] Button openHowToPlayBtn;
    [SerializeField] Button closeHowToPlayBtn;
    [SerializeField] GameObject howToPlayPanal;
    [Header("ShowGif")]
    [SerializeField] Button killEnemyBtn;
    [TextArea(0, 10)]
    [SerializeField] string killEnemyDes;
    [Header("ShowGif")]
    [SerializeField] Button createWateLiftBtn;
    [TextArea(0, 10)]
    [SerializeField] string createWateLiftDes;
    [Header("ShowGif")]
    [SerializeField] Button havestPlantBtn;
    [TextArea(0, 10)]
    [SerializeField] string havestPlantDes;
    [Header("ShowGif")]
    [SerializeField] Button plantBtn;
    [TextArea(0, 10)]
    [SerializeField] string plantDes;

    [Header("ShowGif")]
    [SerializeField] GameObject panalShowGif;
    [SerializeField] Animator animShowGif;
    [SerializeField] TMP_Text descriptionText;

    bool inGuide;

    void Start()
    {
        openHowToPlayBtn.onClick.AddListener(OpenPanal);
        closeHowToPlayBtn.onClick.AddListener(ClosePanal);
        killEnemyBtn.onClick.AddListener(OpenKillEnemyPanal);
        createWateLiftBtn.onClick.AddListener(OpenCreateWateLiftPanal);
        havestPlantBtn.onClick.AddListener(OpenHavestPlantPanal);
        plantBtn.onClick.AddListener(OpenPlantPanal);
    }

    public void OpenGifShow(StateGif _state)
    {
        inGuide = true;
        OffAllPanal();
        panalShowGif.SetActive(true);
        animShowGif.SetTrigger(_state.ToString());
    }

    public void OpenHavestPlantPanal()
    {
        descriptionText.text = havestPlantDes;
        OpenGifShow(StateGif.Harvest);
    }

    public void OpenCreateWateLiftPanal()
    {
        descriptionText.text = createWateLiftDes;
        OpenGifShow(StateGif.CreateWater);
    }

    public void OpenKillEnemyPanal()
    {
        descriptionText.text = killEnemyDes;
        OpenGifShow(StateGif.KillEnemy);
    }

    public void OpenPlantPanal()
    {
        descriptionText.text = plantDes;
        OpenGifShow(StateGif.Plant);
    }

    public void ClosePanal()
    {
        OffAllPanal();
        if (inGuide == true)
        {
            inGuide = false;
            OffAllPanal();
        }
        else
        {
            howToPlayPanal.SetActive(false);
            OffAllPanal();
        }

    }

    public void OpenPanal()
    {
        howToPlayPanal.SetActive(true);
    }

    void OffAllPanal()
    {
        panalShowGif.SetActive(false);
    }
}
