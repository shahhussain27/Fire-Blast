using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class Meteor : MonoBehaviour
{
    [SerializeField] protected Rigidbody2D rb;


    [SerializeField] public GameObject coinPrefab;
    public float coinDropForce = 2f;
    public int coinCount = 1;
    public int score = 0;

    [SerializeField] protected int health;

    [SerializeField] protected TMP_Text textHealth;
    [SerializeField] protected float jumpForce;



    protected float[] leftAndRight = new float[2] { -1f, 1f };

    [HideInInspector] public bool isResultOfFission = true;

    protected bool isShowing;

    void Start()
    {
        UpdateHealthUI();



        isShowing = true;
        rb.gravityScale = 0f;

        if (isResultOfFission)
        {
            FallDown();
        }
        else
        {
            float direction = leftAndRight[Random.Range(0, 2)];
            float screenOffset = Game.Instance.screenWidth * 1.3f;
            transform.position = new Vector2(screenOffset * direction, transform.position.y);

            rb.velocity = new Vector2(-direction, 0f);
            //push meteor down after few seconds
            Invoke("FallDown", Random.Range(screenOffset - 2.5f, screenOffset - 1f));
        }
    }

    void FallDown()
    {
        isShowing = false;
        rb.gravityScale = 1f;
        rb.AddTorque(Random.Range(-20f, 20f));
    }

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag.Equals("cannon"))
        {
            //gameover
            // Debug.Log("The Game is over" + " " + "Your Score: " + score);

            ScoreManager.instance.UpdateScoreDB(score);
            Time.timeScale = 0;


        }

        if (other.tag.Equals("missile"))
        {
            //takedamage
            TakeDamage(1);
            //destroy missile
            Missiles.Instance.DestroyMissile(other.gameObject);
            Handheld.Vibrate();

        }

        if (!isShowing && other.tag.Equals("wall"))
        {
            //hit wall
            float posX = transform.position.x;
            if (posX > 0)
            {
                //hit right wall
                rb.AddForce(Vector2.left * 150f);
            }
            else
            {
                //hit left wall
                rb.AddForce(Vector2.right * 150f);
            }

            rb.AddTorque(posX * 4f);
        }

        if (other.tag.Equals("ground"))
        {

            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            rb.AddTorque(-rb.angularVelocity * 4f);
        }
    }

    public void TakeDamage(int damage)
    {
        if (health > 1)
        {
            health -= damage;
            score++;


        }
        else
        {
            Die();
            score += 50;


        }
        // Debug.Log("Live Score: " + score);
        ScoreManager.instance.UpdateScore(score);
        UpdateHealthUI();
    }

    virtual protected void Die()
    {
        for (int i = 0; i < coinCount; i++)
        {
            Vector2 dropPosition = new Vector2(transform.position.x, -2.88f);
            GameObject coin = Instantiate(coinPrefab, dropPosition, Quaternion.identity);
            Rigidbody2D rb = coin.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 randomDirection = Random.insideUnitSphere;
                rb.AddForce(randomDirection * coinDropForce, ForceMode2D.Impulse);
            }
            Destroy(gameObject);

        }

    }

    protected void UpdateHealthUI()
    {
        textHealth.text = health.ToString();
    }


}
