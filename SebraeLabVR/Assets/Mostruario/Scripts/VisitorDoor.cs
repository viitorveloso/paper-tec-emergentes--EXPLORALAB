using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace SebraeLab
{
    [RequireComponent(typeof(XRSimpleInteractable))]
    public sealed class VisitorDoor : MonoBehaviour
    {
        private const float TravelTime = 1f;

        private sealed class Leaf
        {
            public Rigidbody body;
            public BoxCollider panel;
            public Vector3 closedPosition;
            public Vector3 travel;

            public Vector3 PositionAt(float opening) => closedPosition + travel * opening;
        }

        private readonly Leaf[] leaves = new Leaf[2];
        private CharacterController player;
        private XRSimpleInteractable interactable;
        private float progress;
        private bool opening;
        private int lastSelectionFrame = -1;

        public static void Create(MeshRenderer source, Mesh left, Mesh right, Material handleMaterial,
            Vector3 origin, Vector3 rail, float travel, CharacterController player)
        {
            var assembly = new GameObject(source.name + " (interativa)");
            assembly.SetActive(false);
            Transform root = assembly.transform;
            root.SetParent(source.transform.parent, true);
            root.SetPositionAndRotation(origin, Quaternion.LookRotation(Vector3.Cross(rail, Vector3.up)));

            var door = assembly.AddComponent<VisitorDoor>();
            door.player = player;
            door.leaves[0] = CreateLeaf(root, left, source.sharedMaterials, handleMaterial, -travel);
            door.leaves[1] = CreateLeaf(root, right, source.sharedMaterials, handleMaterial, travel);
            source.gameObject.SetActive(false);
            assembly.SetActive(true);
        }

        private static Leaf CreateLeaf(Transform root, Mesh mesh, Material[] materials,
            Material handleMaterial, float travel)
        {
            var leaf = new GameObject(mesh.name);
            leaf.transform.SetParent(root, false);
            leaf.AddComponent<MeshFilter>().sharedMesh = mesh;
            leaf.AddComponent<MeshRenderer>().sharedMaterials = materials;
            var body = leaf.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.Interpolate;

            Bounds bounds = mesh.bounds;
            var panel = leaf.AddComponent<BoxCollider>();
            panel.center = bounds.center;
            panel.size = new Vector3(bounds.size.x, bounds.size.y, Mathf.Max(bounds.size.z, .045f));

            var handle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            handle.name = "Puxador";
            handle.transform.SetParent(leaf.transform, false);
            float edge = travel < 0 ? bounds.max.x - .14f : bounds.min.x + .14f;
            handle.transform.localPosition = new Vector3(edge, bounds.min.y + 1.05f, bounds.center.z);
            handle.transform.localScale = new Vector3(.045f, .27f, panel.size.z + .07f);
            handle.GetComponent<MeshRenderer>().sharedMaterial = handleMaterial;

            return new Leaf
            {
                body = body,
                panel = panel,
                closedPosition = leaf.transform.position,
                travel = root.right * travel + root.forward * .075f
            };
        }

        private void Awake() => interactable = GetComponent<XRSimpleInteractable>();
        private void OnEnable() => interactable.selectEntered.AddListener(Toggle);
        private void OnDisable() => interactable.selectEntered.RemoveListener(Toggle);

        private void Toggle(SelectEnterEventArgs args)
        {
            if (Time.frameCount == lastSelectionFrame)
                return;

            lastSelectionFrame = Time.frameCount;
            opening = !opening;
        }

        private void FixedUpdate()
        {
            float target = opening ? 1f : 0f;
            if (progress == target)
                return;

            float next = Mathf.MoveTowards(progress, target, Time.fixedDeltaTime / TravelTime);
            float position = Mathf.SmoothStep(0f, 1f, next);

            if (WouldHitPlayer(leaves[0], position) || WouldHitPlayer(leaves[1], position))
            {
                // Se alguém estiver na passagem, volte a abrir quando as folhas estiverem fechando.
                opening = true;
                return;
            }

            progress = next;
            foreach (Leaf leaf in leaves)
                leaf.body.MovePosition(leaf.PositionAt(position));
        }

        private bool WouldHitPlayer(Leaf leaf, float position)
        {
            return player != null && player.enabled &&
                Physics.ComputePenetration(leaf.panel, leaf.PositionAt(position), leaf.body.rotation,
                    player, player.transform.position, player.transform.rotation, out _, out _);
        }
    }
}