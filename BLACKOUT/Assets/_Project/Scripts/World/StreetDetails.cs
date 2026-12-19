using UnityEngine;
namespace Blackout.World
{
    // Street clutter uses a single non-colliding mesh per district.
    public sealed class StreetDetails : MonoBehaviour
    {
        private Mesh mesh;
        private Material surface;
        private Session run;
        private readonly System.Random random = new(209);
        private readonly SalvageMesh art = new();
        private const int Tire=0x222425, Iron=0x565446, Blue=0x345D72, Rust=0x873F25, Yellow=0xC38028;
        private float Range(float min,float max) => min+(max-min)*(float)random.NextDouble();

        public void Setup(Session session)
        {
            run=session;
            var holder = new GameObject("Reclaimed streets",typeof(MeshFilter),typeof(MeshRenderer));
            holder.transform.SetParent(transform,false);
            for(int i=0;i<100;i++)
            {
                float x=Range(-16,16),z=Range(-15,15);
                bool lane=run.State.industrial ? Mathf.Abs(x%12)<1.7f || Mathf.Abs(z%12)<1.7f :
                    Mathf.Abs(x)<1.75f || Mathf.Abs(z)<1.75f;
                if (!lane)
                {
                    for(int j=0;j<18;j++)
                    {
                        float h=Range(.15f,.66f);
                        art.Box(j%3==0?0x8F803A:0x586B32,x+Range(-.56f,.56f),h*.4f+.07f,z+Range(-.56f,.56f),
                            Range(.028f,.08f),h,.032f,Range(0,180),Range(-39,39));
                    }
                }
                for(int j=0;j<4;j++)
                {
                    float h=Range(.03f,.128f);
                    art.Box(j%3==0?0x847769:0x494747,x+Range(-.77f,.77f),.068f,z+Range(-.8f,.8f),
                        h*1.7f,h,h*1.4f,Range(-65,65),Range(-14,14));
                }
                if(i%3==0) art.Box(0xB5A790,x,.062f,z,.21f,.012f,.28f,Range(0,160));
            }
            if(run.State.industrial)
            {
                Forklift(-7.8f,5.25f);
                Barrels(11.6f,-8.1f); Barrels(-13,5); Barrels(6,12);
                for(int j=0;j<7;j++)
                {
                    art.Box(Iron,11.4f+j*.73f,.78f,12,.052f,1.56f,.055f);
                    for(int k=0;k<6;k++)
                    {
                        art.Box(Iron,11.7f+j*.73f,.24f+k*.21f,12,.89f,.026f,.026f,0,17);
                        art.Box(Iron,11.7f+j*.73f,.24f+k*.21f,12,.89f,.026f,.026f,0,-17);
                    }
                }
            }
            else
            {
                Barrels(-8.47f,-7.46f); Barrels(4,-10.2f); Barrels(-10,6);
                for(int j=0;j<7;j++)
                {
                    float x=-8.74f+j*.47f;
                    art.Box(j%2==0?Rust:0xCCBA92,x,2.91f,6.83f,.47f,.1f,1.72f);
                    art.Box(j%2==0?Rust:0xCCBA92,x,2.73f,6.01f,.47f,.38f,.08f);
                }
                for(int j=0;j<=1;j++) art.Box(Iron,-8.89f+j*3.1f,1.45f,6.07f,.057f,2.92f,.057f);
            }
            mesh=art.Finish();
            surface=new Material(UnityEngine.Resources.Load<Shader>("WardInterior"));
            surface.SetFloat("_Exterior",1);
            holder.GetComponent<MeshFilter>().sharedMesh=mesh;
            holder.GetComponent<MeshRenderer>().sharedMaterial=surface;
        }
        private void Barrels(float x,float z)
        {
            for(int i=0;i<3;i++)
            {
                Vector3 p=new(x+i*.68f,.05f,z+Range(-.34f,.34f));
                art.Rod(i==1 ? Rust:Blue,p,p+Vector3.up*.94f,.31f,12);
                for(int j=0;j<4;j++)
                {
                    var a=p+Vector3.up*(.035f+j*.29f);
                    art.Rod(Iron,a,a+Vector3.up*.045f,.324f,12);
                }
            }
        }
        private void Forklift(float x,float z)
        {
            art.Box(Yellow,x,.53f,z,1.44f,.66f,2.4f);
            art.Box(Iron,x,.95f,z+.63f,1.22f,.55f,.98f);
            art.Box(Tire,x,1.23f,z+.21f,.79f,.75f,.16f);
            for(int j=-1;j<=1;j+=2)
            {
                for(int k=-1;k<=1;k+=2)
                {
                    var p=new Vector3(x+.63f*k,.38f,z+.79f*j);
                    art.Rod(Tire,p,p+Vector3.right*(.21f*k),.38f,12);
                    art.Box(Iron,p.x,1.57f,p.z,.078f,1.87f,.074f);
                }
                art.Box(Tire,x+j*.42f,1.45f,z-1.36f,.142f,2.82f,.16f);
                art.Box(Iron,x+j*.42f,.23f,z-2.07f,.142f,.089f,1.52f);
            }
            art.Box(Yellow,x,2.51f,z,1.49f,.097f,1.92f);
        }
        private void Update()
        {
            float t=run.Clock.TimeOfDay01;
            surface.SetFloat("_Day",Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min(t-.21f,.82f-t)*12)));
        }
        private void OnDestroy()
        {
            if(surface) Destroy(surface);
            if(mesh) Destroy(mesh);
        }
    }
}
