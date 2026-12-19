using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Blackout.EditorTools
{
    // Bake the fixed city into one mesh for each surface finish. Animated pieces stay separate.
    internal sealed class WardArt
    {
        public const string Art = "Assets/_Project/Data/Art/Materials/";
        private readonly Mesh cube;
        private readonly Dictionary<string, Material> palette = new();
        private readonly Dictionary<string,List<CombineInstance>> parts = new();
        private Transform block;
        public WardArt()
        {
            var primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube = primitive.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(primitive);
        }
        public Material Paint(string hex)
        {
            if (palette.TryGetValue(hex,out var mat)) return mat;
            bool glow = hex.StartsWith("+");
            string path = Art + (glow ? "Beacon" : "Ward") + hex.TrimStart('+') + ".mat";
            mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat)
            {
                mat = new Material(Shader.Find(glow ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit"));
                ColorUtility.TryParseHtmlString("#"+hex.TrimStart('+'),out var c);
                mat.color = c;
                if (!glow) mat.SetFloat("_Smoothness",.12f);
                mat.enableInstancing = true;
                AssetDatabase.CreateAsset(mat,path);
            }
            palette[hex] = mat;
            return mat;
        }

        public static Transform Group(string name,Transform parent = null)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent,false);
            return t;
        }
        public Transform Piece(Transform parent,string color,float x,float y,float z,float w,float h,float d,float yaw=0)
        {
            var t = Group("Detail",parent);
            t.localPosition = new Vector3(x,y,z);
            t.localScale = new Vector3(w,h,d);
            t.localRotation = Quaternion.Euler(0,yaw,0);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = cube;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Paint(color);
            return t;
        }
        private void Box(string c,float x,float y,float z,float w,float h,float d,float yaw=0,float tilt=0)
        {
            if (!parts.TryGetValue(c,out var list)) parts[c]=list=new List<CombineInstance>();
            list.Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(new Vector3(x,y,z),
                Quaternion.Euler(0,yaw,tilt),new Vector3(w,h,d))});
        }
        private void Obstacle(float x,float z,float w,float d)
        {
            var t = Group("Footprint",block);
            t.position = new Vector3(x,1,z);
            var nav = t.gameObject.AddComponent<NavMeshObstacle>();
            nav.shape = NavMeshObstacleShape.Box;
            nav.size = new Vector3(w,2,d);
            nav.carving = true;
            nav.carveOnlyStationary = false;
        }

        private const string Iron="26343B",Glass="15232D", Stone="777971", Trim="A99E89",
            Brick="914C39", Green="526341", White="D5CBB4", Yellow="E48C33", Glow="+FFB35B";
        private void Tower(float x,float z,int floors,int type)
        {
            float top = floors * 3.1f;
            string wall = type%3==0 ? Stone : type%3==1 ? "645B51" : "63717A";
            Box(wall,x,top/2,z,7,top,7);
            Obstacle(x,z,7.2f,7.2f);
            Box(Iron,x,top+.12f,z,7.35f,.32f,7.35f);
            Box(Stone,x+1,top+.64f,z+1,2,1,2.8f);
            Box(Iron,x+1,top+1.17f,z+1,1.7f,.16f,2.6f);
            Box(Iron,x-2,top+1.8f,z,.09f,3.6f,.09f);
            if (floors>3) Box("+FF5629",x-2,top+3.65f,z,.16f,.23f,.16f);
            for (int f=0;f<floors;f++)
            {
                float y = 1.6f+3.1f*f;
                Box(Trim,x,y+1.37f,z,7.26f,.18f,7.26f);
                for (int j=-1;j<=1;j++)
                {
                    float dx = j * 2.13f;
                    string c = Random.value<.046f ? Glow : Glass;
                    Box(c,x+dx,y,z-3.53f,1.41f,1.66f,.13f);
                    Box(Iron,x+dx,y,z-3.63f,.08f,1.7f,.08f);
                    Box(Glass,x-3.54f,y,z+dx,.12f,1.62f,1.4f);
                    Box(Trim,x-3.59f,y-.85f,z+dx,.29f,.14f,1.7f);
                    if (Random.value<.17f) Box("67513D",x+dx,y,z-3.7f,1.9f,.27f,.1f,0,23);
                }
                if (f%2==1) Box(Iron,x+1,y-.74f,z-3.95f,4,.25f,1.13f);
            }
            Box(Iron,x,1.14f,z-3.55f,1.7f,2.3f,.17f);
            Box(type%2==0?Brick:Green,x,2.8f,z-4.12f,6.6f,.31f,1.53f);
            for (int j=-3;j<=3;j++) Box(Trim,x+j,2.85f,z-4.13f,.25f,.32f,1.58f);
        }

        private void Tree(float x,float z)
        {
            Box("67513D",x,1.28f,z,.28f,2.5f,.31f);
            for(int i=0;i<6;i++)
                Box(i%2==0?Green:"75804C",x+Random.Range(-.83f,.83f),Random.Range(2f,3.5f),
                    z+Random.Range(-.8f,.8f),1.25f,1.41f,1.3f,Random.Range(0,90),Random.Range(8,38));
        }

        private void Vehicle(float x,float z,bool tram)
        {
            float length = tram ? 7.5f : 3.8f;
            Box(Iron,x,.42f,z,1.94f,.4f,length);
            Box(tram?Yellow:Brick,x,.83f,z,2,.61f,length);
            Box(Glass,x,1.39f,z,1.76f,tram ? 1.27f : .68f,length*.71f);
            Box(Stone,x,tram ? 2.13f : 1.77f,z,1.85f,.15f,length*.72f);
            for (int i=-1;i<=1;i+=2)
            {
                Box(White,x+.72f*i,.86f,z-length/2,.38f,.24f,.12f);
                for(int j=-1;j<=1;j+=2) Box(Glass,x+i,.43f,z+j*length*.33f,.27f,.78f,.77f);
                if (tram) for(int j=-2;j<=2;j++) Box(Yellow,x+i*.9f,1.52f,z+j,.1f,1.15f,.1f);
            }
            Obstacle(x,z,2.16f,length);
        }

        public GameObject BuildBlock()
        {
            Random.InitState(2049);
            block = Group("Relay Ward   /   Masonry and streets");
            Box("43494B",0,-.09f,0,82,.2f,82);
            for (int i=-3;i<=3;i++)
            {
                Box("30383D",i*16,.021f,0,5.6f,.02f,85);
                Box("30383D",0,.021f,i*16,85,.02f,5.6f);
                for(int j=-13;j<=13;j++)
                {
                    Box(Trim,i*16,.044f,j*3,.09f,.018f,1.56f);
                    Box(Trim,j*3,.044f,i*16,1.56f,.018f,.09f);
                }
            }
            for(int i=-2;i<=1;i++) for(int j=-2;j<=1;j++)
            {
                float x = i*16+8, z=j*16+8;
                Box(Stone,x,.06f,z,10.7f,.1f,10.7f);
                Box("585D5A",x,.12f,z,10.1f,.08f,10.1f);
                for(int k=-2;k<=2;k++)
                {
                    Box(White,x+k*.83f,.055f,z-11.53f,.45f,.04f,1.44f);
                    Box(Trim,x+5.14f,.14f,z+k*2.1f,.23f,.11f,1.96f);
                }
                if (i<0 && j<0) { Tree(x-3,z+2);continue; }
                if (i==0 && j<0) { Tree(x+3,z+3);continue; }
                if (i<0 && j==0) {Tower(x-1,z+3,2,2);Tree(x+3,z-2);continue;}
                Tower(x+1,z+2,Random.Range(2,6),j+3);
            }
            for(int i=-4;i<=5;i++)
            {
                Tower(i*8.25f,34,Random.Range(4,10),i+5);
                Tower(34,i*8.25f,Random.Range(3,9),i+5);
            }
            Tower(1,20,3,0);
            Box("D8D5C7",1,5.1f,16.23f,3,3,.16f);
            Box("A22F27",1,5.1f,16.1f,2.2f,.65f,.13f);
            Box("A22F27",1,5.1f,16.1f,.65f,2.2f,.13f);
            Vehicle(10.5f,1.6f,true);
            Vehicle(-1.7f,-9,false);
            Vehicle(1.6f,9,false);
            Vehicle(-13.9f,3,false);
            for(int i=0;i<12;i++)
            {
                float x=8+i%4*1.1f, z=-11+i/4*1.7f;
                Box(Iron,x,.86f,z,.82f,1.5f,.88f);
                Box(Stone,x,1.72f,z,.52f,.25f,.55f);
                Box(Yellow,x,1.93f,z,.15f,.27f,.15f);
            }
            Obstacle(9.6f,-9.3f,4.5f,4.6f);
            for(int i=-2;i<=2;i++)
            {
                Box(Iron,3.4f,2.85f,i*8,.17f,5.7f,.17f);
                Box(Iron,2.64f,5.65f,i*8,1.7f,.13f,.19f);
                Box(Stone,1.9f,5.49f,i*8,.81f,.22f,.38f);
                if(i==2) continue;
                for (int k=0;k<8;k++)
                {
                    float y=5.38f-.51f*Mathf.Sin(Mathf.PI*(k+.5f)/8);
                    Box(Iron,3.4f,y,i*8+k+.5f,.046f,.12f,1.07f);
                }
            }
            for(int i=0;i<430;i++)
            {
                float x = Random.Range(-19f,19f), z=Random.Range(-19f,19f);
                Box(i%5==0?Green:i%4==0?Trim:Iron,x,.17f,z,Random.Range(.1f,.53f),Random.Range(.04f,.19f),.22f,Random.Range(0,90));
            }
            for(int i=0;i<56;i++)
            {
                float x=Random.Range(-16f,16f),z=Random.Range(-16f,16f);
                for(int j=-2;j<=2;j++) Box(Green,x+j*.18f,.26f,z,.11f,Random.Range(.21f,.66f),.12f,2,j*18);
            }
            Box(Iron,-6,.18f,-4,6,.29f,6);
            Box("706654",-6,.35f,-4,5.7f,.1f,5.7f);
            Box(Stone,-6,1.57f,-1.15f,6,2.9f,.26f);
            Box(Stone,-3.12f,1.36f,-4,.27f,2.52f,6);
            Box(Brick,-6,2.98f,-1.14f,6,.28f,.34f);
            Box(Glass,-5.92f,1.62f,-1.32f,2.4f,1.21f,.18f);
            Box(Trim,-7.92f,.65f,-2.38f,1.15f,.5f,2.1f);
            Obstacle(-6,-4,6,6);
            Bake("Ward ");
            var prefab = PrefabUtility.SaveAsPrefabAsset(block.gameObject,"Assets/_Project/Prefabs/RelayWard.prefab");
            Object.DestroyImmediate(block.gameObject);
            return prefab;
        }

