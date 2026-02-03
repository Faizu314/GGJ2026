using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Level/LevelData", order = 1)]
public class LevelData : ScriptableObject
{
    [System.Serializable]
    public struct SList
    {
        public List<WallType> List;
    }
    
    [System.Serializable]
    public struct SpriteData
    {
        public WallType wallType;
        public Sprite Sprite;
    }

    public int Width;
    public int Height;
    public int ShiftCount;
    public MaskType StartingMask;
    public Vector2Int StartPos;
    public Vector2Int TargetPos;
    public Sprite Background;
    public Sprite MaskA;
    public Sprite MaskB;
    public Sprite MaskButtonASprite;
    public Sprite MaskButtonASpriteGreyed;
    public Sprite MaskButtonBSprite;
    public Sprite MaskButtonBSpriteGreyed;
    public List<SList> HorizontalWalls;
    public List<SList> VerticalWalls;
    public List<SpriteData> Sprites;

    public Sprite GetSprite(WallType color)
    {
        foreach (var spriteData in Sprites)
        {
            if (spriteData.wallType == color)
                return spriteData.Sprite;
        }
        
        return null;
    }

    public WallType GetHorizontalWall(int x, int y)
    {
        return HorizontalWalls[x].List[y];
    }

    public WallType GetVerticalWall(int x, int y)
    {
        return VerticalWalls[x].List[y];
    }
}
