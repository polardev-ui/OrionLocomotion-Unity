using UnityEngine;

namespace OrionLocomotion
{
    [DisallowMultipleComponent]
    public class OrionLocomotion : MonoBehaviour
    {
        [Header("Thruster Inputs")]
        [Range(0f, 1f)] public float inputLeftThruster = 0f;
        [Range(0f, 1f)] public float inputRightThruster = 0f;

        [Header("Thruster Tuning")]
        public float smallThrusterStrength = 18f; // acceleration (m/s^2)
        public float maxThrusterSpeed = 16f;      // m/s, 0 = no clamp
        public bool consumeFuel = true;
        [Range(0f, 1f)] public float thrusterFuel = 1f;
        public float thrusterFuelDrainPerSecond = 0.15f;
        public float thrusterFuelRegenPerSecond = 0.20f;

        [Header("References")]
        public Transform leftHand;
        public Transform rightHand;
        public Rigidbody body;

        [Header("Climb")]
        public bool isClimbing = false;
        public Transform currentClimber;

        public bool IsClimbable(GameObject target)
        {
            if (target == null) return false;
            if (target.TryGetComponent<IOrionClimbable>(out var c)) return c.IsClimbable;
            return target.CompareTag("Climbable");
        }

        public void SetThrusterInput(bool left, float value)
        {
            value = Mathf.Clamp01(value);
            if (left) inputLeftThruster = value; else inputRightThruster = value;
        }

        void Reset()
        {
            body = GetComponent<Rigidbody>();
        }

        void Awake()
        {
            if (body == null) body = GetComponent<Rigidbody>();
        }

        void Update()
        {
            float combined = Mathf.Clamp01(inputLeftThruster) + Mathf.Clamp01(inputRightThruster);
            if (consumeFuel && combined <= Mathf.Epsilon)
            {
                thrusterFuel = Mathf.Clamp01(thrusterFuel + thrusterFuelRegenPerSecond * Time.deltaTime);
            }
            ApplyThrusterForce(Time.deltaTime);
        }

        public void ApplyThrusterForce(float dt)
        {
            if (body == null || isClimbing || dt <= 0f) return;

            float left = Mathf.Clamp01(inputLeftThruster);
            float right = Mathf.Clamp01(inputRightThruster);
            if (left <= 0f && right <= 0f) return;
            if (consumeFuel && thrusterFuel <= 0f) return;

            Vector3 accel = Vector3.zero;
            if (left > 0f) accel += GetLeftThrusterDirection() * (left * smallThrusterStrength);
            if (right > 0f) accel += GetRightThrusterDirection() * (right * smallThrusterStrength);
            if (accel.sqrMagnitude <= Mathf.Epsilon) return;

#if UNITY_6000_0_OR_NEWER
            Vector3 v = body.linearVelocity + accel * dt;
#else
            Vector3 v = body.velocity + accel * dt;
#endif
            if (maxThrusterSpeed > 0f && v.magnitude > maxThrusterSpeed)
            {
                v = v.normalized * maxThrusterSpeed;
            }
#if UNITY_6000_0_OR_NEWER
            body.linearVelocity = v;
#else
            body.velocity = v;
#endif

            if (consumeFuel)
            {
                float drain = ((left + right) * 0.5f) * thrusterFuelDrainPerSecond * dt;
                thrusterFuel = Mathf.Clamp01(thrusterFuel - drain);
            }
        }

        public Vector3 GetLeftThrusterDirection()
        {
            if (leftHand != null) return leftHand.forward.normalized;
            return (transform.forward - transform.right * 0.2f).normalized;
        }

        public Vector3 GetRightThrusterDirection()
        {
            if (rightHand != null) return rightHand.forward.normalized;
            return (transform.forward + transform.right * 0.2f).normalized;
        }

        public void TryBeginClimb(GameObject climbActor)
        {
            if (!IsClimbable(climbActor)) return;
            Server_OnClimbActor(climbActor);
        }

        public void Server_OnClimbActor(GameObject climbActor)
        {
            if (!IsClimbable(climbActor)) return;
            currentClimber = climbActor.transform;
            isClimbing = true;
            if (body != null)
            {
#if UNITY_6000_0_OR_NEWER
                body.linearVelocity = Vector3.zero;
#else
                body.velocity = Vector3.zero;
#endif
                body.useGravity = false;
            }
            Client_OnClimbedByOther(gameObject);
        }

        public void Client_OnClimbedByOther(GameObject climber)
        {
            // Hook for animation/VFX/audio.
            isClimbing = currentClimber != null;
        }

        public void EndClimb()
        {
            currentClimber = null;
            isClimbing = false;
            if (body != null) body.useGravity = true;
        }
    }
}
