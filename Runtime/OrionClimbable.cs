using UnityEngine;

namespace OrionLocomotion
{
    public interface IOrionClimbable
    {
        bool IsClimbable { get; }
        Vector3 GetClimbAnchorPosition();
    }

    public class OrionClimbable : MonoBehaviour, IOrionClimbable
    {
        public bool isClimbable = true;
        public bool IsClimbable => isClimbable;
        public Vector3 GetClimbAnchorPosition() => transform.position;
    }
}
