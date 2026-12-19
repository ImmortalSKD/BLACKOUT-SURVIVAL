using UnityEngine;
namespace Blackout.World
{
    public sealed class Embers : MonoBehaviour
    {
        public Light flame;
        private void Update()
        {
            float pulse = Mathf.PerlinNoise(30,Time.time * 6);
            flame.intensity = 7 + pulse * 22;
            transform.localScale = new Vector3(1,.6f + pulse,1);
        }
    }
}
