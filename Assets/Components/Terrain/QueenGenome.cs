using UnityEngine;

public class QueenGenome
{
    public float weightConsumeMulch;
    public float weightDig;
    public float weightDistribute;
    public float weightBuild;

    public void Randomize()
    {
        weightDig = Random.Range(0f, 100f);
        weightDistribute = Random.Range(0f, 100f);
        weightBuild = Random.Range(0f, 100f);
        weightConsumeMulch = Random.Range(0f, 100f);
    }

    public void Mutate(float intensity)
    {
        weightDig += Random.Range(-intensity, intensity);
        weightDistribute += Random.Range(-intensity, intensity);
        weightConsumeMulch += Random.Range(-intensity, intensity);
        weightBuild = Random.Range(-intensity, intensity);
    }
    public QueenGenome Clone()
    {
        return new QueenGenome
        {
            weightDig = this.weightDig,
            weightDistribute = this.weightDistribute,
            weightConsumeMulch = this.weightConsumeMulch,
            weightBuild = this.weightBuild
        };
    }

}


