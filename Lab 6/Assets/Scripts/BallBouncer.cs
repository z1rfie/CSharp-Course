using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class BallBouncer : MonoBehaviour
{
    [Range(0.1f, 1f)] public float bounciness = 0.8f;
    public float minBounceSpeed = 1f;

    public float drag = 0.1f;
    public float angularDrag = 0.1f;

    private Rigidbody rb;
    private Vector3 lastVelocity;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // настройка rigidbody
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.linearDamping = drag;
        rb.angularDamping = angularDrag;

        // физика
        var physicMaterial = new PhysicsMaterial
        {
            bounciness = this.bounciness,
            frictionCombine = PhysicsMaterialCombine.Minimum,
            bounceCombine = PhysicsMaterialCombine.Maximum,
            dynamicFriction = 0.1f,
            staticFriction = 0.1f
        };

        GetComponent<Collider>().material = physicMaterial;
    }

    void FixedUpdate()
    {
        lastVelocity = rb.linearVelocity; 
    }

    void OnCollisionEnter(Collision collision)
    {
        if (lastVelocity.magnitude > 0.1f)
        {
            Vector3 normal = collision.contacts[0].normal;
            Vector3 reflectDirection = Vector3.Reflect(lastVelocity.normalized, normal);
            float newSpeed = Mathf.Max(lastVelocity.magnitude * bounciness, minBounceSpeed);

            rb.linearVelocity = reflectDirection * newSpeed;
        }
    }
}