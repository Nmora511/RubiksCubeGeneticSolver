using System.Diagnostics;
using RubiksCubeSolver.Cube;
using RubiksCubeSolver.Evolution;

var cube = new RubiksCube(new RubiksCubeColors[54]
{
    RubiksCubeColors.White, RubiksCubeColors.White, RubiksCubeColors.White, RubiksCubeColors.White, RubiksCubeColors.White, RubiksCubeColors.White, RubiksCubeColors.White, RubiksCubeColors.White, RubiksCubeColors.White,
    RubiksCubeColors.Yellow, RubiksCubeColors.Yellow, RubiksCubeColors.Yellow, RubiksCubeColors.Yellow, RubiksCubeColors.Yellow, RubiksCubeColors.Yellow, RubiksCubeColors.Yellow, RubiksCubeColors.Yellow, RubiksCubeColors.Yellow,
    RubiksCubeColors.Green, RubiksCubeColors.Green, RubiksCubeColors.Green, RubiksCubeColors.Green, RubiksCubeColors.Green, RubiksCubeColors.Green, RubiksCubeColors.Green, RubiksCubeColors.Green, RubiksCubeColors.Green,
    RubiksCubeColors.Blue, RubiksCubeColors.Blue, RubiksCubeColors.Blue, RubiksCubeColors.Blue, RubiksCubeColors.Blue, RubiksCubeColors.Blue, RubiksCubeColors.Blue, RubiksCubeColors.Blue, RubiksCubeColors.Blue,
    RubiksCubeColors.Orange, RubiksCubeColors.Orange, RubiksCubeColors.Orange, RubiksCubeColors.Orange, RubiksCubeColors.Orange, RubiksCubeColors.Orange, RubiksCubeColors.Orange, RubiksCubeColors.Orange, RubiksCubeColors.Orange,
    RubiksCubeColors.Red, RubiksCubeColors.Red, RubiksCubeColors.Red, RubiksCubeColors.Red, RubiksCubeColors.Red, RubiksCubeColors.Red, RubiksCubeColors.Red, RubiksCubeColors.Red, RubiksCubeColors.Red,
});

var list = new List<SolutionGenome>();

for (var i = 0; i < 50; i++)
{
    var genome = new SolutionGenome(20);
    genome.SetRandomGenome();
    list.Add(genome);
}

var ga = new GeneticAlgorithm<SolutionGenome>(
    cube,
    GeneticSolverMethods.Fitness,
    GeneticSolverMethods.Crossover,
    GeneticSolverMethods.Mutate,
    SolutionGenome.Clone);
    
var startTime = Stopwatch.GetTimestamp();

var population = ga.Evolve(list);
var solution = population[0].Genome as SolutionGenome;

var elapsed = Stopwatch.GetElapsedTime(startTime);
Console.WriteLine($"Elapsed time: {elapsed}");

Console.WriteLine($"Solution: {solution.ToString(ga.NumberOfMoves)}");
