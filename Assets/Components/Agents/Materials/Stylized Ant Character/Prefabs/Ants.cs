using UnityEngine;
using Antymology.Terrain;
using Random = UnityEngine.Random;


public class Ants : MonoBehaviour
{
    public float health;
    private const float minHealth = 0;
    public float moveSpeed = 3f;
    private Vector3 Targetposition;
    private float timespent;
    private Vector3 movePerSec;
    public float weightForQueen;
    public float weightConsumeMulch;
    public float weightDig;
    public float maxHealth;
    public float weightHealthforQueen;
    public float weightDistribute;
    public float weightHealthforOther;
    public float weightToQueen;
    public Rigidbody rb;
    public bool queenDanger;
    public int queentimer;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        queentimer = 0;
        queenDanger = false;

        rb = GetComponent<Rigidbody>();
        timespent = 500;
        health = Random.Range(100.0f, 10000.0f);
        maxHealth = health;
        Targetposition = new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f)).normalized;
        movePerSec = moveSpeed * Targetposition;
        
    }
    public float getHealth()
    {
        return health;
    }

    public void setHealth(float hpnew)
    {
        health = hpnew;
    }

    void FixedUpdate()
    {
        RaycastHit hit;

        Vector3 down = transform.TransformDirection(Vector3.down);
        Vector3 forward = transform.TransformDirection(Vector3.forward);

        health -= 0.1f;
        if (health <= minHealth)
        {
            Destroy(gameObject);
            return;
        }

        ///sets random direction for movement every 500 frames
        timespent -= 1;
        if (timespent <= 0)
        {
            timespent = 500f;
            Targetposition = new Vector3(
                Random.Range(-1.0f, 1.0f),
                0f, 
                Random.Range(-1.0f, 1.0f)
            ).normalized;

            movePerSec = moveSpeed * Targetposition;
            transform.forward = Targetposition; 
        }


        //looks at blocks beneath it
        if (Physics.Raycast(transform.position, down, out hit, 1))
        {
            Vector3 hitPoint = hit.point;

            int x = Mathf.FloorToInt(hitPoint.x);
            int y = Mathf.FloorToInt(hitPoint.y);
            int z = Mathf.FloorToInt(hitPoint.z);

            AbstractBlock block = WorldManager.Instance.GetBlock(x, y, z);
            //if mulch decides if it wants to eat it
            if (block is MulchBlock)
            {
                if (health > weightConsumeMulch * maxHealth)
                {
                    health += 100.0f;
                    if (health > maxHealth)
                    {
                        health = maxHealth;
                    }

                    WorldManager.Instance.SetBlock(x, y, z, new AirBlock());
                }
            }
            else if (block is AcidicBlock)
            {
                health -= 0.1f;
            }
            //digs block if not specific types (air, nest, container)

            if (block is not ContainerBlock && block is not AirBlock && block is not NestBlock)
            {
                if (Random.Range(1, 100) <= weightDig)
                {
                    WorldManager.Instance.SetBlock(x, y, z, new AirBlock());
                }
            }
        }

        //checks if you are blocked forward
        bool blocked = Physics.CapsuleCast(  
            rb.position + Vector3.up * 0.5f,
            rb.position + Vector3.up * 1.5f,
            0.3f,
            forward,
            0.6f
        );

        if (blocked)
        {
            if (Physics.Raycast(transform.position, forward, out hit, 1))
            {
                //tried to get both an ant and an antqueen
                Ants antother = hit.collider.GetComponent<Ants>();
                AntQueen antqueen = hit.collider.GetComponent<AntQueen>();

                if (antother != null)
                {
                    float otherhealth = antother.getHealth();
                    float newhealth = otherhealth + (weightHealthforOther * health) / 2;

                    if (Random.Range(0, 100) > weightDistribute)
                    {
                        if (health > maxHealth * 0.3333333333)
                        {
                            antother.setHealth(newhealth);
                            if (antother.health > antother.maxHealth) {
                                antother.setHealth(maxHealth);
                            }
                            health = newhealth;
                        }
                    }
                }
                else if (antqueen != null)
                {
                    ///Looks to exchange queen health if it collides with queen
                    float willinghealth = weightHealthforQueen * health;
                    health -= willinghealth;

                    if (Random.Range(0, 100) > weightForQueen)
                    {
                        if (health > maxHealth * 0.3333333333)
                        {
                            float current = antqueen.getHealth();
                            antqueen.setHealth(current + willinghealth);
                            if (antqueen.health > antqueen.maxHealth)
                            {
                                antqueen.setHealth(maxHealth);
                            }
                        }
                    }
                }
                else
                {
                    TryClimb(hit);
                }
            }
        }


        //if queen less then certain health, may change direction to queen
        if (queenDanger)
        {
            queentimer -= 1;
            if (queentimer == 0)
                //only does this every 100 steps so to promote exploration
            {
                queentimer = 100;
                                if (Random.Range(0, 100) < weightToQueen)
                {
                    AntQueen queen = Object.FindFirstObjectByType<AntQueen>();
                    if (queen != null)
                    {
                        Vector3 dir = (queen.transform.position - transform.position);
                        dir.y = 0;
                        Targetposition = dir.normalized;
                        movePerSec = moveSpeed * Targetposition;
                        transform.forward = Targetposition;
                    }
                }
            }

        }

        
        //move the ant
        Vector3 flatMove = new Vector3(movePerSec.x, 0f, movePerSec.z);

        rb.MovePosition(  
            rb.position + flatMove * Time.deltaTime
        );
    }




    ///if (Physics.Raycast(transform.position, forward, 1))
    ///{

    ///if (hit.collider.gameObject.TryGetComponent<Abstractblock>)
    /// {
    ///   Abstractblock currentblock = collision.gameObject.TryGetComponent<Abstractblock>;
    ///   if (currentblock.CompareTag("Mulch")){

    ///      }
    ///  }
    ///}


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
            

            Vector3 newDir = new Vector3(
                Random.Range(-1f, 1f),
                0f,
                Random.Range(-1f, 1f)
            ).normalized;

            Targetposition = newDir;               
            movePerSec = moveSpeed * Targetposition;

            transform.forward = Targetposition;   
        }

}

void Climb(int height)
{
    Vector3 climbTarget =
        rb.position +
        transform.forward * 1f +
        Vector3.up * height;
        if (!Physics.CheckCapsule(
        rb.position + Vector3.up * 0.5f,
        rb.position + Vector3.up * 1.5f,
        0.3f))
        {
            rb.linearVelocity = new Vector3(
            transform.forward.x * moveSpeed,
            height * moveSpeed,
            transform.forward.z * moveSpeed
);

        }

    }
    void Update()
    {
        Debug.Log(transform.position);
    }



    ///void OnCollisionEnter(Collision collision)
    ///{
    ///if (collision.gameObject.TryGetComponent<Pheromone>)
    ///{
    /// MulchBlock currentblock = collision.gameObject.TryGetComponent<MulchBlock>;


    ///}
    ///}
    ///void OnParticleCollision(GameObject pheromone)
    ///{
    /// if (other.CompareTag("Phermone"))
    ///{
    /// float ranVar = Random.Range(1, 100);

    ///}
    ///}
}
