using UnityEngine;
using DG.Tweening;

public class TutorialController : MonoBehaviour
{
    [SerializeField] private Transform m_SwipeHint;
    [SerializeField] private Transform m_ShiftHint;
    
    private bool m_IsInited;
    
    public void Init()
    {
        m_IsInited = true;

        float minScale = 0.8f;
        float maxScale = 1.2f;
        float duration = 1f;

        m_SwipeHint.gameObject.SetActive(true);
        
        m_SwipeHint
            .DOScale(maxScale, duration / 2)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo); 
    }

    public void TryHideSwipeHint()
    {
        if (!m_IsInited)
            return;
        
        m_SwipeHint.DOKill();
        m_SwipeHint.localScale = Vector3.one;
        m_SwipeHint.gameObject.SetActive(false);
    }

    public void TryShowShiftHint()
    {
        if (!m_IsInited)
            return;
        
        m_ShiftHint.gameObject.SetActive(true);
        
        float minScale = 0.8f;
        float maxScale = 1.2f;
        float duration = 1f;

        m_ShiftHint
            .DOScale(maxScale, duration / 2)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo); 
    }

    public void TryHideShiftHint()
    {
        if (!m_IsInited)
            return;
        
        m_ShiftHint.DOKill();
        m_ShiftHint.localScale = Vector3.one;
        m_ShiftHint.gameObject.SetActive(false);
    }
    
    public void Shutdown()
    {
        if (!m_IsInited)
            return;
        
        m_SwipeHint.DOKill();
        m_ShiftHint.DOKill();
        m_SwipeHint.gameObject.SetActive(false);
        m_ShiftHint.gameObject.SetActive(false);
        m_SwipeHint.localScale = Vector3.one;
        m_ShiftHint.localScale = Vector3.one;
        m_IsInited = false;
    }
}
