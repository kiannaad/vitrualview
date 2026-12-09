Shader "WitchGarden/V2/DuskSky" {
 Properties {_Top("Zenith",Color)=(.21,.2,.43,1) _Horizon("Horizon",Color)=(.91,.65,.65,1) _Bottom("Below",Color)=(.57,.44,.65,1)}
 SubShader {
  Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"} Cull Off ZWrite Off
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   fixed4 _Top,_Horizon,_Bottom;
   struct v2f {float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};
   v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.dir=v.vertex.xyz;return o;}
   fixed4 frag(v2f i):SV_Target {float3 d=normalize(i.dir);float h=d.y;float3 c=lerp(_Horizon.rgb,_Top.rgb,pow(saturate(h),.65));c=lerp(c,_Bottom.rgb,saturate(-h*2));float sun=pow(saturate(dot(d,normalize(float3(-.5,.17,.6)))),150);c+=sun*float3(1,.68,.3)*.6;float stars=pow(saturate(sin(d.x*351.1+d.z*721.3)*sin(d.z*951.7+d.y*613.2)),80)*smoothstep(.15,.6,h);return fixed4(c+stars*.18,1);}
   ENDCG
  }
 }
}
