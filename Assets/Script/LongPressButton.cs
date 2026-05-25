using UnityEngine;
using UnityEngine.EventSystems;

public class LongPressButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public float holdTime = 1f; // 길게 누르는 기준 시간
    private float pressStartTime;
    private bool isHolding;

    public System.Action onLongPress;
    public System.Action onClick; // 짧게 눌렀을 때

    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
        pressStartTime = Time.time;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isHolding) return;

        isHolding = false;

        float duration = Time.time - pressStartTime;

        if (duration >= holdTime)
        {
            onLongPress?.Invoke();
        }
        else
        {
            onClick?.Invoke();
        }
    }

    private void Update()
    {
        if (isHolding)
        {
            float duration = Time.time - pressStartTime;

            if (duration >= holdTime)
            {
                // 한 번만 호출되게 처리
                isHolding = false;
                onLongPress?.Invoke();
            }
        }
    }
}