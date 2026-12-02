using System.Collections;
using UnityEngine;

public class SpawnEnemyController : MonoBehaviour
{
    [SerializeField] GameObject[] positionSpawnEnemy;
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] int countHaveEnemy;
    // [SerializeField] int amountEnemyRegister;

    public void SpawnMonster()
    {
    }

    IEnumerator DelaySpawn(int _amountEmemy)
    {
        int _countRoundSpawn = 0;
        for (int i = 0; i < _amountEmemy; i++)
        {
            Instantiate(enemyPrefab,
                    positionSpawnEnemy[Random.Range(0, positionSpawnEnemy.Length)].transform.position,
                    enemyPrefab.transform.rotation);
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

}
