Shader "WitchGarden/V2/NightSky" {
 Properties {_Zenith("Night blue",Color)=(.012,.018,.065,1) _Horizon("Violet horizon",Color)=(.08,.065,.18,1) _StarIntensity("Starlight",Float)=1.6}
 SubShader {
  Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"} Cull Off ZWrite Off
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   fixed4 _Zenith,_Horizon;float _StarIntensity;
   struct v2f{float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};
   v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.dir=v.vertex.xyz;return o;}
   float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
   float noise(float2 p){float2 c=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(c),hash(c+float2(1,0)),f.x),lerp(hash(c+float2(0,1)),hash(c+1),f.x),f.y);}
   float stars(float2 uv,float grid,float chance){float2 p=uv*grid;float2 cell=floor(p),f=frac(p);float seed=hash(cell);float2 center=float2(hash(cell+13.1),hash(cell+71.3));float d=length(f-center);float core=pow(saturate(1-d/.045),2);float glow=exp(-d*40)*.2;return step(chance,seed)*(core+glow)*(.7+.3*sin(_Time.y*1.8+seed*30));}
   fixed4 frag(v2f i):SV_Target {
    float3 d=normalize(i.dir);float2 uv=float2(atan2(d.z,d.x)/6.283185+.5,asin(d.y)/3.14159+.5);
    float3 color=lerp(_Horizon.rgb,_Zenith.rgb,pow(saturate(d.y),.45));color=lerp(color,float3(.018,.023,.055),saturate(-d.y*2));
    float band=exp(-pow(abs(dot(d,normalize(float3(.35,.65,.67))))/.16,2));float clouds=noise(uv*45)*.7+noise(uv*100)*.3;color+=band*(.18+clouds*.25)*float3(.065,.06,.16)*smoothstep(-.05,.2,d.y);
    float s=stars(uv,100,.88)+stars(uv+17,205,.955)*.6+stars(uv+33,55,.96)*1.2;color+=s*_StarIntensity*float3(.7,.83,1)*smoothstep(-.02,.15,d.y);
    float3 moon=normalize(float3(-.35,.53,.65));float a=dot(d,moon);float disc=smoothstep(.9975,.99785,a);float cut=smoothstep(.9974,.9978,dot(d,normalize(moon+float3(.035,.012,0))));
    color+=(disc*(1-cut)*1.65+pow(saturate(a),650)*.055)*float3(.9,.88,.7);
    return fixed4(color,1);
   }
   ENDCG
  }
 }
}
