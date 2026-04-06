using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;

    float forwardInput;
    public float forwardSpeed;

    float turnInput;
    public float turnSpeed;

    public GameObject bulletPrefab;

    public int lives = 5;
    public GameObject playerExplosion;
    private bool isRespawning = false;

    public GameObject gameOver;
    public GameObject panelStart;
    public GameObject panelGame;
    public GameObject ufo;

    public TMP_InputField nameInputField;

    public Image vita1;
    public Image vita2;
    public Image vita3;
    public Image vita4;
    public Image vita5;

    private AudioSource shootAudio;
    public AudioClip shootSound;
    private AudioSource boostAudio;
    public AudioClip boostSound;
    private AudioSource explosionAudio;
    public AudioClip largeExpSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();


        Time.timeScale = 0f;

        vita1.gameObject.SetActive(true);
        vita2.gameObject.SetActive(true);
        vita3.gameObject.SetActive(true);
        vita4.gameObject.SetActive(true);
        vita5.gameObject.SetActive(true);

        shootAudio = GetComponent<AudioSource>();
        boostAudio = GetComponent<AudioSource>();
        explosionAudio = GetComponent<AudioSource>();

    }

    public void StartGame()
    {
        ResetGame();

        panelStart.SetActive(false);
        gameOver.SetActive(false);
        panelGame.SetActive(true);

        Time.timeScale = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        forwardInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            TeleportRandomly();
        }
        if (Input.GetKeyDown(KeyCode.Space) && !isRespawning)
        {
            Instantiate(bulletPrefab, transform.position, transform.rotation);
            shootAudio.PlayOneShot(shootSound);

        }
     
    }

    private void FixedUpdate()
    {
        if(forwardInput > 0)
        {
            rb.AddForce(transform.up * forwardSpeed * forwardInput); // transform.up è il vettore y locale della mia navicella

            if (!boostAudio.isPlaying) 
            { 
                boostAudio.clip = boostSound;
                boostAudio.loop = true;
                boostAudio.Play();
            }

            else
            {
                if (boostAudio.isPlaying)
                {
                    boostAudio.Stop();
                }
            }
        }

       


        if (turnInput != 0) 
        {
           float rotationAmount = -turnInput * turnSpeed * Time.fixedDeltaTime;
           rb.MoveRotation(rb.rotation + rotationAmount);
        }
        GameOver();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid") && !isRespawning)
        {
            Debug.Log("vita - 1");
            lives--;
            explosionAudio.PlayOneShot(largeExpSound);
            UpdateLivesUI();
            

            if (lives > 0)
            {
                Instantiate(playerExplosion, transform.position, Quaternion.identity);
                StartCoroutine(Respawn());
            }
            else
            {
                GameOver();
            }

        }
        if(collision.gameObject.CompareTag("UfoBullet") && !isRespawning)
        {
            Destroy(collision.gameObject);
            Debug.Log("vita - 1");
            lives--;
            explosionAudio.PlayOneShot(largeExpSound);
            UpdateLivesUI();
            

            if (lives > 0)
            {
                Instantiate(playerExplosion, transform.position, Quaternion.identity);
                StartCoroutine(Respawn());

            }
            else
            {
                GameOver();
            }

        }
    }

    IEnumerator Respawn()
    {
        isRespawning = true;

        // Disattiva player
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;
        GetComponent<Collider2D>().enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;

        yield return new WaitForSeconds(1.5f);

        // Riposiziona al centro
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;

        // Riattiva player
        GetComponent<SpriteRenderer>().enabled = true;
        GetComponent<Collider2D>().enabled = true;

        yield return new WaitForSeconds(1f);

        isRespawning = false;
    }

    void TeleportRandomly()
    {
        float distanceZ = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);

        Vector2 screenBottomLeft = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, distanceZ));
        Vector2 screenTopRight = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, distanceZ));

        float randomX = Random.Range(screenBottomLeft.x, screenTopRight.x);
        float randomY = Random.Range(screenBottomLeft.y, screenTopRight.y);

        transform.position = new Vector3(randomX, randomY, transform.position.z);
    }

  
    public void GameOver()
    {
        if (lives == 0)
        {
            Time.timeScale = 0;
            gameOver.SetActive(true);
            GameManager.Instance.PlayerDeath();

            shootAudio.Stop();
            explosionAudio.Stop();
            boostAudio.Stop();
            ufo.GetComponent<Ufo>().StopAudio();

        }
    }

    public void UpdateLivesUI()
    {
        if(lives == 4)
        {
            vita1.gameObject.SetActive(false);
        }
        else if(lives == 3)
        {
            vita2.gameObject.SetActive(false);
        }
        else if(lives == 2)
        {
            vita3.gameObject.SetActive(false);
        }
        else if (lives == 1)
        {
            vita4.gameObject.SetActive(false);
        }
        else if( lives == 0)
        {
            vita5.gameObject.SetActive(false);
        }
    }

    private void DestoryAllBullets()
    {
        GameObject[] bullets = GameObject.FindGameObjectsWithTag("Bullet");
        foreach (GameObject bullet in bullets)
        {
            Destroy(bullet);
        }
        GameObject[] ufoBullets = GameObject.FindGameObjectsWithTag("UfoBullet");
        foreach (GameObject ufoBullet in ufoBullets)
        {
            Destroy(ufoBullet);
        }
        GameObject[] explosions = GameObject.FindGameObjectsWithTag("Explosion"); 
        foreach (GameObject explosion in explosions) 
        { 
            Destroy(explosion);
        }
    }

    public void ResetGame()
    {
        Time.timeScale = 1f;

        lives = 5;

        vita1.gameObject.SetActive(true);
        vita2.gameObject.SetActive(true);
        vita3.gameObject.SetActive(true);
        vita4.gameObject.SetActive(true);
        vita5.gameObject.SetActive(true);

        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;

        GetComponent<SpriteRenderer>().enabled = true;
        GetComponent<Collider2D>().enabled = true;

        isRespawning = false;

        gameOver.SetActive(false);
        panelStart.SetActive(false);
        panelGame.SetActive(true);

        nameInputField.gameObject.SetActive(true);

        GameManager.Instance.ResetScore();
        GameManager.Instance.ResetAsteroids();
        DestoryAllBullets();
        GameManager.Instance.ResetUI();
        nameInputField.gameObject.SetActive(true);
    }

   
}
