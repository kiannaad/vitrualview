Shader "Hidden/WitchGarden/Bloom" {
 Properties {_MainTex("Source",2D)="white"{} _BloomTex("Bloom",2D)="black"{} }
 SubShader {Cull Off ZWrite Off ZTest Always
 CGINCLUDE
 #include "UnityCG.cginc"
 sampler2D _MainTex,_BloomTex;float4 _MainTex_TexelSize;float2 _Direction;float _Strength;
 fixed4 threshold(v2f_img i):SV_Target {float3 c=tex2D(_MainTex,i.uv).rgb;return float4(max(c-.9,0),1);}
 fixed4 blur(v2f_img i):SV_Target {float2 d=_Direction*_MainTex_TexelSize.xy;float3 c=tex2D(_MainTex,i.uv).rgb*.227027;c+=tex2D(_MainTex,i.uv+d*1.384615).rgb*.316216;c+=tex2D(_MainTex,i.uv-d*1.384615).rgb*.316216;c+=tex2D(_MainTex,i.uv+d*3.230769).rgb*.07027;c+=tex2D(_MainTex,i.uv-d*3.230769).rgb*.07027;return float4(c,1);}
 fixed4 composite(v2f_img i):SV_Target {float3 c=tex2D(_MainTex,i.uv).rgb+tex2D(_BloomTex,i.uv).rgb*_Strength;float2 p=i.uv-.5;c*=1-dot(p,p)*.18;return float4(c,1);}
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
