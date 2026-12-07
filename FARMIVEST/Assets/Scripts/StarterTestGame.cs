using UnityEngine;

public class StarterTestGame : MonoBehaviour
{
    public bool setStartState;
    public bool setTools;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (setStartState)
        {
            GameManager.Instance.StartGame();
        }
        if (setTools)
        {
            GameManager.Instance.toolsCtr.SetUpTest();
        }

        foreach (PlotController ap in GameManager.Instance.allPlot)
        {
            ap.durationPlantReceiveLiftWater = 0.5f;
        }
        
        GameManager.Instance.plandingCtrl.delayShowReceiveSeed = 0.5f;
        GameManager.Instance.griCtrl.durationCreateLiftWater = 0.5f;
    }
}