public void BuildWorks()
        {
            block = Group("Canal Works   /   Industrial Zone");
            Box("43494B",0,-.12f,0,80,.26f,80);
            for (int j=-3;j<=3;j++)
            {
                Box("30383D",j*12,.026f,0,5,.03f,70);
                Box("30383D",0,.026f,j*12,70,.03f,5);
                for (int i=-9;i<=9;i++)
                    Box(Yellow,i*3,.051f,j*12-2,1.53f,.02f,.14f);
            }
            for (int x=-12;x<=12;x+=12)
            {
                Box(Iron,x,2.4f,6,.26f,4.8f,.29f);
                Box(Trim,x,4.9f,6,2.73f,.28f,.9f);
            }
            // North casting sheds, punched windows and a gantry above the access lane.
            for(int i=-2;i<=2;i++)
            {
                float x=i*10,z=i==-1?10:17;
                Box(i%2==0?Brick:Stone,x,3.2f,z,8,6.4f,8);
                Obstacle(x,z,8.2f,8.2f);
                Box(Iron,x,6.52f,z,8.4f,.34f,8.4f);
                Box(Glass,x,1.95f,z-4.1f,4,3.9f,.16f);
                for(int j=-3;j<=3;j++)
                {
                    Box(Glass,x+j,5,z-4.1f,.81f,1.19f,.12f);
                    Box(Iron,x+j,6.83f,z,.21f,.29f,8);
                }
                for(int j=0;j<7;j++)
                    Box(j%2==0?Brick:White,x+2,7.62f+j*1.9f,z+1.9f,1.46f,1.9f,1.46f);
            }
            for (int j=0;j<12;j++)
            {
                Box(Iron,-13+j*2,.39f,-14,1.94f,.8f,2);
                Box(Stone,-13+j*2,.89f,-14,1.96f,.2f,2.2f);
                Box(Glass,-13+j*2,.11f,-18,2,.14f,5.8f);
                Box("63717A",-13+j*2,.23f,-17+j%3,1.4f,.06f,.26f);
            }
            Obstacle(-2,-17,26,8);
            for(int k=-1;k<=1;k+=2)
            {
                float x=k*15;
                for(int p=-1;p<=1;p+=2)
                {
                    Box(Iron,x+p*1.5f,2.15f,-6, .45f,4.3f,.45f);
                    Box(Brick,x+p*1.5f,2.15f,-6,.24f,5.2f,.31f,0,p*31);
                }
                for(int i=0;i<6;i++)
                    Box(i==1||i==4?Trim:Green,x,4.33f+i*.63f,-6,4.4f,.63f,4.5f);
                Box(Iron,x,8.17f,-6,4.75f,.22f,4.85f);
                Obstacle(x,-6,4.2f,4.2f);
                for(int i=0;i<4;i++)
                {
                    Box(Brick,x-k*1.63f,1.41f,-10-i*.6f,4,.31f,.42f);
                    Box(Iron,x-k*3.6f,.8f,-10-i*.6f,.32f,1.61f,.42f);
                }
            }
            for(int j=-1;j<=1;j+=2)
            {
                Box(Yellow,j*4.3f,3.47f,9,.57f,6.94f,.59f);
                for (int i=0;i<5;i++) Box(Iron,j*4.3f,.61f+i,9,.66f,.3f,.64f);
            }
            Box(Yellow,0,7,9,10.72f,.79f,.86f);
            Box(Iron,.5f,5.69f,9,.14f,2.91f,.15f);
            Box(Brick,.5f,4,9,1.12f,.56f,.77f);
            for(int i=0;i<5;i++) Box(i%2==0?Iron:Green,0,1.06f,10.67f+i*.38f,3.46f,2.12f,.36f);
            Obstacle(0,11.4f,3.5f,2.22f);
            Bake("Canal ");
        }

        private void Bake(string prefix)
        {
            foreach(var pair in parts)
            {
                var mesh = new Mesh {name=prefix+pair.Key,indexFormat=IndexFormat.UInt32};
                mesh.CombineMeshes(pair.Value.ToArray(),true,true);
                string path = Art+mesh.name.Replace("+","Lit")+".asset";
                var old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (old) { EditorUtility.CopySerialized(mesh,old); Object.DestroyImmediate(mesh); mesh=old; }
                else AssetDatabase.CreateAsset(mesh,path);
                var t = Group(mesh.name,block);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(pair.Key);
            }
        }
    }
}
