using UnityEngine;

public class EventStarterHowToPlayEventController : MonoBehaviour
{
    public void StartEventHowToHavestFistTiem()
    {
        GameManager.Instance.howToplayCtr.OpenPanal();
        GameManager.Instance.howToplayCtr.OpenPlantPanal();
    }

}
