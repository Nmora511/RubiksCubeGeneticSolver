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
var movements = new CubeMovement[]
{
    new CubeMovement(FaceEnum.Right, TurnDirectionEnum.Counterclockwise), // R'
    new CubeMovement(FaceEnum.Up,    TurnDirectionEnum.Double),           // U2
    new CubeMovement(FaceEnum.Back,  TurnDirectionEnum.Double),           // B2
    new CubeMovement(FaceEnum.Left,  TurnDirectionEnum.Clockwise),        // L
    new CubeMovement(FaceEnum.Down,  TurnDirectionEnum.Double),           // D2
    new CubeMovement(FaceEnum.Up,    TurnDirectionEnum.Double),           // U2
    new CubeMovement(FaceEnum.Back,  TurnDirectionEnum.Double),           // B2
    new CubeMovement(FaceEnum.Right, TurnDirectionEnum.Counterclockwise), // R'
    new CubeMovement(FaceEnum.Front, TurnDirectionEnum.Double),           // F2
    new CubeMovement(FaceEnum.Right, TurnDirectionEnum.Counterclockwise), // R'
    new CubeMovement(FaceEnum.Back,  TurnDirectionEnum.Double),           // B2
    new CubeMovement(FaceEnum.Down,  TurnDirectionEnum.Clockwise),        // D
    new CubeMovement(FaceEnum.Back,  TurnDirectionEnum.Clockwise),        // B
    new CubeMovement(FaceEnum.Right, TurnDirectionEnum.Double),           // R2
    new CubeMovement(FaceEnum.Front, TurnDirectionEnum.Counterclockwise), // F'
    new CubeMovement(FaceEnum.Left,  TurnDirectionEnum.Clockwise),        // L
    new CubeMovement(FaceEnum.Back,  TurnDirectionEnum.Clockwise),        // B
    new CubeMovement(FaceEnum.Down,  TurnDirectionEnum.Clockwise),        // D
    new CubeMovement(FaceEnum.Back,  TurnDirectionEnum.Counterclockwise), // B'
    new CubeMovement(FaceEnum.Front, TurnDirectionEnum.Clockwise),        // F
};

foreach (var movement in movements)
{
    cube.MakeMovement(movement);
}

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
