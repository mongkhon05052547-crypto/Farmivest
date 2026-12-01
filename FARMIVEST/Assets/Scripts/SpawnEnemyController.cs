using UnityEngine;

public class SpawnEnemyController : MonoBehaviour
{
    [SerializeField] GameObject[] positionSpawnEnemy;
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] int countHaveEnemy;

    public void SpawnMonster()
    {
        Instantiate(enemyPrefab,
        positionSpawnEnemy[Random.Range(0, positionSpawnEnemy.Length)].transform.position,
        enemyPrefab.transform.rotation);
        countHaveEnemy++;
    }

    public void CallEnemyDie()
    {
        countHaveEnemy--;
        if (countHaveEnemy == 0)
        {
            
        }
    }
}
