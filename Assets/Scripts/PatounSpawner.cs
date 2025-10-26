using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PatounSpawner : MonoBehaviour
{
    [SerializeField]private float SpawnInterval;
    [SerializeField]private GameObject[] PatounPrefab;
    [SerializeField]private Transform Target;


    public void OnEnable()
    {
        BeatsSpawner.OnBeats += SpawnPatoun;
    }

    public void OnDisable()
    {
        BeatsSpawner.OnBeats -= SpawnPatoun;
    }


    public void SpawnPatoun()
    {
        if (Target != null)
        {
            Vector3 spawnPosition = Target.position;
            spawnPosition.z += 30f;

            int rnd = UnityEngine.Random.Range(0, PatounPrefab.Length);
            Instantiate(PatounPrefab[rnd], spawnPosition, Quaternion.identity);

        }
    }

}
