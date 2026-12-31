Shader "Shop/BoundVolume" {
Properties { _MainTex ("Spine and boards",2D)="white" {} }
SubShader { Tags { "DisableBatching"="True" } Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;
struct Out {float4 pos:SV_POSITION; float3 local:TEXCOORD0; float3 face:TEXCOORD1; float shade:TEXCOORD2;};
Out vert(appdata_base v){
    Out o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.local=v.vertex.xyz;
    o.face=v.normal;
    float3 normal=UnityObjectToWorldNormal(v.normal);
    o.shade=.87+.15*normal.y+.065*normal.z;
    return o;
}
float4 frag(Out i):SV_Target{
    float3 p=i.local;
    float3 n=i.face;
    // The binding wraps the +Z edge. Its front board faces -X.
    float2 uv=float2((128+128-253*p.z)/384,.5+p.y*.994);
    if(n.z>.9)uv.x=(64-125*p.x)/384;
    else if(n.x>.9)uv=float2(.92,.94);
    else if(abs(n.x)<.9){
        if(abs(p.x)<.405 && p.z<.41){
            float pages=.93+.04*cos(p.x*134);
            return float4(float3(1,.894,.69)*i.shade*pages,1);
        }
        uv=float2(.92,.94);
    }
    return float4(tex2D(_MainTex,uv).rgb*i.shade,1);
}
ENDCG
} }
}
