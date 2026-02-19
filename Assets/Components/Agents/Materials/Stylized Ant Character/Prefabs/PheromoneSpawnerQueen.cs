using UnityEngine;

public class PheromoneSpawnerQueen : MonoBehaviour
{
    public float spawnrate;
    public bool isSpawning;
    public ParticleSystem pheromoneRelease;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isSpawning = false;
        spawnrate = 0.5f;
    }

    // Update is called once per frame
    
}
