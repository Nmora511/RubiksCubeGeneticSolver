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

public struct CubeMovement
{
    public FaceEnum Face;
    public TurnDirectionEnum TurnDirection;

    public static CubeMovement RandomCubeMovement()
    {
        return new CubeMovement
        {
            Face = (FaceEnum)Random.Shared.Next(6),
            TurnDirection = (TurnDirectionEnum)Random.Shared.Next(3)
        };
    }
}

public class SolutionGenome(int length)
{
    public CubeMovement[] Movements = new CubeMovement[length];

    public void SetRandomGenome()
    {
        for (var i = 0; i < Movements.Length; i++)
        {
            Movements[i] = CubeMovement.RandomCubeMovement();
        }
    }
}