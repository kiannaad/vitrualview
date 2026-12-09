Shader "WitchGarden/V2/LumiWing" {
 Properties { _MainTex("Wing texture",2D)="white"{} _Color("Glow tint",Color)=(.85,.8,1,.9) }
 SubShader { Tags { "Queue"="Transparent" "RenderType"="Transparent" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;float4 _MainTex_ST;fixed4 _Color;
 struct v2f{float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;};
 v2f vert(appdata_base v){v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=TRANSFORM_TEX(v.texcoord,_MainTex);return o;}
 fixed4 frag(v2f i):SV_Target{fixed4 c=tex2D(_MainTex,i.uv);return fixed4(c.rgb*_Color.rgb*1.35,c.a*_Color.a);}
 ENDCG }
 }
}
