using TMPro;
using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float speed;
    public float maxAngularVelocity;
    public enum Type { Big, Medium, Small };

    public Type type;

    public GameObject explosion;

   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       Rigidbody2D rb = GetComponent<Rigidbody2D>();
       rb.AddForce(Random.insideUnitCircle.normalized * speed);
       rb.angularVelocity = Random.Range(-maxAngularVelocity, maxAngularVelocity);
      
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("tag dell'oggetto:" + collision.tag);
        if (collision.CompareTag("Bullet"))
        {
            Debug.Log("Asteroide colpito");

            if (type == Type.Big)
            {
                GameManager.Instance.SpawnAsteroid(transform.position, Type.Medium);
                GameManager.Instance.SpawnAsteroid(transform.position, Type.Medium);
                

            }
            else if (type == Type.Medium)
            {
                GameManager.Instance.SpawnAsteroid(transform.position, Type.Small);
                GameManager.Instance.SpawnAsteroid(transform.position, Type.Small);
                GameManager.Instance.SpawnAsteroid(transform.position, Type.Small);
               

            }
            
            Destroy(collision.gameObject); // distrugge il proiettile
            Destroy(gameObject); // distrugge l'asteroide
            Instantiate(explosion, transform.position, Quaternion.identity);
           
            GameManager.Instance.AsteroidDestroyed();
            GameManager.Instance.AddScore(type);
        }
    }

   

}
