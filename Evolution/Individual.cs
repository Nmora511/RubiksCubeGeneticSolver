namespace RubiksCubeSolver.Evolution;

public class Individual<T>(T genome, double fitness)
{
    public T Genome = genome;
    public double Fitness = fitness;
}