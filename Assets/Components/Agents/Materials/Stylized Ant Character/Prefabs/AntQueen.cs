using UnityEngine;
using Antymology.Terrain;
using Random = UnityEngine.Random;


public class AntQueen : MonoBehaviour
{
    public float health;
    private const float minHealth = 0;
    public float moveSpeed = 3f;
    private Vector3 Targetposition;
    private float timespent;
    private Vector3 movePerSec;
    public float weightBuild;
    public float weightConsumeMulch;
    public float weightDig;
    public float maxHealth;
    public float weightDistribute;
    public Rigidbody rb;
    private int transitionState;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transitionState = 0;
        rb = GetComponent<Rigidbody>();
        timespent = 100;
        health = 10000.0f;
        maxHealth = 10000.0f;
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

        if (health > maxHealth)
        {
            health = maxHealth;
        }

        timespent -= 1;
        if (timespent <= 0)
        {
            timespent = 100f;

            Targetposition = new Vector3(
                Random.Range(-1.0f, 1.0f),
                0f, // removed Y so queen doesn't try vertical direction
                Random.Range(-1.0f, 1.0f)
            ).normalized;

            movePerSec = moveSpeed * Targetposition;
            transform.forward = Targetposition;
        }

        // -----------------------
        // TRANSITION STATE (DANGER SIGNAL)
        // -----------------------

        if (health < 0.5f * maxHealth)
        {
            if (transitionState == 0)
            {
                Ants[] allAnts = Object.FindObjectsOfType<Ants>();
                foreach (Ants ant in allAnts)
                    ant.queenDanger = true;

                transitionState = 1;
            }
        }

        if (health > maxHealth * 0.5f)
        {
            if (transitionState == 1)
            {
                Ants[] allAnts = Object.FindObjectsOfType<Ants>();
                foreach (Ants ant in allAnts)
                    ant.queenDanger = false;

                transitionState = 0;
            }
        }

        if (Physics.Raycast(transform.position, down, out hit, 1))
        {
            Vector3 hitPoint = hit.point;

            int x = Mathf.FloorToInt(hitPoint.x);
            int y = Mathf.FloorToInt(hitPoint.y);
            int z = Mathf.FloorToInt(hitPoint.z);

            AbstractBlock block = WorldManager.Instance.GetBlock(x, y, z);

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

            if (block is not ContainerBlock && block is not AirBlock && block is not NestBlock)
            {
                if (Random.Range(1, 100) < weightDig)
                {
                    WorldManager.Instance.SetBlock(x, y, z, new AirBlock());
                }
            }
        }

        ///tests if blocked
        bool blocked = Physics.CapsuleCast(  
            rb.position + Vector3.up * 0.5f,
            rb.position + Vector3.up * 1.5f,
            0.3f,
            forward,
            0.6f
        );

        if (blocked)
        {
            ///only looks for ants
            if (Physics.Raycast(transform.position, forward, out hit, 1))
            {
                Ants antother = hit.collider.GetComponent<Ants>();

                if (antother != null)
                {
                    float otherhealth = antother.getHealth();
                    float newhealth = (otherhealth + health) / 2;

                    if (Random.Range(0, 100) > weightDistribute)
                    {
                        if (otherhealth < health)
                        {
                            if (health > maxHealth * 0.3333333333)
                            {
                                antother.setHealth(newhealth);

                                if (antother.health > antother.maxHealth)
                                {
                                    antother.health = antother.maxHealth;
                                }

                                health = newhealth;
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

        // -----------------------
        // BUILD NEST LOGIC (NO TELEPORTING)
        // -----------------------

        if (health > maxHealth * 0.5f)
        {
            int x = Mathf.FloorToInt(transform.position.x);
            int y = Mathf.FloorToInt(transform.position.y);
            int z = Mathf.FloorToInt(transform.position.z);

            if (weightBuild > Random.Range(0f, 100f))
            {
                WorldManager.Instance.SetBlock(x, y, z, new NestBlock());

                // REMOVED transform.position teleport (causes clipping)
                // transform.position = new Vector3(transform.position.x, Targetposition.y + 1, transform.position.z);

                // *** REPLACED WITH SAFE UPWARD MOVE ***
                rb.MovePosition(rb.position + Vector3.up);  // small step up instead of teleport

                health -= (maxHealth * 0.33333333f);
            }
        }

        // -----------------------
        // FINAL MOVEMENT (ONLY ONCE)
        // -----------------------

        Vector3 flatMove = new Vector3(movePerSec.x, 0f, movePerSec.z);

        rb.MovePosition(
            rb.position + flatMove * Time.deltaTime
        );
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
                rb.MovePosition(climbTarget);
            }

        }

        void Dig(RaycastHit hit)
        {
            GameObject temp = hit.collider.gameObject;

            if (!temp.CompareTag("ContainerBlock"))
            {
                Destroy(temp);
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


