using TechJuego.InputControl;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class GameManager : MonoBehaviour
{
    [SerializeField] private AudioManager m_Audio;
    [SerializeField] private GridManager m_GridManager;
    [SerializeField] private TutorialController m_Tutorial;

    [SerializeField] private Image m_BackgroundImage;
    [SerializeField] private Camera m_MainCamera;
    [SerializeField] private float m_CameraSizePaddingInWorldUnits = 0.5f;
    
    [SerializeField] private LevelData[] m_Levels;
    
    [SerializeField] private Player m_Player;
    [SerializeField] private float m_PlayerMoveDuration;

    [SerializeField] private Transform m_FinishPole;

    [SerializeField] private TextMeshProUGUI m_LevelCounter;
    [SerializeField] private Button m_MaskButtonA;
    [SerializeField] private Button m_MaskButtonB;
    [SerializeField] private TextMeshProUGUI m_ShiftCounter;
    [SerializeField] private float m_ShiftCounterPunch;
    [SerializeField] private float m_ShiftCounterPunchDuration;
    [SerializeField] private TextMeshProUGUI m_TotalShiftCounter;
    [SerializeField] private Button m_RetryButton;
    
    private LevelData m_CurrentLevel;
    private int m_CurrentLevelIndex = 0;
    
    private Vector2Int m_PlayerPosition;
    private MaskType m_CurrentMask = MaskType.A;
    private float m_MoveTimestamp;
    private int m_ShiftCount;
    
    private enum SwipeType
    {
        Left,
        Right,
        Up,
        Down
    }

    private void Awake()
    {
        Application.targetFrameRate = 60;
    }
    
    private void OnEnable()
    {
        SwipeController.OnSwipeUp += () => OnSwipe(SwipeType.Up);
        SwipeController.OnSwipeDown += () => OnSwipe(SwipeType.Down);
        SwipeController.OnSwipeLeft += () => OnSwipe(SwipeType.Left);
        SwipeController.OnSwipeRight += () => OnSwipe(SwipeType.Right);

        m_MaskButtonA.onClick.AddListener(OnMaskButtonRedClick);
        m_MaskButtonB.onClick.AddListener(OnMaskButtonBlueClick);
        m_RetryButton.onClick.AddListener(Retry);
    }
    
    private void Start()
    {
        LoadLevel(m_Levels[m_CurrentLevelIndex]);
        m_Tutorial.Init();
    }

    private void LoadLevel(LevelData levelData)
    {
        m_CurrentLevel = levelData;
        
        m_FinishPole.position = new (levelData.TargetPos.x, levelData.TargetPos.y);
        m_PlayerPosition = levelData.StartPos;
        m_CurrentMask = levelData.StartingMask;
        
        m_GridManager.LoadLevel(levelData);

        int width = levelData.Width;
        int height = levelData.Height;
        
        m_MainCamera.transform.position = new((width - 1) / 2f, (height - 1) / 2f, -15f);
        m_MainCamera.orthographicSize = (m_CameraSizePaddingInWorldUnits + width) / (m_MainCamera.aspect * 2f);
        
        m_BackgroundImage.sprite = levelData.Background;

        m_Player.Init(levelData.MaskA, levelData.MaskB);
        m_Player.Move(m_PlayerPosition, 0f);
        m_Player.OnMaskChanged(m_CurrentMask);

        m_LevelCounter.text = "Level " + (m_CurrentLevelIndex + 1);
        m_ShiftCount = levelData.ShiftCount;
        m_ShiftCounter.text = m_ShiftCount.ToString();
        m_TotalShiftCounter.text = "/" + m_ShiftCount;

        m_MaskButtonA.image.sprite = levelData.MaskButtonASprite;
        m_MaskButtonB.image.sprite = levelData.MaskButtonBSprite;
        SetMaskButtonsState(m_CurrentMask == MaskType.A ? MaskButtonState.A : MaskButtonState.B, true);
    }

    private void LoadNextLevel()
    {
        m_GridManager.UnloadLevel();
        
        m_CurrentLevelIndex++;

        if (m_CurrentLevelIndex >= m_Levels.Length)
        {
            Debug.Log("No more levels");
            m_CurrentLevelIndex = 0;
        }
        
        LoadLevel(m_Levels[m_CurrentLevelIndex]);
    }

    private void Retry()
    {
        m_Tutorial.Shutdown();
        if (m_CurrentLevelIndex == 0)
            m_Tutorial.Init();
        m_Audio.PlaySound(SoundType.Click);
        m_GridManager.UnloadLevel();
        LoadLevel(m_Levels[m_CurrentLevelIndex]);
    }

    private void OnSwipe(SwipeType type)
    {
        if (Time.time - m_MoveTimestamp < m_PlayerMoveDuration + 0.1f)
            return;
        
        var dir = SwipeToDirection(type);
        if (m_GridManager.CanMove(dir, m_PlayerPosition + dir, m_CurrentMask))
        {
            m_Tutorial.TryHideSwipeHint();
            
            m_Audio.PlaySound(SoundType.Swipe);
            
            m_PlayerPosition += dir;

            if (m_PlayerPosition == new Vector2Int(2, 0))
                m_Tutorial.TryShowShiftHint();
            
            m_MoveTimestamp = Time.time;
            m_Player.Move(m_PlayerPosition, m_PlayerMoveDuration);

            if (m_PlayerPosition == m_CurrentLevel.TargetPos)
            {
                m_MoveTimestamp = Time.time + 0.5f;
                DOVirtual.DelayedCall(0.1f, () => m_Audio.PlaySound(SoundType.Win));
                DOVirtual.DelayedCall(m_PlayerMoveDuration + 0.1f, LoadNextLevel);
            }
        }
    }

    private void OnMaskButtonRedClick()
    {
        if (m_ShiftCount <= 0)
            return;
        
        m_Tutorial.Shutdown();
        
        SetMaskButtonsState(MaskButtonState.A);
        
        OnMaskButtonClick();
    }

    private void OnMaskButtonBlueClick()
    {
        if (m_ShiftCount <= 0)
            return;

        SetMaskButtonsState(MaskButtonState.B);
        
        OnMaskButtonClick();
    }

    private void OnMaskButtonClick()
    {
        m_ShiftCount--;
        m_ShiftCounter.text = m_ShiftCount.ToString();
        m_ShiftCounter.transform.parent.DOPunchScale(Vector3.one * m_ShiftCounterPunch, m_ShiftCounterPunchDuration);
        
        if (m_ShiftCount == 0)
        {
            SetMaskButtonsState(MaskButtonState.None);
        }
        
        m_CurrentMask = m_CurrentMask == MaskType.A ? MaskType.B : MaskType.A;

        m_Player.OnMaskChanged(m_CurrentMask);
        m_GridManager.OnMaskChanged(m_CurrentMask);
    }

    private enum MaskButtonState
    {
        None,
        A,
        B,
    }
    
    private void SetMaskButtonsState(MaskButtonState state, bool isInit = false)
    {
        if (state == MaskButtonState.None)
        {
            m_MaskButtonA.interactable = false;
            m_MaskButtonB.interactable = false;
            m_MaskButtonA.image.sprite = m_CurrentLevel.MaskButtonASpriteGreyed;
            m_MaskButtonB.image.sprite = m_CurrentLevel.MaskButtonBSpriteGreyed;
            return;
        }
        
        if (!isInit)
            m_Audio.PlaySound(SoundType.Shift);
        
        if (state == MaskButtonState.A)
        {
            m_MaskButtonA.interactable = false;
            m_MaskButtonB.interactable = true;
            m_MaskButtonA.image.sprite = m_CurrentLevel.MaskButtonASprite;
            m_MaskButtonB.image.sprite = m_CurrentLevel.MaskButtonBSpriteGreyed;
        }
        else if (state == MaskButtonState.B)
        {
            m_MaskButtonA.interactable = true;
            m_MaskButtonB.interactable = false;
            m_MaskButtonA.image.sprite = m_CurrentLevel.MaskButtonASpriteGreyed;
            m_MaskButtonB.image.sprite = m_CurrentLevel.MaskButtonBSprite;
        }
    }
    
    private Vector2Int SwipeToDirection(SwipeType swipeType)
    {
        switch (swipeType)
        {
            case SwipeType.Left:
                return Vector2Int.left;
            case SwipeType.Right:
                return Vector2Int.right;
            case SwipeType.Up:
                return Vector2Int.up;
            case SwipeType.Down:
                return Vector2Int.down;
        }

        return Vector2Int.zero;
    }

}


#if UNITY_EDITOR

[CustomEditor(typeof(GameManager))]
public class GameManagerEditor : Editor
{
    private GameManager m_Target;
    private GameManager Target
    {
        get
        {
            if (m_Target == null)
                m_Target = (GameManager)target;

            return m_Target;
        }
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        // if (GUILayout.Button("Test"))
        //     Target.Test_Editor();
    }
}

#endif
