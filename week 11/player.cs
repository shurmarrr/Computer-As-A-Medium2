using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip coinSound;

    public AudioClip powerUp;
    public AudioClip powerDown;

    public AudioClip bulletSound;
    public AudioClip gainLife;

    private float playerSpeed;
    private float horizontalInput;
    private float verticalInput;

    private float horizontalScreenLimit = 9.5f;
    private float verticalScreenLimit = 6.5f;

    //Setting the variable of the lower screen border at -3.1 on the y axis
    private float lowerPlayerLimit = -3.1f;

    //Setting the variable of the mid screen border at 1.25 on the y axis
    private float midPlayerLimit = 1.25f;

    public GameObject bulletPrefab;

    public GameObject shieldVisual;
    public bool hasShield = false;

    public float shieldTimer = 0f;

    public int lives = 3;
    public TextMeshProUGUI healthText;

    public void ActivateShield()

    {

        shieldTimer = 0f;

        shieldVisual.SetActive(true);
        hasShield = true;
        audioSource.PlayOneShot(powerUp);
    }



  
    
    //Updates Score in UI when player collides with coin
    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Coin"))
        {
            ScoreManager.Instance.AddScore(1);
            audioSource.PlayOneShot(coinSound);
            Destroy(other.gameObject);

        }

        if (other.CompareTag("EnemyOne"))
        {
            if (hasShield)
            {
                Destroy(other.gameObject);
                ScoreManager.Instance.AddScore(1);
                return;
            }
            else
            {
                LoseLife();
            }
            
        }
        if (other.CompareTag("EnemyTwo"))
        {
            if (hasShield)
            {
                Destroy(other.gameObject);
                ScoreManager.Instance.AddScore(1);
                return;
            }
            else
            {
                LoseLife();
            }
            
        }

        if (other.CompareTag("Health"))
        {
            if (lives < 3)
            {
                lives++;
                UpdateHealthText();
                Destroy(other.gameObject);
                audioSource.PlayOneShot(gainLife);
            }
            else
            {
                Destroy(other.gameObject);
                Debug.Log("Health is Full");
            }
            
        }
    }

    void LoseLife()
    {
        lives--;

        UpdateHealthText();

        if (lives <= 0)
        {
          lives = 0;
          SceneManager.LoadScene("failScene");
        }
    }

    void UpdateHealthText()
    {
        healthText.text = "Health: " + lives;
    }




    void Start()
    {
        playerSpeed = 9f;
        lives = 3;
        UpdateHealthText();
        //This function is called at the start of the game

    }

    void Update()
    {
        Movement();
        Shooting();
        // calls function 60 times per second 
        if (hasShield)
        {
            shieldTimer += Time.deltaTime;

            if (shieldTimer >= 8f)
            {
                hasShield = false;
                shieldVisual.SetActive(false);
                audioSource.PlayOneShot(powerDown);
            }
        }
    }

    void Shooting()
    {
        //if the player presses the SPACE key, create a projectile
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (hasShield)
            {
                Instantiate(bulletPrefab, transform.position + new Vector3(1, 1, 0), Quaternion.identity);
                Instantiate(bulletPrefab, transform.position + new Vector3(-1, 1, 0), Quaternion.identity);
                audioSource.PlayOneShot(bulletSound);
                audioSource.PlayOneShot(bulletSound);
            }
            else
            {
                Instantiate(bulletPrefab, transform.position + new Vector3(0, 1, 0), Quaternion.identity);
                audioSource.PlayOneShot(bulletSound);
            }

        }
    }

    void Movement()
    {
        //Read the input from the player
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        //Move the player
        transform.Translate(new Vector3(horizontalInput, verticalInput, 0) * Time.deltaTime * playerSpeed);
        //Player leaves the screen horizontally
        if (transform.position.x > horizontalScreenLimit || transform.position.x <= -horizontalScreenLimit)
        {
            transform.position = new Vector3(transform.position.x * -1, transform.position.y, 0);
        }
        //Player is stopped at the bottom of the screen
        if (transform.position.y < lowerPlayerLimit)
        {
            transform.position = new Vector3(transform.position.x, -3, 0);
        }
        //If the player passes 1.25 on the y axis, there are set back to 1. Preventing them from moving higher than halfwya on the screen
        if (transform.position.y > midPlayerLimit)
        {
            transform.position = new Vector3(transform.position.x, 1, 0);
        }
    }

}
