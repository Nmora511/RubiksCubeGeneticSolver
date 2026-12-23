using System.Diagnostics;
using RubiksCubeSolver.Cube;

namespace RubiksCubeSolver.Evolution
{
    public sealed class GeneticAlgorithm<T>
    {
        public RubiksCube UnsolvedCube;
        public int NumberOfMoves;
        
        public Func<T, RubiksCube, (double, int)> Fitness;                 
        public Func<T, T, T> Crossover;         
        public Action<T> Mutate;               
        public Func<T, T> Clone;

        public int Elitism = 2;
        public int TournamentSize = 3;
        public double CrossoverRate = 0.8;
        
        public GeneticAlgorithm(RubiksCube cube, Func<T, RubiksCube, (double, int)> fitness, Func<T, T, T> crossover, Action<T> mutate, Func<T, T> clone)
        {
            UnsolvedCube = cube;
            Fitness = fitness;
            Crossover = crossover;
            Mutate = mutate;
            Clone = clone;
        }

        public List<Individual<T>> Evolve(IList<T> initial)
        {
            if (Fitness == null || Crossover == null || Mutate == null || Clone == null)
                throw new InvalidOperationException("Fitness, Crossover, Mutate and Clone must be set.");
            if (initial == null || initial.Count == 0)
                throw new ArgumentException("The initial population is empty.", nameof(initial));

            var watch = Stopwatch.StartNew();
            var population = new List<Individual<T>>(initial.Count);
            foreach (var genome in initial) population.Add(new Individual<T>(genome, Fitness(genome, UnsolvedCube.Clone()).Item1));
            Sort(population);

            var generation = 1;
            Console.WriteLine($"Generation: {generation} - Best Fitness: {population[0].Fitness}");
            
            while (population[0].Fitness < 1)
            {
                generation++;
                watch.Restart();
                var next = new List<Individual<T>>(population.Count);

                // Elitism: the best ones go to the next generation unchanged (fitness already known).
                var eliteSize = Math.Min(Elitism, population.Count);
                for (var i = 0; i < eliteSize; i++)
                {
                    next.Add(new Individual<T>(Clone(population[i].Genome), population[i].Fitness));
                }

                // Tournament
                while (next.Count < population.Count)
                {
                    var mother = Tournament(population);
                    var father = Tournament(population);

                    var child = Random.Shared.NextDouble() < CrossoverRate
                        ? Crossover(mother.Genome, father.Genome)
                        : Clone(mother.Genome);

                    Mutate(child);
                    next.Add(new Individual<T>(child, Fitness(child, UnsolvedCube.Clone()).Item1));
                }

                population = next;
                Sort(population);
                Console.WriteLine($"Generation: {generation} - Best Fitness: {population[0].Fitness}");
            }

            NumberOfMoves = Fitness(population[0].Genome, UnsolvedCube.Clone()).Item2;

            return population;
        }

        private Individual<T> Tournament(List<Individual<T>> population)
        {
            var best = population[Random.Shared.Next(population.Count)];
            for (var i = 1; i < TournamentSize; i++)
            {
                var other = population[Random.Shared.Next(population.Count)];
                if (other.Fitness > best.Fitness) best = other;
            }
            return best;
        }

        // Best first.
        private static void Sort(List<Individual<T>> population)
        {
            population.Sort((a, b) => b.Fitness.CompareTo(a.Fitness));
        }
    }
}