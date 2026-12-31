Shader "Shop/Surface" {
Properties { _Spine ("Spine",Float) = 0
 _Color ("Color", Color) = (1,1,1,1) }
SubShader { Tags { "DisableBatching"="True" } Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct v2f { float4 pos:SV_POSITION; float3 n:TEXCOORD0; float3 p:TEXCOORD1; float3 local:TEXCOORD2; };
float4 _Color;
float _Spine;
v2f vert(appdata_base v){
 v2f o;
 o.local=float3(v.vertex.xy,v.normal.z);
 o.pos=UnityObjectToClipPos(v.vertex);
 o.n=UnityObjectToWorldNormal(v.normal);
 o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
 return o;
}
float4 frag(v2f i):SV_Target{
 float3 p=i.p;
 float light=saturate(dot(normalize(i.n),normalize(float3(-.5,.8,-.6))));
 float glow=saturate(1-length(float3(abs(p.x)-1.76,p.y-1.6,p.z-2.4))*.6);
 float3 lit=float3(.64,.64,.73)+light*float3(.52,.46,.39)+glow*float3(.6,.38,.15);
 float grain=sin(116*p.y+41*p.z+5*sin(3*p.x+6*p.z)+3*sin(22*p.y+8*p.x));
 float3 baseColor=_Color.rgb;
 if (_Spine>0 && i.local.z>.9){
   float2 q=i.local.xy;
   float v=fmod(_Spine,10);
   float bandWidth=floor(_Spine/10);
   float stripe=abs(abs(q.y)-.383);
   float tick=q.x*6.0+(v-1)*.5;
   if(stripe<.021 || (abs(q.y-.115)<.10 && abs(q.x)<v/12.0 && abs(frac(tick+.5)-.5)<.19)
      || (q.y<-.095 && q.y>-.18 && abs(q.x)<bandWidth*.085)) baseColor=float3(1,.79,.43);
   baseColor*=.72+.28*smoothstep(0,.17,.5-abs(q.x));
 }
 return float4(baseColor*lerp(float3(1,1,1),lit*(.98+.02*grain),_Color.a),1);
}
ENDCG
} }
}
