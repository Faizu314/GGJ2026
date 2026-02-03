using System.Collections;
using TechJuego.InputControl;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private SpriteRenderer m_Renderer;
    
    private Sprite m_MaskA;
    private Sprite m_MaskB;
    
    private bool m_IsMoving;

    public void Init(Sprite maskA, Sprite maskB)
    {
        m_MaskA = maskA;
        m_MaskB = maskB;
    }
    
    public void OnMaskChanged(MaskType currentMask)
    {
        if (currentMask == MaskType.A)
            m_Renderer.sprite = m_MaskA;
        else
            m_Renderer.sprite = m_MaskB;
    }
    
    public void Move(Vector2Int position, float time)
    {
        StartCoroutine(MoveOverSeconds(gameObject, new(position.x, position.y, 0f), time));
    }

    private IEnumerator MoveOverSeconds(GameObject objectToMove, Vector3 end, float seconds)
    {
        m_IsMoving = true;
        float elapsedTime = 0;
        Vector3 startingPos = objectToMove.transform.position;
        while (elapsedTime < seconds)
        {
            objectToMove.transform.position = Vector3.Lerp(startingPos, end, (elapsedTime / seconds));
            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        objectToMove.transform.position = end;
        m_IsMoving = false;
    }
}
