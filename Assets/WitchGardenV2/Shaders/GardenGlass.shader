Shader "WitchGarden/V2/Glass" {
 Properties {_Color("Tint",Color)=(.5,.85,.9,.14) _Glow("Glow",Range(0,2))=.1}
 SubShader {
  Tags {"Queue"="Transparent" "RenderType"="Transparent"}
  Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   fixed4 _Color;float _Glow;
   struct app {float4 vertex:POSITION;float3 normal:NORMAL;};
   struct vary {float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float3 view:TEXCOORD1;};
   vary vert(app v){vary o;o.pos=UnityObjectToClipPos(v.vertex);float3 w=mul(unity_ObjectToWorld,v.vertex).xyz;o.normal=UnityObjectToWorldNormal(v.normal);o.view=_WorldSpaceCameraPos-w;return o;}
   fixed4 frag(vary i):SV_Target {float f=pow(1-abs(dot(normalize(i.normal),normalize(i.view))),3);return fixed4(_Color.rgb*(.65+f*.7)+_Glow*.1,saturate(_Color.a+f*.23));}
   ENDCG
  }
 }
}
