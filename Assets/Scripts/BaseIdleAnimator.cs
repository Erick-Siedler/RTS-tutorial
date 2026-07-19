using UnityEngine;

public class BaseIdleAnimator : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float bobAmplitude = 0.08f;
    [SerializeField] private float bobSpeed = 1.4f;
    [SerializeField] private float swayAngle = 2.5f;
    [SerializeField] private float swaySpeed = 1f;

    private Vector3 startLocalPosition;
    private Quaternion startLocalRotation;

    private void Start()
    {
        if (target == null)
        {
            target = transform;
        }

        startLocalPosition = target.localPosition;
        startLocalRotation = target.localRotation;
    }

    private void Update()
    {
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        float sway = Mathf.Sin(Time.time * swaySpeed) * swayAngle;

        target.localPosition = startLocalPosition + Vector3.up * bob;
        target.localRotation = startLocalRotation * Quaternion.Euler(0f, 0f, sway);
    }
}
