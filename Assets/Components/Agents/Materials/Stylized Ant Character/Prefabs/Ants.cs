using UnityEngine;

public class Ants : MonoBehaviour
{
    public float health;
    private const float minHealth = 0;
    public float moveSpeed = 3f;
    private Vector2 Targetposition;
    private float timespent;
    private Vector2 movePerSec;
    public float weightForQueen;
    public float weightForPheromones;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timespent = 100;
        health = Random.Range(100.0f, 10000.0f);
        Targetposition = new Vector2(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f)).normalized;
        movePerSec = moveSpeed * Targetposition;
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        health = health - 0.1;
        if (health <= minHealth) {
            Destroy(gameObject);
        }
        timespent = timespent - 1;
        if (timespent == 0)
            {
            timespent = 100;
            Targetposition = new Vector2(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f)).normalized;
            movePerSec = moveSpeed * Targetposition;
        }
        transform.position = new Vector2(transform.position.x + (movePerSec.x * Time.deltaTime), transform.position.y + (movePerSec.y * Time.deltaTime));
        RaycastHit hit;
        Vector3 down = transform.TransformDirection(Vector3.down);
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        if (Physics.Raycast(transform.position, down, 1))
        {

          if (hit.collider.gameObject.CompareTag("Mulch"))
             {
                health = health + 100;
                Destroy(hit.collider.gameObject)

                }
          else if (hit.collider.gameObject.CompareTag("Acid"))
            {
                health = health - 0.1;
            }

            }
        else if (Physics.Raycast(transform.position, forward, 1))
        {

        }
        }

        if (Physics.Raycast(transform.position, forward, 1))
        {

            if (hit.collider.gameObject.TryGetComponent<Abstractblock>)
            {
                Abstractblock currentblock = collision.gameObject.TryGetComponent<Abstractblock>;
                if (currentblock.CompareTag("Mulch")){

                }
            }
        }
    }

void TryClimb(RaycastHit hit)
{
    Vector3 basePoint = hit.point;

    int heightCount = 0;
    float blockHeight = 1f;

    for (int i = 0; i < 3; i++) 
    {
        Vector3 checkPos = basePoint + Vector3.up * (i * blockHeight);

        if (Physics.CheckBox(checkPos, Vector3.one * 0.4f))
        {
            heightCount++;
        }
        else
        {
            break;
        }
    }

    if (heightCount <= 2)
    {
        Climb(heightCount);
    }
    else
    {
        transform.Rotate(0, 180, 0);

    }
}

void Climb(int height)
{
    Vector3 climbTarget =
        transform.position +
        transform.forward * 1f +
        Vector3.up * height;

    transform.position = climbTarget;
}

void Dig(RaycastHit hit)
{
    if (!hit.collider.gameObject.CompareTag("ContainerBlock"))
    {
        Destroy(hit.collider.gameObject())
    }
}


void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Pheromone>)
        {
            MulchBlock currentblock = collision.gameObject.TryGetComponent<MulchBlock>;
            

        }
    }
    void OnParticleCollision(GameObject pheromone)
    {
        if (other.CompareTag("Phermone"))
        {
            float ranVar = Random.Range(1, 100);

        }
    }
}
