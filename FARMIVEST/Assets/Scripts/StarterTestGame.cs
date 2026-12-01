using UnityEngine;

public class StarterTestGame : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.StartGame();
        GameManager.Instance.toolsCtr.SetUpTest();
        foreach( PlotController ap in GameManager.Instance.allPlot)
        {
            ap.durationPlantReceiveLiftWater = 0.5f;
        }
        GameManager.Instance.plandingCtrl.delayShowReceiveSeed = 0.5f;
    }
}
