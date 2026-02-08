using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    private Rigidbody2D rb;

    Score Cscore;
    bool spawned = false;

    void Start()
    {
        Cscore = FindAnyObjectByType<Score>();
        rb= GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        rb.linearVelocity = Vector2.up * GameSpeed.platformSpeed;


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("SpawnTrigger") && !spawned)
        {
            spawned = true;
            PlatformSpanner.Instance.SpawnPlatform();
        }

        if (collision.gameObject.tag == "platformEnd")
        {
            Destroy(gameObject);
        }
    }
}
