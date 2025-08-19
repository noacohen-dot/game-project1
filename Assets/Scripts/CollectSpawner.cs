using System.Collections;
using UnityEngine;

public class CollectSpawner : MonoBehaviour
{
    [SerializeField] SquareCollectable collectablePrefab;
    [SerializeField] int spawnAmount = 2;
    [SerializeField] float spawnDelay = 3f;
    [SerializeField] Transform maxBound;
    [SerializeField] Transform minBound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(spawnCoinsOverTime());


    }
    IEnumerator spawnCoinsOverTime()
    {
        for(int i=0;i< spawnAmount; i++)
        {
            yield return new WaitForSeconds(spawnDelay);
            Instantiate(collectablePrefab,GetRandomSpawn(), Quaternion.identity);
        }
    }
 
    private Vector2 GetRandomSpawn()
    {
        return new Vector2(Random.Range(minBound.position.x, maxBound.position.x), 
                            Random.Range(maxBound.position.y, minBound.position.y));
    }
}
