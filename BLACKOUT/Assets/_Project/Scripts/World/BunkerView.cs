using UnityEngine;
using UnityEngine.UI;
using Blackout.Shelter;
using Blackout.Power;
using Blackout.SaveLoad;

namespace Blackout.World
{
    public sealed class BunkerView : MonoBehaviour
    {
        private const int Metal=0x46535A, Soot=0x22272B, Pipe=0x9A8366, Timber=0x926246,
            Plank=0xB18A62, Rust=0x9D452D, Teal=0x356465, Paper=0xCABFA6,
            Lamp=0x1FFAF48, Mint=0x163FFA9, Olive=0x606849;
        private readonly SalvageMesh fixtures = new();
        private readonly System.Random rng = new(890);
        private Camera lens;
        private Material surface;
        private Mesh mesh;
        private RenderTexture target;
        private GameObject set;
        private SavePayload state;
        private bool lit;
        private float Range(float min,float max) => min+(float)rng.NextDouble()*(max-min);
        private void B(int color,float x,float y,float z,float w,float h,float d,float yaw=0,float tilt=0) =>
            fixtures.Box(color,x,y,z,w,h,d,yaw,tilt);
        private void Post(int c,float x,float y,float z,float height,float r) =>
            fixtures.Rod(c,new Vector3(x,y,z),new Vector3(x,y+height,z),r);

