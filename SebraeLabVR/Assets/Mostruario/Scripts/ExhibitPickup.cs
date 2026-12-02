using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace SebraeLab
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
    public sealed class ExhibitPickup : XRGrabInteractable
    {
        private const float ReturnDelay = 20f;
        private Rigidbody body;
        private Vector3 displayPosition;
        private Quaternion displayRotation;
        private float returnAt = float.PositiveInfinity;

        protected override void Awake()
        {
            body = GetComponent<Rigidbody>();
            displayPosition = body.position;
            displayRotation = body.rotation;
            body.mass = .28f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            body.isKinematic = true;
            body.useGravity = false;

            colliders.Clear();
            colliders.Add(GetComponent<BoxCollider>());
            movementType = MovementType.Kinematic;
            useDynamicAttach = true;
            throwVelocityScale = 1f;
            throwAngularVelocityScale = .7f;
            retainTransformParent = true;
            base.Awake();
        }

        protected override void OnSelectEntering(SelectEnterEventArgs args)
        {
            if (!isSelected)
            {
                returnAt = float.PositiveInfinity;
                body.isKinematic = false;
                body.useGravity = true;
            }
            base.OnSelectEntering(args);
        }

        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            if (!isSelected)
                returnAt = Time.time + ReturnDelay;
        }

        public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
        {
            base.ProcessInteractable(updatePhase);
            if (updatePhase != XRInteractionUpdateOrder.UpdatePhase.Dynamic ||
                isSelected || float.IsPositiveInfinity(returnAt))
                return;

            if (Time.time >= returnAt ||
                (Time.time >= returnAt - ReturnDelay + .15f && body.position.y < displayPosition.y - 3f))
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.isKinematic = true;
                body.useGravity = false;
                body.position = displayPosition;
                body.rotation = displayRotation;
                returnAt = float.PositiveInfinity;
            }
        }
    }
}
