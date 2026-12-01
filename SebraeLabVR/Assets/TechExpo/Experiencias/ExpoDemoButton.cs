using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace SebraeLab.TechExpo
{
    [DisallowMultipleComponent, RequireComponent(typeof(XRSimpleInteractable), typeof(BoxCollider))]
    public sealed class ExpoDemoButton : MonoBehaviour
    {
        [SerializeField] private UnityEvent pressed = new UnityEvent();

        private XRSimpleInteractable interactable;
        private BoxCollider buttonCollider;
        private int lastPressFrame = -1;
        public UnityEvent Pressed => pressed;

        private void Awake()
        {
            interactable = GetComponent<XRSimpleInteractable>();
            buttonCollider = GetComponent<BoxCollider>();
        }

        private void OnEnable() => interactable.selectEntered.AddListener(OnSelected);
        private void OnDisable() => interactable.selectEntered.RemoveListener(OnSelected);
        private void OnSelected(SelectEnterEventArgs args) => Press();

        private void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
                return;
            Camera camera = Camera.main;
            if (camera == null)
                return;
            Ray ray = camera.ScreenPointToRay(mouse.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, 3.5f, ~0, QueryTriggerInteraction.Ignore) &&
                hit.collider == buttonCollider)
                Press();
        }

        public void Press()
        {
            if (lastPressFrame == Time.frameCount)
                return;
            lastPressFrame = Time.frameCount;
            pressed.Invoke();
        }
    }
}
