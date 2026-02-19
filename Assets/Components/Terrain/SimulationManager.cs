using UnityEngine;
using System.Collections;
using Antymology.Terrain;
using System.Collections.Generic;
using System.Linq;



public class SimulationManager : MonoBehaviour
{
    public int populationSize = 20;


    private List<AntGenome> population;
    private List<QueenGenome> queenPopulation;
    private List<float> fitnessScores;

    private int currentIndividual = 0;


    public int generation = 0;
    private AntQueen queen;
    private float intensity = 0.2f;

    void Start()
    {
        InitializePopulation();
        StartCoroutine(RunSimulation());

    }



    /// runs simulator
    private IEnumerator RunSimulation()
    {
        while (true)
        {
            fitnessScores.Clear();

            for (currentIndividual = 0; currentIndividual < populationSize; currentIndividual++)
            {
                yield return StartCoroutine(EvaluateIndividual(currentIndividual));
            }

            EvolvePopulation();

            generation++;
            Debug.Log("Generation: " + generation);
        }
    }

    //evals a run based on the nestblocks and time aluive of the queen
    float EvalRun(float survivalTime)
    {
        int count = 0;
        for (int x = 0; x < WorldManager.Instance.Blocks.GetLength(0); x++)
            for (int y = 0; y < WorldManager.Instance.Blocks.GetLength(1); y++)
                for (int z = 0; z < WorldManager.Instance.Blocks.GetLength(2); z++)
                {
                    if (WorldManager.Instance.GetBlock(x, y, z) is NestBlock)
                        count++;
                }
        return count + survivalTime * 0.5f;



    }


    // sets a population of genomes

    void InitializePopulation()
    {
        population = new List<AntGenome>();
        queenPopulation = new List<QueenGenome>();
        fitnessScores = new List<float>();

        for (int i = 0; i < populationSize; i++)
        {
            AntGenome g = new AntGenome();
            g.Randomize();

            QueenGenome q = new QueenGenome();
            q.Randomize();

            population.Add(g);
            queenPopulation.Add(q);
        }
    }
    //sets one evaluation point
    private IEnumerator EvaluateIndividual(int index)
    {
        WorldManager.Instance.RegenerateWorld();

        queen = WorldManager.Instance.GenerateAnts(
            //gets genome, assigns to ants and queen
            population[index],
            queenPopulation[index]
        );

        Debug.Log("Queen is null? " + (queen == null));

        float survivalTime = 0f;


        while (queen != null)

        {
        Debug.Log("Queen is null? " + (queen == null));
            survivalTime += Time.deltaTime;
            yield return null;
        }


        //evals the run and then adds it to fitness, cleans up the ants
        float fitness = EvalRun(survivalTime);
        fitnessScores.Add(fitness);

        CleanupAnts();
    }
        void CleanupAnts()
        {
            //destroys all ants in the world. 
            Transform container = WorldManager.Instance.runtimeContainer;

            if (container != null)
            {
                for (int i = container.childCount - 1; i >= 0; i--)
                {
                    Destroy(container.GetChild(i).gameObject);
                }
            }

            queen = null;

        }

        void EvolvePopulation()
        {
            // Pair genomes with fitness
            var combined = population
                .Select((g, i) => new { Genome = g, Queen = queenPopulation[i], Fitness = fitnessScores[i] })
                .OrderByDescending(x => x.Fitness)
                .ToList();

            int survivors = Mathf.CeilToInt(populationSize * 0.2f);

            List<AntGenome> newPopulation = new List<AntGenome>();
            List<QueenGenome> newQueenPop = new List<QueenGenome>();

            // Keep top 20%
            for (int i = 0; i < survivors; i++)
            {
                newPopulation.Add(combined[i].Genome.Clone());
                newQueenPop.Add(combined[i].Queen.Clone());
            }

            // Fill rest with mutated copies
            while (newPopulation.Count < populationSize)
            {
                int parentIndex = Random.Range(0, survivors);

                AntGenome child = combined[parentIndex].Genome.Clone();
                QueenGenome childQ = combined[parentIndex].Queen.Clone();

                child.Mutate(intensity);
                childQ.Mutate(intensity);

                newPopulation.Add(child);
                newQueenPop.Add(childQ);
            }

            population = newPopulation;
            queenPopulation = newQueenPop;
        }


    }

