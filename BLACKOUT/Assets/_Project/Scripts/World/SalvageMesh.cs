using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Blackout.World
{
    // Bake the small fixtures into one mesh. Local space is also the lighting space.
    public sealed class SalvageMesh
    {
        private readonly List<Vector3> points = new();
        private readonly List<Vector3> normals = new();
        private readonly List<Color32> colors = new();
        private readonly List<int> triangles = new();

        private void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 n,int paint)
        {
            int j=points.Count;
            Color32 col=new Color32((byte)(paint>>16),(byte)(paint>>8),(byte)paint,(byte)(paint>0xffffff?0:255));
            points.Add(a); points.Add(b); points.Add(c); points.Add(d);
            for(int k=0;k<4;k++) { normals.Add(n); colors.Add(col); }
            triangles.Add(j); triangles.Add(j+1); triangles.Add(j+2);
            triangles.Add(j); triangles.Add(j+2); triangles.Add(j+3);
        }
        public void Box(int c,float x,float y,float z,float w,float h,float d,float yaw=0,float tilt=0)
        {
            var pos=new Vector3(x,y,z);
            var q=Quaternion.Euler(0,yaw,tilt);
            var u=q*Vector3.right*(w/2);
            var v=q*Vector3.up*(h/2);
            var a=q*Vector3.forward*(d/2);
            Face(pos,u,v,a,c); Face(pos,a,u,v,c); Face(pos,v,a,u,c);
        }
        private void Face(Vector3 pos,Vector3 u,Vector3 v,Vector3 a,int c)
        {
            Vector3 p=pos+a;
            Quad(p-u-v,p+u-v,p+u+v,p-u+v,a.normalized,c);
            p=pos-a;
            Quad(p-u-v,p-u+v,p+u+v,p+u-v,-a.normalized,c);
        }
        public void Rod(int c,Vector3 a,Vector3 b,float r,int count=10)
        {
            var dir=(b-a).normalized;
            var right=Vector3.Cross(dir,Mathf.Abs(dir.y)>.9f ? Vector3.right : Vector3.up).normalized;
            var up=Vector3.Cross(dir,right);
            Vector3 last=right*r;
            for(int i=1;i<=count;i++)
            {
                float angle=Mathf.PI*2*i/count;
                var next=(right*Mathf.Cos(angle)+up*Mathf.Sin(angle))*r;
                Quad(a+last,a+next,b+next,b+last,(last+next).normalized,c);
                Quad(a,a+next,a+last,a,-dir,c);
                Quad(b,b+last,b+next,b,dir,c);
                last=next;
            }
        }
        public Mesh Finish()
        {
            var mesh=new Mesh {name="Salvaged fixtures"};
            if (points.Count>65534) mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(points);mesh.SetColors(colors);mesh.SetNormals(normals);
            mesh.SetTriangles(triangles,0);
            mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
