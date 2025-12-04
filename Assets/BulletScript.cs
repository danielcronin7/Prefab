using UnityEngine;

public class BulletScript : MonoBehaviour
{
    float bulletspeed = 20f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += bulletspeed * transform.forward * Time.deltaTime;
    }
    private void OnCollisionEnter(Collision collision)
    {
        print("ouch");
        Health possibleVIctim = collision.transform.GetComponent<Health>();
        if (possibleVIctim)
            possibleVIctim.takeDamage(25);
    }

}
