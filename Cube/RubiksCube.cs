using RubiksCubeSolver.Evolution;

namespace RubiksCubeSolver.Cube;

public enum RubiksCubeColors: byte
{
    White,
    Yellow,
    Green,
    Blue,
    Orange,
    Red,
}

public class RubiksCube
{
    public RubiksCube(RubiksCubeColors[] faces)
    {
        ArgumentNullException.ThrowIfNull(faces);

        if (faces.Length != 54)
        {
            throw new ArgumentException("A Rubik's Cube must have exactly 54 stickers.", nameof(faces));
        }

        _faces = faces;
    }
    
    private RubiksCubeColors[] _faces = new RubiksCubeColors[54];
    
    public void MakeMovement(CubeMovement cubeMovement)
    {
        Action move = cubeMovement.Face switch
        {
            FaceEnum.Up    => MoveUpFace,
            FaceEnum.Down  => MoveDownFace,
            FaceEnum.Left  => MoveLeftFace,
            FaceEnum.Right => MoveRightFace,
            FaceEnum.Front => MoveFrontFace,
            FaceEnum.Back  => MoveBackFace,
            _ => throw new ArgumentOutOfRangeException(nameof(cubeMovement.Face))
        };

        var turns = cubeMovement.TurnDirection switch
        {
            TurnDirectionEnum.Clockwise        => 1,
            TurnDirectionEnum.Double           => 2,
            TurnDirectionEnum.Counterclockwise => 3,
            _ => throw new ArgumentOutOfRangeException(nameof(cubeMovement.TurnDirection))
        };

        for (var i = 0; i < turns; i++)
        {
            move();
        }
    }
    
    public float CheckCubeCompletion()
    {
        var numberOfCorrectPieces = 0f;

        for(var i=0; i<_faces.Length; i++)
        {
            if (_faces[i] == (RubiksCubeColors)(i / 9))
            {
                numberOfCorrectPieces++;
            }
        }

        return numberOfCorrectPieces / 54;
    }

    public RubiksCube Clone()
    {
        var cloneFaces = new RubiksCubeColors[54];
        Array.Copy(_faces, cloneFaces, _faces.Length);
        return new RubiksCube(cloneFaces);
    }

    private void MoveUpFace()
    {
        RotateFaceClockwise(RubiksCubeColors.White);

        // Front(18,19,20) -> Left(36,37,38) -> Back(27,28,29) -> Right(45,46,47)
        CycleFourPieces(18, 36, 27, 45);
        CycleFourPieces(19, 37, 28, 46);
        CycleFourPieces(20, 38, 29, 47);
    }

    private void MoveDownFace()
    {
        RotateFaceClockwise(RubiksCubeColors.Yellow);

        // Front(24,25,26) -> Right(51,52,53) -> Back(33,34,35) -> Left(42,43,44)
        CycleFourPieces(24, 51, 33, 42);
        CycleFourPieces(25, 52, 34, 43);
        CycleFourPieces(26, 53, 35, 44);
    }

    private void MoveFrontFace()
    {
        RotateFaceClockwise(RubiksCubeColors.Green);

        // Up(6,7,8) -> Right(45,48,51) -> Down(11,10,9) -> Left(44,41,38)
        CycleFourPieces(6, 45, 11, 44);
        CycleFourPieces(7, 48, 10, 41);
        CycleFourPieces(8, 51, 9, 38);
    }

    private void MoveBackFace()
    {
        RotateFaceClockwise(RubiksCubeColors.Blue);

        // Up(2,1,0) -> Left(36,39,42) -> Down(15,16,17) -> Right(53,50,47)
        CycleFourPieces(2, 36, 15, 53);
        CycleFourPieces(1, 39, 16, 50);
        CycleFourPieces(0, 42, 17, 47);
    }

    private void MoveLeftFace()
    {
        RotateFaceClockwise(RubiksCubeColors.Orange);

        // Up(0,3,6) -> Front(18,21,24) -> Down(9,12,15) -> Back(35,32,29)
        CycleFourPieces(0, 18, 9, 35);
        CycleFourPieces(3, 21, 12, 32);
        CycleFourPieces(6, 24, 15, 29);
    }

    private void MoveRightFace()
    {
        RotateFaceClockwise(RubiksCubeColors.Red);

        // Up(8,5,2) -> Back(27,30,33) -> Down(17,14,11) -> Front(26,23,20)
        CycleFourPieces(8, 27, 17, 26);
        CycleFourPieces(5, 30, 14, 23);
        CycleFourPieces(2, 33, 11, 20);
    }

    private void RotateFaceClockwise(RubiksCubeColors faceColor)
    {
        var offset = (int)faceColor * 9;
        
        CycleFourPieces(offset + 0, offset + 2, offset + 8, offset + 6); // corners
        CycleFourPieces(offset + 1, offset + 5, offset + 7, offset + 3); // edges
    }
    
    private void CycleFourPieces(int a, int b, int c, int d)
    {
        var temp = _faces[d];
        _faces[d] = _faces[c];
        _faces[c] = _faces[b];
        _faces[b] = _faces[a];
        _faces[a] = temp;
    }
}