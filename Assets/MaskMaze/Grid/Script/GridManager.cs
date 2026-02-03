using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private Transform m_GridBackground;
    [SerializeField] private float m_GridBackgroundSizePadding;
    [SerializeField] private GameObject m_TilePrefab;
    [SerializeField] private Wall m_HorizontalWallPrefab;
    [SerializeField] private Wall m_VerticalWallPrefab;
    [SerializeField] private Transform m_TilesParent;
    [SerializeField] private Transform m_HorizontalWallsParent;
    [SerializeField] private Transform m_VerticalWallsParent;

    private GameObject[,] m_Grid;
    private Wall[,] m_HorizontalWalls;
    private Wall[,] m_VerticalWalls;
    
    public void LoadLevel(LevelData levelData)
    {
        int width = levelData.Width;
        int height = levelData.Height;
        
        m_GridBackground.position = new Vector3((width - 1) / 2f, (height - 1) / 2f);
        m_GridBackground.localScale = new Vector3(width + m_GridBackgroundSizePadding, height + m_GridBackgroundSizePadding, 1f);
        
        m_Grid = new GameObject[width, height];
        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                m_Grid[x, y] = Instantiate(m_TilePrefab, new Vector3(x, y, 0), Quaternion.identity);
                m_Grid[x, y].transform.SetParent(m_TilesParent);
            }
        }

        m_HorizontalWalls = new Wall[width, height + 1];
        
        for (int x = 0; x < width; x++)
        {
            for (int i = 0; i < height + 1; i++)
            {
                m_HorizontalWalls[x, i] = Instantiate(m_HorizontalWallPrefab, new Vector3(x, i, 0), Quaternion.identity);
                m_HorizontalWalls[x, i].transform.SetParent(m_HorizontalWallsParent);
                var color = levelData.GetHorizontalWall(x, i);
                m_HorizontalWalls[x, i].Init(color, levelData.GetSprite(color));

                if (i == 0 || i == height)
                    m_HorizontalWalls[x, i].HideVisuals();
            }
        }

        m_VerticalWalls = new Wall[width + 1, height];
        
        for (int y = 0; y < height; y++)
        {
            for (int i = 0; i < width + 1; i++)
            {
                m_VerticalWalls[i, y] = Instantiate(m_VerticalWallPrefab, new Vector3(i, y, 0), Quaternion.identity);
                m_VerticalWalls[i, y].transform.SetParent(m_VerticalWallsParent);
                var color = levelData.GetVerticalWall(i, y);
                m_VerticalWalls[i, y].Init(color, levelData.GetSprite(color));
                
                if (i == 0 || i == width)
                    m_VerticalWalls[i, y].HideVisuals();
            }
        }
        
        OnMaskChanged(levelData.StartingMask, true);
    }

    public void UnloadLevel()
    {
        foreach (var obj in m_Grid)
            Destroy(obj);
        foreach (var wall in m_HorizontalWalls)
            Destroy(wall.gameObject);
        foreach (var wall in m_VerticalWalls)
            Destroy(wall.gameObject);

        m_Grid = null;
        m_HorizontalWalls = null;
        m_VerticalWalls = null;
    }

    public void OnMaskChanged(MaskType currentMask, bool isInit = false)
    {
        foreach (var wall in m_HorizontalWalls)
            wall.OnMaskChanged(currentMask, isInit);
        foreach (var wall in m_VerticalWalls)
            wall.OnMaskChanged(currentMask, isInit);
    }

    public bool CanMove(Vector2Int dir, Vector2Int pos, MaskType playerMask)
    {
        if (pos.x < 0 || pos.y < 0 || pos.x >= m_Grid.GetLength(0) || pos.y >= m_Grid.GetLength(1))
            return false;

        WallType playerColor = playerMask == MaskType.A ? WallType.A : WallType.B;
        WallType color;
        
        if (dir.x != 0)
        {
            if (dir.x > 0)
            {
                color = m_VerticalWalls[pos.x, pos.y].Color;
            }
            else
            {
                color = m_VerticalWalls[pos.x + 1, pos.y].Color;
            }
        }
        else
        {
            if (dir.y > 0)
            {
                color = m_HorizontalWalls[pos.x, pos.y].Color;
            }
            else
            {
                color = m_HorizontalWalls[pos.x, pos.y + 1].Color;
            }
        }

        if (color == WallType.None)
            return true;
        if (color == WallType.Permanent)
            return false;
        return color == playerColor;
    }
}
