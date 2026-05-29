using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TableScrollSnap : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform content;

    [Header("Snap")]
    [SerializeField] private float snapSpeed = 10f;
    [SerializeField] private float tableWidth = 1080f;

    [Tooltip("다음 페이지로 넘어가기 위한 비율")]
    [Range(0f, 1f)]
    [SerializeField] private float snapThreshold = 0.3f;

    [Header("Velocity")]
    [SerializeField] private float stopVelocity = 200f;

    public int CurrentIndex { get; private set; }

    private bool _isDragging;
    private bool _waitForSnap;
    private bool _isSnapping;

    private Vector2 _targetPosition;

    private void Update()
    {
        // 드래그 끝난 뒤 관성 거의 멈출 때까지 기다림
        if (_waitForSnap)
        {
            float velocity = Mathf.Abs(scrollRect.velocity.x);

            if (velocity <= stopVelocity)
            {
                _waitForSnap = false;
                SnapToNearest();
            }
        }

        // 스냅 이동
        if (_isSnapping)
        {
            content.anchoredPosition = Vector2.Lerp(
                content.anchoredPosition,
                _targetPosition,
                Time.deltaTime * snapSpeed
            );

            if (Vector2.Distance(content.anchoredPosition, _targetPosition) < 1f)
            {
                content.anchoredPosition = _targetPosition;

                scrollRect.velocity = Vector2.zero;

                _isSnapping = false;

                Debug.Log($"스냅 완료 : {CurrentIndex}");
            }
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _isDragging = true;

        _waitForSnap = false;
        _isSnapping = false;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _isDragging = false;

        // 바로 스냅하지 않고 기다림
        _waitForSnap = true;
    }

    private void SnapToNearest()
    {
        float currentX = -content.anchoredPosition.x;

        int baseIndex = Mathf.FloorToInt(currentX / tableWidth);

        float offset = currentX % tableWidth;
        float ratio = offset / tableWidth;

        int targetIndex = baseIndex;

        if (ratio >= snapThreshold)
        {
            targetIndex++;
        }

        targetIndex = Mathf.Max(0, targetIndex);

        float targetX = -(targetIndex * tableWidth);

        CurrentIndex = targetIndex;

        _targetPosition = new Vector2(
            targetX,
            content.anchoredPosition.y
        );

        _isSnapping = true;
    }
}