using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Cannon : MonoBehaviour
{
    Camera cam;
    Rigidbody2D rb;

    [SerializeField] HingeJoint2D[] wheels;
    [SerializeField] public GameObject diePanel;
    JointMotor2D motor;

    [SerializeField] float CannonSpeed;
    bool isMoving = false;



    Vector2 pos;
    float screenBounds;
    float velocityX;
    void Start()
    {
        cam = Camera.main;
        diePanel.SetActive(false);

        rb = GetComponent<Rigidbody2D>();
        pos = rb.position;

        motor = wheels[0].motor;

        screenBounds = Game.Instance.screenWidth - 0.56f;
    }

    // Update is called once per frame
    void Update()
    {
        isMoving = Input.GetMouseButton(0);

        if (isMoving)
        {
            pos.x = cam.ScreenToWorldPoint(Input.mousePosition).x;
        }

    }
    void FixedUpdate()
    {
        //Move the cannon
        if (isMoving)
        {
            rb.MovePosition(Vector2.Lerp(rb.position, pos, CannonSpeed * Time.fixedDeltaTime));
        }
        else
        {
            rb.velocity = Vector2.zero;
        }

        //Rotate wheels
        velocityX = rb.GetPointVelocity(rb.position).x;
        if (Mathf.Abs(velocityX) > 0.0f && Mathf.Abs(rb.position.x) < screenBounds)
        {
            motor.motorSpeed = velocityX * 150f;
            MotorActivate(true);
        }
        else
        {
            motor.motorSpeed = 0f;
            MotorActivate(false);
        }
    }



    void MotorActivate(bool isActive)
    {
        wheels[0].useMotor = isActive;
        wheels[1].useMotor = isActive;

        wheels[0].motor = motor;
        wheels[1].motor = motor;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag.Equals("meteor"))
        {
            diePanel.SetActive(true);
        }
    }

    public void PlayAgain()
    {

        SceneManager.LoadScene("Game");
        Time.timeScale = 1;
    }
    public void GoBack()
    {

        SceneManager.LoadScene("Main Menu");
    }
}
