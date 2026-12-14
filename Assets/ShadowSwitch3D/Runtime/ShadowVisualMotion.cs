using UnityEngine;

namespace ShadowSwitch3D
{
    /// <summary>Animates decorative children only; gameplay roots and colliders remain unchanged.</summary>
    public sealed class ShadowVisualMotion : MonoBehaviour
    {
        [SerializeField] float rotationSpeed = 45f;
        [SerializeField] float bobHeight = .12f;
        [SerializeField] float bobSpeed = 2f;
        [SerializeField] bool rotate = true;
        Vector3 initialPosition;
        Quaternion initialRotation;
        void Awake() { initialPosition = transform.localPosition; initialRotation = transform.localRotation; }
        public void Configure(float degrees, float height, float frequency, bool spin)
        { rotationSpeed = degrees; bobHeight = height; bobSpeed = frequency; rotate = spin; }
        void Update()
        {
            float time = Time.time;
            transform.localPosition = initialPosition + Vector3.up * (Mathf.Sin(time * bobSpeed) * bobHeight);
            if (rotate) transform.localRotation = Quaternion.AngleAxis(time * rotationSpeed, Vector3.up) * initialRotation;
        }
    }
}
