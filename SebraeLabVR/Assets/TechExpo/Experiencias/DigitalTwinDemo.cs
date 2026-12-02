using UnityEngine;

namespace SebraeLab.TechExpo
{
    public sealed class DigitalTwinDemo : MonoBehaviour
    {
        public Transform scanLine;
        public Renderer[] indicators;
        public Transform[] bars;
        public Material idleIndicator;
        public Material occupancyIndicator;
        public Material energyIndicator;
        public Component modeLabel;
        public Component reading;
        private float elapsed = 1.8f;
        private bool energy;
        private int displayedReading = -1;

        private void Update()
        {
            elapsed = Mathf.Repeat(elapsed + Time.deltaTime,24f);
            Draw(elapsed);
        }

        public void ChangeMode()
        {
            energy = !energy;
            Draw(elapsed);
        }

        public void Draw(float seconds)
        {
            scanLine.localPosition = new Vector3(Mathf.Lerp(-.315f,.315f,Mathf.PingPong(seconds*.32f,1)),.081f,0);
            int count = 0;
            for (int index = 0; index < indicators.Length; index++)
            {
                float activity = .5f + .5f * Mathf.Sin(seconds * 1.1f + index * 1.72f);
                bool active = activity > .49f;
                if (active)
                    count++;
                indicators[index].sharedMaterial = active ? (energy ? energyIndicator : occupancyIndicator) : idleIndicator;
                float height = .012f + activity * (energy ? .075f : .048f);
                var bar = bars[index];
                bar.localScale = new Vector3(.015f,height,.015f);
                var position = bar.localPosition;
                position.y = .024f + height * .5f;
                bar.localPosition = position;
            }
            int value = energy ? 104 + count * 43 : 2 + count * 3;
            if (value != displayedReading)
            {
                displayedReading = value;
                SpatialText.Set(modeLabel, energy ? "ENERGIA" : "OCUPA\u00c7\u00c3O");
                SpatialText.Set(reading, value + (energy ? " W" : " PESSOAS"));
            }
        }
    }
}