        public void Build(Session run, RawImage screen)
        {
            state=run.State;
            lit=run.Grid.Lit(Circuit.Lights);
            set=new GameObject("Relay Ward / interior",typeof(MeshFilter),typeof(MeshRenderer));
            set.layer=30;
            set.transform.position=new Vector3(0,-3500,0);
            Shell(); Workbench(); Bunks(); Utilities(); Pantry();
            mesh=fixtures.Finish();
            surface=new Material(UnityEngine.Resources.Load<Shader>("WardInterior"));
            surface.SetFloat("_Power",lit ? 1:0);
            set.GetComponent<MeshFilter>().sharedMesh=mesh;
            set.GetComponent<MeshRenderer>().sharedMaterial=surface;
            lens=new GameObject("Inspection camera",typeof(Camera)).GetComponent<Camera>();
            lens.transform.SetParent(set.transform,false);
            lens.enabled=false;
            lens.cullingMask=1<<30;
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=new Color32(11,17,21,255);
            lens.orthographic=true;
            lens.farClipPlane=55;
            target=new RenderTexture(1280,720,24,RenderTextureFormat.ARGB32);
            target.Create();
            lens.targetTexture=target;
            screen.texture=target;
            Focus(0);
        }
        public void Focus(int view)
        {
            var focus = view==0 ? new Vector3(0,1,0) :
                view==1 ? new Vector3(-2.3f,1.38f,1.08f) : new Vector3(2.5f,1.13f,1.12f);
            lens.transform.localPosition=focus+new Vector3(view==0?10:6,view==0?13:10,-15);
            lens.transform.LookAt(set.transform.position+focus);
            lens.orthographicSize=view==0 ? 6.05f : 3.16f;
            lens.Render();
        }
        private void OnDestroy()
        {
            if(lens) lens.targetTexture=null;
            if(target) {target.Release();Destroy(target);}
            if(set) Destroy(set);
            if(surface) Destroy(surface);
            if(mesh) Destroy(mesh);
        }
        private void Shell()
        {
            B(Soot,0,-.19f,0,10.43f,.36f,7.42f);
            for(int row=0;row<7;row++)
            for(int i=0;i<10;i++)
            {
                B(rng.Next(4)==0 ? 0x5B5651:0x635E58,i-4.5f,0,row-3,.977f,.055f,.98f);
                B(Metal,i-4.94f,.036f,row-3.43f,.039f,.012f,.039f);
            }
            for (int i=0;i<10;i++)
            {
                B(i%3==0?0x545C54:0x4B514D,i-4.5f,1.65f,3.58f,.981f,3.3f,.17f);
                if (i<7) B(i%2==0 ? Metal:0x484D4B,-5.07f,1.65f,i-3,.15f,3.3f,.98f);
                for (int j=0;j<5;j++)
                {
                    B(Soot,i-4.96f,.31f+j*.68f,3.47f,.045f,.045f,.054f);
                    if(i<7) B(Pipe,-4.97f,.32f+j*.68f,i-3.48f,.044f,.044f,.044f);
                }
            }
            for(int i=0;i<6;i++)
            {
                B(Soot,-5+i*2,1.75f,3.41f,.17f,3.5f,.29f);
                B(Pipe,-5+i*2,1.75f,3.25f,.055f,3.4f,.036f);
                B(Soot,-5+i*2,.28f,-3.49f,.15f,.58f,.23f);
                if(i!=0 && i!=3) B(0x6C5C51,-6+i*2,.24f,-3.5f,1.93f,.46f,.21f);
            }
            B(Metal,0,3.42f,3.49f,10.4f,.24f,.37f);
            B(Metal,-5,3.42f,0,.36f,.24f,7.33f);
            B(Soot,5,.25f,0,.23f,.5f,7.3f);
            for(int j=0;j<4;j++) B(Timber,0,.019f-j*.09f,-3.72f-j*.31f,1.86f,.12f,.34f);
            for(int j=0;j<2;j++)
            {
                float y=2.8f+j*.31f;
                fixtures.Rod(j==0?Pipe:Metal,new Vector3(-4.72f,y,3.11f),new Vector3(4.84f,y,3.11f),.115f);
                fixtures.Rod(j==0?Pipe:Metal,new Vector3(-4.71f,y,3.13f),new Vector3(-4.71f,y,-3.39f),.11f);
                for(int i=0;i<9;i++)
                {
                    fixtures.Rod(Soot,new Vector3(-4.1f+i,y,3.11f),new Vector3(-4.02f+i,y,3.11f),.142f);
                    if(i<6) fixtures.Rod(Soot,new Vector3(-4.71f,y,i-3),new Vector3(-4.71f,y,i-2.92f),.139f);
                }
            }
            for(int j=0;j<4;j++)
            {
                Vector3 p=new(-4.89f,3.06f,2.7f);
                for(int i=1;i<=16;i++)
                {
                    float t=i/16f;
                    Vector3 q=new(-4.89f+t*6,3.06f-(.49f+j*.096f)*Mathf.Sin(t*Mathf.PI),2.71f-j*.069f);
                    fixtures.Rod(Soot,p,q,.018f,6);p=q;
                }
            }
            B(0x753E34,0,.063f,-.47f,3.92f,.032f,2.04f);
            for(int i=0;i<7;i++) B(i%2==0?0xA87644:0x593C35,0,.082f+i*.001f,-.47f,3.8f-i*.124f,.008f,1.96f-i*.108f);
            for(int i=-4;i<=4;i++) for(int j=-1;j<=1;j++)
                B((i+j)%2==0?Rust:Timber,i*.33f,.099f,-.47f+j*.33f,.19f,.009f,.19f,45);
            for(int i=0;i<20;i++) B(i%3==0?Paper:Timber,Range(-3.5f,3.5f),.04f,Range(-3.12f,-1.54f),.16f,.006f,.21f,Range(-88,88));
            if(state.Has(Room.Wall)) for(int i=0;i<6;i++)
                B(Pipe,4.77f,.43f,i-2.5f,.34f,.84f,.91f);
        }
        private void LightFixture(float x,float y,float z)
        {
            Post(Soot,x,y-.24f,z,.51f,.034f);
            Post(Lamp,x,y-.14f,z,.19f,.112f);
            Post(Pipe,x,y+.054f,z,.083f,.21f);
            Post(Timber,x,y+.135f,z,.07f,.133f);
        }
        private void Workbench()
        {
            B(Timber,-2.92f,1.64f,3.23f,3.72f,1.87f,.15f);
            for(int j=0;j<9;j++) B(Plank,-2.92f,.86f+j*.189f,3.11f,3.69f,.17f,.09f);
            for(int i=0;i<13;i++)
            {
                float x=-4.48f+.254f*i;
                B(Soot,x,1.86f,3.01f,.056f,Range(.32f,.76f),.087f);
                B(i%3==0?Metal:Rust,x,2.09f,2.979f,.15f,.091f,.097f);
            }
            for(int i=0;i<4;i++) B(Timber,-2.92f,1.04f,2.33f+.207f*i,3.88f,.124f,.193f);
            for(int i=0;i<2;i++)
            {
                B(Metal,-4.31f+i*2.72f,.55f,2.64f,.82f,.99f,.81f);
                for(int j=0;j<4;j++)
                {
                    B(Teal,-4.31f+i*2.72f,.24f+j*.21f,2.22f,.76f,.187f,.051f);
                    B(Pipe,-4.31f+i*2.72f,.25f+j*.21f,2.16f,.29f,.047f,.056f);
                }
            }
            for(int j=0;j<10;j++) B(j%2==0?Metal:Paper,Range(-4.58f,-1.29f),1.12f+j*.006f,Range(2.36f,2.92f),.26f,.015f,.19f,Range(-32,48));
            B(Soot,-3,1.81f,2.51f,.07f,1.44f,.071f);
            LightFixture(-3,2.22f,2.46f);
            Post(Soot,-3,.07f,1.61f,.55f,.083f);Post(Timber,-3,.58f,1.61f,.115f,.32f);
            if(state.Has(Room.Workshop))
            {
                B(Teal,-1.79f,1.53f,2.65f,.56f,.87f,.58f);
                B(Metal,-1.79f,1.78f,2.28f,.33f,.24f,.5f);
                Post(Pipe,-1.8f,1.35f,2.14f,.42f,.041f);
            }
            if(state.Has(Room.Radio))
            {
                B(Metal,-4.21f,1.42f,2.6f,.86f,.58f,.49f);
                B(lit?Mint:Soot,-4.23f,1.48f,2.33f,.68f,.19f,.04f);
                Post(Soot,-4.51f,1.68f,2.61f,.73f,.012f);
            }
        }
        private void Bunks()
        {
            for(int k=0;k<(state.Has(Room.Bunks)?2:1);k++)
            {
                float x=3.91f-k*1.63f;
                B(Metal,x,.39f,.64f,1.39f,.17f,2.81f);
                B(Paper,x,.57f,.64f,1.35f,.24f,2.67f);
                B(0xD8CEAD,x,.77f,1.55f,1.06f,.22f,.64f,-4);
                for(int j=0;j<22;j++)
                    B(k==0?0xAC762D:Olive,x,.73f+Range(-.016f,.017f),-.63f+.083f*j,1.42f,.15f,.095f,0,Range(-2,2));
                B(k==0?0x8D5D29:Olive,x+.68f,.49f,.24f,.09f,.54f,1.8f);
                for(int j=-1;j<=1;j+=2)
                {
                    for(int h=-1;h<=1;h+=2) Post(Soot,x+.68f*j,.048f,.64f+1.4f*h,h==1?1.17f:.77f,.038f);
                    B(Soot,x,j==1?1.19f:.77f,.64f+1.4f*j,1.45f,.079f,.088f);
                }
            }
            B(Timber,3.84f,.57f,2.71f,1.63f,1.12f,.84f);
            for(int i=0;i<9;i++) B(i%2==0?Rust:Teal,3.09f+.078f*i,1.33f,2.78f,.064f,.39f,.32f);
            LightFixture(3.87f,1.5f,2.47f);
            B(Soot,2.13f,1.97f,3.27f,1.45f,1.11f,.12f);
            B(Paper,2.13f,1.97f,3.18f,1.22f,.92f,.11f);
            for(int i=0;i<17;i++) B(Olive,Range(1.7f,2.53f),Range(1.63f,2.3f),3.11f,.25f,.021f,.02f,0,Range(-60,55));
            if(state.Has(Room.Clinic))
            {
                B(Paper,2.59f,.51f,-2.22f,2.63f,.97f,.93f);
                B(Teal,2.59f,1.02f,-2.22f,2.41f,.09f,.81f);
                for(int i=0;i<6;i++) Post(Paper,1.61f+i*.14f,1.05f,-2.42f,.28f,.057f);
            }
        }
        private void Utilities()
        {
            for(int k=0;k<2;k++)
            {
                B(Metal,-.57f+k*.91f,1.35f,2.83f,.85f,2.62f,.81f);
                B(k==0?Teal:Olive,-.57f+k*.91f,1.35f,2.39f,.81f,2.49f,.05f);
                for(int j=0;j<6;j++) B(Soot,-.57f+k*.91f,2.34f-j*.071f,2.34f,.58f,.04f,.025f);
                B(Pipe,-.29f+k*.91f,1.31f,2.31f,.061f,.31f,.072f);
                B(lit?Mint:Paper,-.57f+k*.91f,1.82f,2.34f,.34f,.14f,.019f);
            }
            if(!state.Has(Room.Generator)) return;
            B(Soot,-2.73f,.16f,-2.16f,2.21f,.24f,1.23f);
            B(Rust,-2.73f,.62f,-2.16f,2.08f,.89f,1.16f);
            B(Metal,-2.73f,1.14f,-2.16f,1.96f,.34f,1.11f);
            for(int i=0;i<9;i++) B(Soot,-3.54f+.13f*i,.67f,-2.77f,.082f,.63f,.08f);
            B(state.running?Mint:Paper,-2.03f,.72f,-2.78f,.41f,.17f,.045f);
            Post(Soot,-3.42f,1.2f,-2.48f,.55f,.092f);
        }
        private void Pantry()
        {
            for(int i=0;i<5;i++)
            {
                B(Timber,-4.52f,.21f+i*.48f,0,.83f,.091f,3.83f);
                for(int j=0;j<12;j++)
                {
                    float z=-1.68f+j*.302f;
                    if(rng.Next(5)==0) continue;
                    int col=j%3==0?Teal:j%3==1?Rust:Olive;
                    float h=Range(.17f,.39f);
                    if(j%4==1) B(Plank,-4.47f,.26f+i*.48f+h*.5f,z,.45f,h,.27f);
                    else
                    {
                        Post(col,-4.4f,.26f+i*.48f,z,h,.119f);
                        Post(Paper,-4.4f,.32f+i*.48f,z,.061f,.122f);
                    }
                }
            }
            for(int j=-1;j<=1;j++) B(Soot,-4.1f,1.3f,1.93f*j,.063f,2.62f,.08f);
            LightFixture(-3.99f,1.92f,-1.45f);
            if(state.Has(Room.Lockers)) for(int j=0;j<3;j++)
                B(Olive,-4.42f,.34f+.61f*j,-2.51f,.89f,.58f,.93f);
        }
    }
}
