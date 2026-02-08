using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformSpanner : MonoBehaviour
{
    public static PlatformSpanner Instance;
    public GameObject[] platforms;

    void Awake()
    {
        Instance = this;
    }

    public void SpawnPlatform()
    {
        float posX = Random.Range(-3f, 3f);
        Vector3 spawnPos = new Vector3(posX, transform.position.y, 0f);

        int index = Random.Range(0, platforms.Length);
        Instantiate(platforms[index], spawnPos, Quaternion.identity);
    }
}
