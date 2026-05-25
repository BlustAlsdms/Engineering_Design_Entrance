using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LongPressButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Long Press")]
    public float holdTime = 1f;

    [Header("Visual")]
    [SerializeField] private Image targetImage;
    [SerializeField] private float darkenAmount = 0.6f;

    private float pressStartTime;
    private bool isHolding;

    private Color originalColor;

    public System.Action onLongPress;
    public System.Action onClick;

    private void Awake()
    {
        if (targetImage == null)
            targetImage = GetComponent<Image>();

        originalColor = targetImage.color;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
        pressStartTime = Time.time;

        SetDarkState();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isHolding)
        {
            RestoreColor();
            return;
        }

        isHolding = false;

        RestoreColor();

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
                isHolding = false;

                RestoreColor();

                onLongPress?.Invoke();
            }
        }
    }

    private void SetDarkState()
    {
        if (targetImage == null) return;

        targetImage.color = originalColor * darkenAmount;
    }

    private void RestoreColor()
    {
        if (targetImage == null) return;

        targetImage.color = originalColor;
    }
}