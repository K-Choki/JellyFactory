using System.Collections.Generic;
using UnityEngine;

public class PropsRandom : MonoBehaviour
{
    public List<GameObject> propSpawnPoint = new List<GameObject>();
    public List<GameObject> propPrefab = new List<GameObject>();
    void Start()
    {
        SpawnProp();
    }

    void SpawnProp()
    {
        foreach (GameObject sp in propSpawnPoint)
        {
            int rand = Random.Range(0, propPrefab.Count);
            GameObject prop = Instantiate(propPrefab[rand], sp.transform.position, Quaternion.identity);
            prop.transform.parent = sp.transform;
        }
    }
}
