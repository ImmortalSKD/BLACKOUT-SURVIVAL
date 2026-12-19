Shader "Blackout/WardInterior"
{
    Properties { _Power("Power",Float)=0 _Exterior("Street",Float)=0 _Day("Daylight",Float)=1 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Power, _Exterior, _Day;
            CBUFFER_END
            struct Input {float4 p:POSITION; float3 n:NORMAL; float4 c:COLOR;};
            struct Output {float4 p:SV_POSITION;float3 x:TEXCOORD0;float3 norm:TEXCOORD1;float4 col:TEXCOORD2;};
            Output vert(Input i)
            {
                Output o;
                o.p=TransformObjectToHClip(i.p.xyz);
                o.x=i.p.xyz;
                o.norm=i.n;
                o.col=i.c;
                return o;
            }
            float hash(float2 p)
            {
                float3 a=frac(p.xyx*float3(.1031,.103,.0973));
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }
            float noise(float2 p)
            {
                float2 f=frac(p),i=floor(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),
                    lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
            }
            float lamp(float3 x,float3 n,float3 l)
            {
                float3 d=l-x;
                return (.075+max(0,dot(n,normalize(d))))/(.29+dot(d,d));
            }
            half4 frag(Output i):SV_Target
            {
                float3 x=i.x,n=normalize(i.norm);
                float2 u=abs(n.y)>.59?x.xz:(abs(n.x)>.59?x.zy:x.xy);
                float grain=.37*noise(u*2.31)+.31*noise(u*10)+.18*noise(u*float2(6,78))+.14*hash(floor(u*240));
                float3 paint=i.col.rgb*i.col.rgb*(.35+grain*1.27);
                if(i.col.a<.1) return half4(i.col.rgb*1.25,1);
                if(_Exterior>.5)
                {
                    float v=saturate(dot(n,normalize(float3(.4,.86,-.4))));
                    return half4(paint*lerp(float3(.095,.155,.28),float3(.96,.88,.75),_Day)*(.43+v*.8),1);
                }
                float3 l=float3(.11,.17,.235)*(.75+.5*n.y);
                float w=lamp(x,n,float3(-3,2.22,2.46))*2.55+lamp(x,n,float3(3.78,1.54,2.36))*1.44;
                w+=lamp(x,n,float3(-3.96,1.91,-1.39))*.93;
                l+=float3(1,.52,.21)*w;
                float spill=lamp(x,n,float3(.5,3.06,-1.3));
                l+=float3(.56,.8,.95)*spill*(.78+_Power*6.3);
                l+=float3(.26,.71,.56)*_Power*lamp(x,n,float3(-.38,1.87,2.45));
                float3 rgb=paint*l;
                if(x.y<.12)
                {
                    float shade=smoothstep(-4.95,-3.1,x.x)*smoothstep(-3.45,-2.7,x.z)*
                        (1-smoothstep(2.43,3.48,x.z))*(1-smoothstep(3.65,4.95,x.x));
                    rgb*=.43+.57*shade;
                }
                return half4(rgb/(1+rgb*.33),1);
            }
            ENDHLSL
        }
    }
}
