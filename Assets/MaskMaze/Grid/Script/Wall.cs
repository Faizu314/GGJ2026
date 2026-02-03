using DG.Tweening;
using UnityEngine;

public class Wall : MonoBehaviour
{
    [SerializeField] private SpriteRenderer m_Renderer;
    [SerializeField] private GameColors m_Colors;
    [SerializeField] [Range(0f, 1f)] private float m_ScaleMultiplier;
    [SerializeField] private float m_ScaleDownDuration;
    [SerializeField] private Ease m_ScaleDownEase;
    [SerializeField] private float m_ScaleUpDuration;
    [SerializeField] private Ease m_ScaleUpEase;

    private WallType m_Color;
    public WallType Color => m_Color;

    private Vector3 m_OriginalScale;
    
    public void Init(WallType color, Sprite sprite)
    {
        m_Renderer.sprite = sprite;
        m_Color = color;
        m_OriginalScale = m_Renderer.transform.localScale;
    }

    private void OnDestroy()
    {
        m_Renderer.transform.DOKill();
    }
    
    public void HideVisuals()
    {
        m_Renderer.enabled = false;
    }

    public void OnMaskChanged(MaskType currentMask, bool isInit)
    {
        if (m_Color == WallType.None || m_Color == WallType.Permanent)
            return;
        
        WallType maskColor = currentMask == MaskType.A ? WallType.A : WallType.B;
        
        if (maskColor == m_Color)
        {
            m_Renderer.color = m_Colors.UnlockedColor;
            if (!isInit)
                m_Renderer.transform.DOScale(m_OriginalScale * m_ScaleMultiplier, m_ScaleDownDuration).SetEase(m_ScaleDownEase);
            else
                m_Renderer.transform.localScale = m_OriginalScale * m_ScaleMultiplier;
        }
        else
        {
            m_Renderer.color = UnityEngine.Color.white;
            if (!isInit)
                m_Renderer.transform.DOScale(m_OriginalScale, m_ScaleUpDuration).SetEase(m_ScaleUpEase);
            else
                m_Renderer.transform.localScale = m_OriginalScale;
        }
    }
}
