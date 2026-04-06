using UnityEngine;

public class ScreenWrapper : MonoBehaviour
{
    float leftConstrain;
    float rightConstrain;
    float bottomConstrain;
    float topConstrain;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float distanceZ = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
        leftConstrain = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, distanceZ)).x; //del vector3 ci interessa solo la x, perchè ci stiamo muovendo verso dx o sx
        rightConstrain = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width -1, 0, distanceZ)).x;//il massimo a destra è l'ampiezza dello schermo
        topConstrain = Camera.main.ScreenToWorldPoint(new Vector3(0, Screen.height -1, distanceZ)).y;
        bottomConstrain = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, distanceZ)).y;
    }

    // Update is called once per frame
    void Update()
    {
        if( transform.position.x < leftConstrain)
        {
            transform.position = new Vector3(rightConstrain, transform.position.y, transform.position.z);
        }
        if ( transform.position.x > rightConstrain)
        {
            transform.position = new Vector3(leftConstrain, transform.position.y, transform.position.z);
        }
        if (transform.position.y < bottomConstrain)
        {
            transform.position = new Vector3(transform.position.x, topConstrain, transform.position.z);
        }
        if (transform.position.y > topConstrain)
        {
            transform.position = new Vector3(transform.position.x, bottomConstrain, transform.position.z);
        }
    }
}
