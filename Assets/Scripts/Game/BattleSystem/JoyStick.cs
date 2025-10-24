using Unity.VisualScripting;
using Unity.VisualScripting.InputSystem;
using UnityEngine;
using UnityEngine.EventSystems;

public class JoyStick : MonoBehaviour , IDragHandler , IPointerDownHandler , IPointerUpHandler
{
    public RectTransform JSBG; // Joy Stick Back Ground
    public RectTransform Handle;
    public RectTransform BGPivot;
    public RectTransform JSBG_Arrow;
    public GameObject JSBG_Arrow_Image;
    private Vector2 inputVector;
    public float handleRange = 500f;
    public float HandleRadious = 3; // 조이스틱의 스틱부분 움직일수있는 범위

    //드래그 시작
    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }
    //드래그 중
    public void OnDrag(PointerEventData eventData)
    {
        //배경기준 좌표 계산
        Vector2 Pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(BGPivot, eventData.position, eventData.pressEventCamera, out Pos);
        //정규화
        Pos = Pos / (BGPivot.sizeDelta / 2f);
        inputVector = (Pos.magnitude > 1.0f) ? Pos.normalized : Pos;
        //핸들이동
        Handle.anchoredPosition = inputVector * (BGPivot.sizeDelta / 2f) * HandleRadious;
        JSBG_Arrow_Image.SetActive(true);
        //JSBG 회전
        if (inputVector != null)
        {
            float angle = Mathf.Atan2(inputVector.y, inputVector.x) * Mathf.Rad2Deg - 90f;
            JSBG.rotation = Quaternion.Euler(0, 0, angle);
            JSBG_Arrow.rotation = Quaternion.Euler(0, 0, angle);
        }
    }
    //드래그 끝
    public void OnPointerUp(PointerEventData eventData)
    {
        inputVector = Vector2.zero;
        Handle.anchoredPosition = Vector2.zero;
        JSBG_Arrow_Image.SetActive(false);
    }
    //조이스틱 값 접근하는용
    public float Horizontal => inputVector.x;
    public float Vertical => inputVector.y;
    public Vector2 Direction => new Vector2(Horizontal, Vertical);
}
