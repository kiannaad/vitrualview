Shader "WitchGarden/V2/Portal" {
 Properties {_MainTex("Live destination",2D)="black"{} _Color("Gate glow",Color)=(.3,.65,1,1)}
 SubShader {Tags {"RenderType"="Opaque"} Cull Off
  Pass {
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;float4 _Color;
   fixed4 frag(v2f_img i):SV_Target {
    float2 uv=i.uv;float2 p=(uv-.5)*float2(1,1.5);float r=length(p);float edge=saturate(pow(abs(uv.x-.5)*2,8)+pow(abs(uv.y-.5)*2,12));
    float2 warp=uv+float2(sin(uv.y*18+_Time.y*.8),cos(uv.x*17-_Time.y*.7))*.004;
    float3 scene=tex2D(_MainTex,warp).rgb;
    float rune=pow(saturate(sin(atan2(p.y,p.x)*12+r*18-_Time.y)),12)*edge;
    return fixed4(scene*.83+_Color.rgb*(edge*.65+rune*.5+.035),1);
   }
   ENDCG
  }
 }
}
