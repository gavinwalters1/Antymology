using UnityEngine;
using Antymology.Terrain;
using Random = UnityEngine.Random;


public class AntQueen : MonoBehaviour
{
    public float health = 1000.0f;
    private const float minHealth = 0;
    public float moveSpeed = 3f;
    private Vector3 Targetposition;
    private float timespent;
    private Vector3 movePerSec;
    public float weightBuild;
    public float weightConsumeMulch;
    public float weightDig;
    public float maxHealth = 1000.0f;
    public float weightDistribute;
    public Rigidbody rb;
    private int transitionState;
    public bool IsAlive = true;




    void Start()
    {

    transitionState = 0;
        rb = GetComponent<Rigidbody>();
        timespent = 100;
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
        // Do nothing
    }








    void TryClimb(RaycastHit hit)
        {
            Vector3 basePoint = hit.point;

            int heightCount = 0;
            float blockHeight = 1f;

            for (int i = 0; i < 3; i++)
            {
            ///checks height of the blocks for >3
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
            ///climb if it can
            if (heightCount <= 2)
            {
                Climb(heightCount);
            }
            else
            {

            ///chooses new direction and faces that way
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


