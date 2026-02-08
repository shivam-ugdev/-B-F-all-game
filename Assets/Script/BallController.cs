using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;


public class BallController : MonoBehaviour
{
    [SerializeField] private float speed;
    private Rigidbody2D rb;
    public Text livesText;

    [SerializeField] private int lives;
    public GameObject gameOverPanel;

    void Start()
    {
        rb= GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);
        livesText.text = "Lives: " + lives;

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "spikes")
        {
            lives--;
                Die();
            if (lives <= 0)
            {
                gameOverPanel.SetActive(true);
                Time.timeScale = 0f;
                //Destroy(gameObject);
            }
        }

        if (collision.tag == ("AddLives"))
        {
            lives+=1;
            Destroy(collision.gameObject);
        }
    }

    void Die()
    {
        // Time.timeScale = 0f;
        transform.position = new Vector2(0, 0);
        StartCoroutine(TimeSlowAfterDie());
    }

    IEnumerator TimeSlowAfterDie()
    {
        Time.timeScale = 0.5f;
        yield return new WaitForSecondsRealtime(1f);
        Time.timeScale = 1f;
    }

}
