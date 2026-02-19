using UnityEngine;

[System.Serializable]
public class AntGenome
{
    public float weightConsumeMulch;
    public float weightDig;
    public float weightHealthforQueen;
    public float weightDistribute;
    public float weightHealthforOther;
    public float weightForQueen;
    public float weightToQueen;

    public void Randomize()
    {
        weightDig = Random.Range(0f, 100f);
        weightDistribute = Random.Range(0f, 100f);
        weightHealthforQueen = Random.Range(0f, 1f);
        weightHealthforOther = Random.Range(0f, 1f);
        weightForQueen = Random.Range(0f, 100f);
        weightConsumeMulch = Random.Range(0f, 2f);
        weightToQueen = Random.Range(0f, 100f);
    }

    public void Mutate(float intensity)
    {
        weightDig += Random.Range(-intensity, intensity);
        weightDistribute += Random.Range(-intensity, intensity);
        weightHealthforQueen += Random.Range(-intensity * 0.1f, intensity * 0.1f);
        weightHealthforOther += Random.Range(-intensity * 0.1f, intensity * 0.1f);
        weightConsumeMulch += Random.Range(-intensity * 0.1f, intensity * 0.1f);
        weightForQueen += Random.Range(-intensity, intensity);
        weightToQueen += Random.Range(-intensity, intensity);
    }
    public AntGenome Clone()
    {
        return new AntGenome
        {
            weightDig = this.weightDig,
            weightDistribute = this.weightDistribute,
            weightForQueen = this.weightForQueen,
            weightConsumeMulch = this.weightConsumeMulch,
            weightHealthforQueen = this.weightHealthforQueen,
            weightHealthforOther = this.weightHealthforOther,
            weightToQueen = this.weightToQueen
        };
    }

}

