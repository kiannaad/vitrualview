Shader "Hidden/WitchGarden/V2/Bloom" {
 Properties {_MainTex("Source",2D)="white"{} _BloomTex("Bloom",2D)="black"{} }
 SubShader {Cull Off ZWrite Off ZTest Always
 CGINCLUDE
 #include "UnityCG.cginc"
 sampler2D _MainTex,_BloomTex;float4 _MainTex_TexelSize;float2 _Direction;float _Strength,_Threshold,_Exposure,_Saturation;
 fixed4 threshold(v2f_img i):SV_Target {float3 c=tex2D(_MainTex,i.uv).rgb;return float4(c*(max(max(c.r,c.g),c.b)>0?max(max(max(c.r,c.g),c.b)-_Threshold,0)/max(max(max(c.r,c.g),c.b),.001):0),1);}
 fixed4 blur(v2f_img i):SV_Target {float2 d=_Direction*_MainTex_TexelSize.xy;float3 c=tex2D(_MainTex,i.uv).rgb*.227027;c+=tex2D(_MainTex,i.uv+d*1.384615).rgb*.316216;c+=tex2D(_MainTex,i.uv-d*1.384615).rgb*.316216;c+=tex2D(_MainTex,i.uv+d*3.230769).rgb*.07027;c+=tex2D(_MainTex,i.uv-d*3.230769).rgb*.07027;return float4(c,1);}
 float4 composite(v2f_img i):SV_Target {
  float3 c=(tex2D(_MainTex,i.uv).rgb+tex2D(_BloomTex,i.uv).rgb*_Strength)*_Exposure;
  float peak=max(max(c.r,c.g),c.b);float shoulder=peak>.8?.8+.2*(1-exp(-(peak-.8)*2.5)):peak;c*=shoulder/max(peak,.0001);
  float luminance=dot(c,float3(.2126,.7152,.0722));c=lerp(luminance.xxx,c,_Saturation);
  c*=lerp(float3(.95,.98,1.045),float3(1.025,1.005,.985),smoothstep(.12,.75,luminance));
  float2 p=i.uv-.5;c*=1-dot(p,p)*.08;return float4(c,1);
 }
 ENDCG
 Pass {CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment threshold
 ENDCG}
 Pass {CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment blur
 ENDCG}
 Pass {CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment composite
 ENDCG}
 }
}
