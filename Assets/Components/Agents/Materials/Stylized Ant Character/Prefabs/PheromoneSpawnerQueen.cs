using UnityEngine;

public class PheromoneSpawnerQueen : MonoBehaviour
{
    public QueenAnt ant;
    public float spawnrate;
    public bool isSpawning;
    public ParticleSystem pheromoneRelease;
    public ParticleSystem.Particles[] pheromones;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isSpawning = false;
        spawnrate = 0.5;
    }

    // Update is called once per frame
    void Update()
    {
        if (isSpawning)
        {
            pheromones.Emit(spawnrate)
        }
    }
}
