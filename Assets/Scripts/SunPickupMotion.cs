using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SunPickupMotion : MonoBehaviour
{
    [SerializeField] private float maxFallSpeed = 1.8f;
    [SerializeField] private float floatAmplitude = 0.18f;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private float rotationSpeed = 45f;
    [SerializeField] private float settleVelocity = 0.05f;

    private Rigidbody rb;
    private bool floating;
    private Vector3 floatOrigin;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (floating)
        {
            return;
        }

        if (rb.linearVelocity.y < -maxFallSpeed)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -maxFallSpeed, rb.linearVelocity.z);
        }

        if (Mathf.Abs(rb.linearVelocity.y) <= settleVelocity && rb.position.y <= 0.4f)
        {
            StartFloating();
        }
    }

    private void Update()
    {
        if (!floating)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
            return;
        }

        float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = floatOrigin + Vector3.up * yOffset;
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!floating && collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            StartFloating();
        }
    }

    private void StartFloating()
    {
        floating = true;
        floatOrigin = transform.position + Vector3.up * 0.35f;
        rb.isKinematic = true;
        rb.useGravity = false;
    }
}
