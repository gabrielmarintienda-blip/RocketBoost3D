using UnityEngine;
using DG.Tweening;

public class MovingObstacle : MonoBehaviour
{
    [SerializeField] private Vector3 movement = new Vector3(0, 3f, 0);
    [SerializeField] private float duration = 2f;
    [SerializeField] private float delay = 0f;
    [Tooltip("If enabled, the movement uses world axes (ignores the parent's rotation and scale). Disable it to move along the parent's local axes")]
    [SerializeField] private bool useWorldSpace = true;

    private Tween moveTween;

    void Start()
    {
        MoveObstacle();
    }

    private void MoveObstacle()
    {
        // The target is computed once from the current position, so the obstacle
        // oscillates between its start point and start + movement
        if (useWorldSpace)
        {
            moveTween = transform.DOMove(transform.position + movement, duration);
        }
        else
        {
            moveTween = transform.DOLocalMove(transform.localPosition + movement, duration);
        }

        moveTween
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetDelay(delay)
            .SetLink(gameObject); // Kills the tween automatically if the object is destroyed or disabled
    }
}