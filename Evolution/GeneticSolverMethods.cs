using RubiksCubeSolver.Cube;

namespace RubiksCubeSolver.Evolution;

public static class GeneticSolverMethods
{
    public static (double Fitness, int MovesUsed) Fitness(SolutionGenome genome, RubiksCube cube)
    {
        var bestCompletionRate = 0f;
        var numberOfMoves = 0;
        
        foreach (var movement in genome.Movements)
        {
            numberOfMoves++;
            cube.MakeMovement(movement);
            var currentCompletionRate = cube.CheckCubeCompletion();
            
            if (currentCompletionRate > bestCompletionRate)
            {
                bestCompletionRate = currentCompletionRate;
            }

            if (bestCompletionRate >= 1)
            {
                return (bestCompletionRate, numberOfMoves);
            }
        }
        return (bestCompletionRate,numberOfMoves);
    }

    public static SolutionGenome Crossover(SolutionGenome parent1,  SolutionGenome parent2)
    {
        const int numberOfMovements = 20;
        var child = new SolutionGenome(numberOfMovements);

        for (var i = 0; i < numberOfMovements / 2; i++)
        {
            child.Movements[i] =  parent1.Movements[i];
        }

        for (var i = numberOfMovements / 2; i < numberOfMovements; i++)
        {
            child.Movements[i] = parent2.Movements[i];
        }
        
        return child;
    }

    public static Action<SolutionGenome> Mutate = (genome) => 
    {
      const float mutationRate = 0.1f;

      for(var i=0; i < genome.Movements.Length; i++)
      {
          if (Random.Shared.NextDouble() < mutationRate)
          {
              genome.Movements[i] = CubeMovement.RandomCubeMovement();
          }
      }
    };
}