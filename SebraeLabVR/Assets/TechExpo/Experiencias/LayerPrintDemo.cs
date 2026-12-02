using UnityEngine;

namespace SebraeLab.TechExpo
{
    public sealed class LayerPrintDemo : MonoBehaviour
    {
        public Transform head;
        public Transform rail;
        public Transform progress;
        public GameObject[] layers;
        public Component readout;
        private const float LayerHeight = .006f;
        private const float Radius = .055f;
        private const float Rate = 1.55f;
        private float elapsed = 5f;
        private int displayedLayers = -1;

        private void Update()
        {
            elapsed = Mathf.Repeat(elapsed + Time.deltaTime,layers.Length / Rate + 2.8f);
            Draw(elapsed);
        }

        public void Restart()
        {
            elapsed = 0;
            Draw(elapsed);
        }

        public void Draw(float seconds)
        {
            float layerProgress = Mathf.Min(seconds * Rate,layers.Length);
            int count = Mathf.Clamp(Mathf.FloorToInt(layerProgress),0,layers.Length);
            float angle = (layerProgress % 1f) * Mathf.PI * 2;
            float height = count * LayerHeight;
            head.localPosition = new Vector3(Mathf.Cos(angle) * Radius,height+.045f,Mathf.Sin(angle) * Radius);
            rail.localPosition = new Vector3(0,height+.078f,head.localPosition.z);
            if (count == displayedLayers)
                return;
            displayedLayers = count;
            for (int i = 0; i < layers.Length; i++)
                layers[i].SetActive(i < count);
            float width = .106f * count / layers.Length;
            progress.localScale = new Vector3(Mathf.Max(.001f,width),.006f,.003f);
            progress.localPosition = new Vector3(-.053f + width * .5f,-.041f,-.008f);
            SpatialText.Set(readout, count + " / " + layers.Length + " CAMADAS");
        }
    }
}
