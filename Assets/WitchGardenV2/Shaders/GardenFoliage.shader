Shader "WitchGarden/V2/Foliage" {
 Properties {
  _Color("Color",Color)=(.5,.5,.8,1)
  _EmissionColor("Emission",Color)=(0,0,0,1)
  _Glossiness("Smoothness",Range(0,1))=.3
  _WindStrength("Wind",Float)=.018
  _PlantHeight("Height",Float)=1
  _Hanging("Hanging",Float)=0
  _Touch("Touch response",Float)=0
 }
 SubShader {
  Tags {"RenderType"="Opaque"} LOD 200 Cull Off
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows vertex:vert addshadow
  #pragma target 3.0
  #pragma multi_compile_instancing
  fixed4 _Color,_EmissionColor;
  half _Glossiness; float _WindStrength,_PlantHeight,_Hanging,_Touch;
  struct Input {float3 worldPos; float facing:VFACE;};
  void vert(inout appdata_full v) {
   float3 wp=mul(unity_ObjectToWorld,v.vertex).xyz;
   float h=saturate(v.vertex.y/max(_PlantHeight,.1)); h=lerp(h,1-h,_Hanging);h*=h;
   float wave=sin(_Time.y*1.7+wp.x*.7+wp.z*.45);
   v.vertex.x+=h*(wave*_WindStrength+_Touch*.055);
   v.vertex.z+=h*(cos(_Time.y*1.3+wp.z)*_WindStrength*.5+_Touch*.018);
  }
  void surf(Input IN,inout SurfaceOutputStandard o) {
   o.Albedo=_Color.rgb;o.Smoothness=_Glossiness;o.Metallic=0;
   o.Normal=float3(0,0,IN.facing>=0?1:-1);
   o.Emission=_EmissionColor.rgb;
  }
  ENDCG
 }
 FallBack "Diffuse"
}
