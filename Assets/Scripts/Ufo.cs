using UnityEngine;
using System.Collections;

public class Ufo : MonoBehaviour
{
    Rigidbody2D rb;
    public float speed = 3f;
    public float timeBeforeSpawn = 20f;
    public float timeOnScreen = 15f;

    private bool isActive = false;

    public GameObject navicella;
    public GameObject ufoBullet;
    public float ufoBulletSpeed = 3f;
    public float fireRate = 1.5f;

    public float distanzaAllontanamento = 3f;
    public float forzaAllontanamento = 1.5f;

    private AudioSource ufoAudio;
    public AudioClip ufoSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        ufoAudio = GetComponent<AudioSource>();

        navicella = GameObject.FindGameObjectWithTag("Player");

        StartCoroutine(VitaUfo());

    }

    // Update is called once per frame
    void Update()
    {
        AvoidPlayer();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet") && isActive == true)
        {
            GameManager.Instance.AddUfoScore();
            DespawnUfo();
        }
        /*if (collision.CompareTag("Asteroid") && isActive == true)
        {
            DespawnUfo();
        }*/
    }

    IEnumerator VitaUfo()
    {
        //aspetta 3 secondi prima di apparire
        yield return new WaitForSeconds(timeBeforeSpawn);

        SpawnUfo();

        // Rimane 15 secondi
        yield return new WaitForSeconds(timeOnScreen);

        DespawnUfo();

        StartCoroutine(VitaUfo());
    }

    IEnumerator ShootRoutine()
    {
       yield return new WaitForSeconds(1f); // delay iniziale

        while (isActive)
        {
            Shoot();
            yield return new WaitForSeconds(fireRate);
        }

    }

    private void SpawnUfo()
    {
        isActive = true;
        GetComponent<SpriteRenderer>().enabled = true;
        GetComponent<Collider2D>().enabled = true;

        ufoBullet.GetComponent<SpriteRenderer>().enabled = true;
        ufoBullet.GetComponent<Collider2D>().enabled = true;

        float randomAngle = Random.Range(0f, 360f);
        float spawnUfoRadius = Camera.main.orthographicSize + 2f;

        Vector3 spawnPos = new Vector3(Mathf.Cos(randomAngle) * spawnUfoRadius, Mathf.Sin(randomAngle) * spawnUfoRadius, 0);
        transform.position = spawnPos;

        Vector2 direction = Random.insideUnitCircle.normalized;
        rb.linearVelocity = direction * speed;

        ufoAudio.clip = ufoSound;
        ufoAudio.loop = true;
        ufoAudio.Play();

        StartCoroutine(ShootRoutine());
    }

    private void DespawnUfo()
    {
        isActive = false;
        rb.linearVelocity = Vector2.zero;
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        ufoBullet.GetComponent<SpriteRenderer>().enabled = false;
        ufoBullet.GetComponent<Collider2D>().enabled = false;
        ufoAudio.Stop();

    }

    void Shoot()
    {
        Vector2 direction = (navicella.transform.position - transform.position).normalized;

        GameObject bullet = Instantiate(ufoBullet, transform.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * ufoBulletSpeed;
    }

    void AvoidPlayer()
    {

        float distance = Vector2.Distance(transform.position, navicella.transform.position);

        if (distance < distanzaAllontanamento)
        {
            Vector2 nuovaDirezione = (transform.position - navicella.transform.position).normalized;
            rb.linearVelocity = nuovaDirezione * (speed + forzaAllontanamento);
        }
    }
    public void StopAudio()
    {
        if(ufoAudio != null)
        {
            ufoAudio.Stop();
        }
    }
}
