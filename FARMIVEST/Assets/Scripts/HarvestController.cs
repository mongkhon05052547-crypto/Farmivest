using TMPro;
using UnityEngine;

public class HarvestController : MonoBehaviour
{
    [SerializeField] TMP_Text havestPoint;
    [SerializeField] int currentPointHarvest;
    public void AddPointHavest(int _point)
    {
        currentPointHarvest += _point;
        havestPoint.text = "แต้มเก็บเกียว : " + currentPointHarvest.ToString();
        GameManager.Instance.spawnEnCtr.SpawnMonster();
    }
}
