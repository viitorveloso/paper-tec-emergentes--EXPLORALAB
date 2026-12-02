using UnityEngine;

namespace SebraeLab.TechExpo
{
    public sealed class RoverLidarDemo : MonoBehaviour
    {
        public Transform rover;
        public Transform scanner;
        public LineRenderer[] rays;
        public BoxCollider[] obstacles;
        public Material freeSpace;
        public Material detection;
        public Component reading;
        public Component buttonLabel;
        private float elapsed = 10.2f;
        private bool paused;
        private int displayedHits = -1;
        private const float Duration = 13f;
        private const float Range = .225f;

        private void Update()
        {
            if (!paused)
            {
                elapsed = Mathf.Repeat(elapsed + Time.deltaTime, Duration);
                Draw(elapsed);
            }
        }

        public void Toggle()
        {
            paused = !paused;
            SpatialText.Set(buttonLabel, paused ? "RETOMAR" : "PAUSAR");
        }

        public void Draw(float seconds)
        {
            float angle = seconds / Duration * Mathf.PI * 2;
            rover.localPosition = new Vector3(.267f * Mathf.Cos(angle), .022f, .150f * Mathf.Sin(angle));
            var tangent = new Vector3(-.267f * Mathf.Sin(angle),0,.150f * Mathf.Cos(angle));
            rover.localRotation = Quaternion.LookRotation(tangent);
            Vector3 origin = scanner.position;
            int hits = 0;
            for (int i = 0; i < rays.Length; i++)
            {
                float bearing = seconds * Mathf.PI * 2 + i * (Mathf.PI * 2 / rays.Length);
                Vector3 direction = transform.TransformDirection(new Vector3(Mathf.Cos(bearing),0,Mathf.Sin(bearing)));
                var ray = new Ray(origin,direction);
                float distance = Range;
                bool hitSurface = false;
                foreach (var obstacle in obstacles)
                {
                    if (obstacle.Raycast(ray,out RaycastHit hit,distance))
                    {
                        distance = hit.distance;
                        hitSurface = true;
                    }
                }
                var line = rays[i];
                line.SetPosition(0,transform.InverseTransformPoint(origin));
                line.SetPosition(1,transform.InverseTransformPoint(ray.GetPoint(distance)));
                line.sharedMaterial = hitSurface ? detection : freeSpace;
                if (hitSurface)
                    hits++;
            }
            if (hits != displayedHits)
            {
                displayedHits = hits;
                SpatialText.Set(reading, hits + (hits == 1 ? " RETORNO" : " RETORNOS"));
            }
        }
    }
}
