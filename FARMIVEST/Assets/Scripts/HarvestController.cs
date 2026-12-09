using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HarvestController : MonoBehaviour
{
    [SerializeField] TMP_Text havestPoint;
    [SerializeField] int currentPointHarvest;
    public List<GameObject> allPlantHavest;
    public int countPlantCanHavest;

    public void AddPointHavest(int _point, GameObject _plant = null)
    {
        currentPointHarvest += _point;
        countPlantCanHavest++;
        havestPoint.text = "แต้มเก็บเกียว : " + currentPointHarvest.ToString();
        GameManager.Instance.spawnEnCtr.SpawnMonster();
        if (_plant != null)
        {
            allPlantHavest.Add(_plant);
        }
    }
}
