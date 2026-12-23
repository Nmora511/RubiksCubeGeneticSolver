using System.Diagnostics;

namespace RubiksCubeSolver.Evolution;

public enum FaceEnum
{
    Up,
    Down,
    Left,
    Right,
    Front,
    Back,
}

public enum TurnDirectionEnum
{
    Clockwise,
    Counterclockwise,
    Double,
}

public struct CubeMovement(FaceEnum face, TurnDirectionEnum turnDirection)
{
    public FaceEnum Face = face;
    public TurnDirectionEnum TurnDirection = turnDirection;

    public static CubeMovement RandomCubeMovement()
    {
        return new CubeMovement
        {
            Face = (FaceEnum)Random.Shared.Next(6),
            TurnDirection = (TurnDirectionEnum)Random.Shared.Next(3)
        };
    }

    public override string ToString()
    {
        var face = Face switch
        {
            FaceEnum.Up => "U",
            FaceEnum.Down => "D",
            FaceEnum.Front => "F",
            FaceEnum.Back => "B",
            FaceEnum.Left => "L",
            FaceEnum.Right => "R",
            _ => ""
        };

        var suffix = TurnDirection switch
        {
            TurnDirectionEnum.Counterclockwise => "'",
            TurnDirectionEnum.Double => "2",
            _ => ""
        };

        return face +  suffix;
    }
}

public class SolutionGenome(int length)
{
    public CubeMovement[] Movements = new CubeMovement[length];

    public static SolutionGenome Clone(SolutionGenome genome)
    {
        var clone = new SolutionGenome(genome.Movements.Length);
        Array.Copy(genome.Movements, clone.Movements, genome.Movements.Length);
        return clone;
    }
    
    public void SetRandomGenome()
    {
        for (var i = 0; i < Movements.Length; i++)
        {
            Movements[i] = CubeMovement.RandomCubeMovement();
        }
    }

    public string ToString(int numberOfMovements = 20)
    {
        var text = "";

        for(var i = 0; i < numberOfMovements; i++)
        {
            text += Movements[i].ToString();
            text += " ";
        }
        
        return text;
    }
}