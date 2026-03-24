using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    public GameObject[] objectPrefabs;
    private float spawnDelay = 2;
    private float spawnInterval = 1.5f;

    private PlayerControllerX playerControllerScript;

    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("PrawnsObject", spawnDelay, spawnInterval);
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerControllerX>();
    }

    // Spawn obstacles
    void PrawnsObject ()
    {
        // Set random spawn location and random object index
        Vector3 spawnMoney = new Vector3(30, Random.Range(5, 15), 0);
        Vector3 spawnBomb = new Vector3(30, Random.Range(5, 15), 0);

        // If game is still active, spawn new object
        if (!playerControllerScript.gameOver)
        {
            Instantiate(objectPrefabs[0], spawnMoney, objectPrefabs[0].transform.rotation);
            Instantiate(objectPrefabs[1], spawnBomb, objectPrefabs[1].transform.rotation);
        }

    }
}
