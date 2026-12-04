using System;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace SebraeLab
{
    [DefaultExecutionOrder(-80)]
    public sealed class VisitorGameplay : MonoBehaviour
    {
        [SerializeField] private string[] displays;
        [SerializeField] private string[] individualPickups;
        [SerializeField] private string[] furniture;
        [Serializable]
        private sealed class SlidingDoor
        {
            public string path;
            public Mesh left;
            public Mesh right;
            public Vector3 origin;
            public Vector3 rail;
            public float travel;
        }

        [SerializeField] private SlidingDoor[] doors;
        [SerializeField] private Material doorHandleMaterial;

        private void Awake()
        {
            GameObject[] roots = gameObject.scene.GetRootGameObjects();
            CharacterController player = FindFirstObjectByType<CharacterController>();
            foreach (SlidingDoor door in doors)
            {
                Transform panel = Find(roots, door.path);
                if (panel == null)
                    continue;

                if (!panel.TryGetComponent(out MeshRenderer source) || door.left == null || door.right == null)
                {
                    Debug.LogWarning("Porta sem malhas para a interacao: " + door.path, this);
                    continue;
                }

                VisitorDoor.Create(source, door.left, door.right, doorHandleMaterial,
                    door.origin, door.rail, door.travel, player);
            }

            foreach (string path in furniture)
            {
                Transform surface = Find(roots, path);
                if (surface != null && !surface.GetComponentsInChildren<Collider>().Any(collider => collider.enabled))
                    AddBox(surface);
            }

            foreach (string path in displays)
            {
                Transform display = Find(roots, path);
                if (display == null)
                    continue;

                foreach (Transform item in display.GetComponentsInChildren<Transform>())
                    if (item.name.StartsWith("Produto - ", StringComparison.Ordinal))
                        AddPickup(item);
            }

            foreach (string path in individualPickups)
            {
                Transform item = Find(roots, path);
                if (item != null)
                    AddPickup(item);
            }
        }

        private Transform Find(GameObject[] roots, string path)
        {
            int separator = path.IndexOf('/');
            string rootName = separator < 0 ? path : path.Substring(0, separator);
            GameObject root = Array.Find(roots, candidate => candidate.name == rootName);
            Transform result = root == null ? null : (separator < 0 ? root.transform : root.transform.Find(path.Substring(separator + 1)));
            if (result == null)
                Debug.LogWarning("Objeto do percurso ausente: " + path, this);
            return result;
        }

        private static void AddPickup(Transform item)
        {
            if (item.GetComponent<XRBaseInteractable>() != null)
                return;

            Collider[] existing = item.GetComponentsInChildren<Collider>();
            BoxCollider grip = AddBox(item, item.GetComponent<BoxCollider>());
            if (grip == null)
                return;

            foreach (Collider collider in existing)
                if (collider != grip) collider.enabled = false;
            grip.enabled = true;

            item.gameObject.AddComponent<ExhibitPickup>();
        }

        private static BoxCollider AddBox(Transform item, BoxCollider box = null)
        {
            Bounds bounds = default;
            bool hasBounds = false;
            foreach (MeshRenderer renderer in item.GetComponentsInChildren<MeshRenderer>())
            {
                if (!renderer.enabled)
                    continue;

                Bounds mesh = renderer.localBounds;
                Matrix4x4 toItem = item.worldToLocalMatrix * renderer.localToWorldMatrix;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = mesh.center + Vector3.Scale(mesh.extents,
                        new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    Vector3 point = toItem.MultiplyPoint3x4(corner);
                    if (!hasBounds)
                    {
                        bounds = new Bounds(point, Vector3.zero);
                        hasBounds = true;
                    }
                    else
                        bounds.Encapsulate(point);
                }
            }

            if (!hasBounds)
                return null;

            if (box == null) box = item.gameObject.AddComponent<BoxCollider>();
            box.center = bounds.center;
            box.size = Vector3.Max(bounds.size, Vector3.one * .002f);
            return box;
        }
    }
}
