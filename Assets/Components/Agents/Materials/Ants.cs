using UnityEngine;

public class Ants : MonoBehaviour
{
    public float health;
    private const float minHealth = 0;
    public float moveSpeed = 3f;
    private Vector2 Targetposition;
    private float timespent;
    private vector2 movePerSec;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timespent = 100;
        health Anthealth = Random.Range(100.0, 10000.0);
        Targetposition = new Vector2(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f)).normalized;
        movePerSec = moveSpeed * Targetposition;
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        health = health - 0.1
        if (health <= minHealth) {
            Destroy(gameObject);
        }
        timespent = timespent - 1;
        if timespent = 0{
            timespent = 100;
            Targetposition = new Vector2(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f)).normalized;
            movePerSec = moveSpeed * Targetposition;
        }
        transform.position = new Vector(transform.position + (movePerSec.x * Time.deltaTime), transform.position.y + movePerSec * timespent.deltatime));
        

    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mulch"))
        {
            MulchBlock currentblock = collision.gameObject.TryGetComponent<MulchBlock>;
            

        }
    }
}
