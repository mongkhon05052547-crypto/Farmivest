using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemyController : MonoBehaviour
{
    [SerializeField] GameObject[] positionSpawnEnemyLeft;
    [SerializeField] GameObject[] positionSpawnEnemyRight;
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] int countHaveEnemy;
    [SerializeField] List<EnemyBasic> currentEnemyHave;

    public void SpawnMonster()
    {
    }

    IEnumerator DelaySpawn(int _amountEmemy)
    {
        int _countRoundSpawn = 0;
        Vector3 _positionSpawn = Vector3.zero;
        for (int i = 0; i < _amountEmemy; i++)
        {

            if (Random.Range(1, 3) == 1)
            {
                _positionSpawn = new Vector3(positionSpawnEnemyLeft[0].transform.position.x,
                Random.Range(positionSpawnEnemyLeft[0].transform.position.y, positionSpawnEnemyLeft[1].transform.position.y),
                positionSpawnEnemyLeft[1].transform.position.z);
            }
            else
            {
                _positionSpawn = new Vector3(positionSpawnEnemyRight[0].transform.position.x,
                Random.Range(positionSpawnEnemyRight[0].transform.position.y, positionSpawnEnemyRight[1].transform.position.y),
                positionSpawnEnemyRight[1].transform.position.z);
            }
            currentEnemyHave.Add(Instantiate(enemyPrefab, _positionSpawn, enemyPrefab.transform.rotation).GetComponent<EnemyBasic>());
            countHaveEnemy++;
            _countRoundSpawn++;
            yield return new WaitForSeconds(1);
            if (_countRoundSpawn == 5)
            {
                _countRoundSpawn = 0;
                yield return new WaitForSeconds(3);
            }
        }
    }

    public void CallEnemyDie()
    {
        countHaveEnemy--;
        if (countHaveEnemy == 0)
        {

        }
    }

    public void RegisterEnemy(int _pointMaxExp)
    {
        int _amountEnemyAdd = _pointMaxExp / 100;
        StartCoroutine(DelaySpawn(_amountEnemyAdd));
    }


    public void ResetAllEnemy()
    {
        foreach (EnemyBasic ceh in currentEnemyHave)
        {
            if (ceh != null)
            {
                ceh.DieAndReset();
            }
        }
        currentEnemyHave.Clear();
    }
}
