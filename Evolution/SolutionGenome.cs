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
}

public class SolutionGenome(int length)
{
    public CubeMovement[] Movements = new CubeMovement[length];
}