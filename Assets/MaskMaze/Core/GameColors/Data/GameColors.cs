using System.Collections.Generic;
using UnityEngine;

public enum WallType
{
    None,
    Permanent,
    A,
    B
}

public enum MaskType
{
    A,
    B
}

[CreateAssetMenu(fileName = "GameColors", menuName = "Level/GameColors", order = 1)]
public class GameColors : ScriptableObject
{
    public Color UnlockedColor;
}
