Shader "WitchGarden/V2/Toon" {
 Properties {
  _Surface("Surface family",Float)=0
  _Softness("Paint transition",Float)=.10
  _Translucency("Petal backlight",Float)=0
  _Roughness("Roughness",Range(0,1))=.7
  _Variation("Surface variation",Float)=.05
  _Color("Paint color",Color)=(.6,.65,.8,1)
  _ShadeColor("Cool painted shadow",Color)=(.22,.25,.48,1)
  _EmissionColor("Magic glow",Color)=(0,0,0,1)
  _RimColor("Moon rim",Color)=(.25,.4,.7,1)
  _Metallic("Sharp highlight",Range(0,1))=0
  _OutlineColor("Ink",Color)=(.035,.025,.09,1)
  _OutlineWidth("Ink width",Range(0,.02))=.002
  _WindStrength("Wind",Float)=0
  _PlantHeight("Plant height",Float)=1
  _Hanging("Hanging",Float)=0
  _Touch("Contact spring",Float)=0
  _ContactBend("Sustained contact bend",Vector)=(0,0,0,0)
  _TouchDirection("Contact direction",Vector)=(1,0,.3,0)
  _VertexColorStrength("Paint variation",Range(0,1))=0
 }
 SubShader {
  Tags {"RenderType"="Opaque"} LOD 250
  Pass {
   Name "Ink" Cull Front Offset 1,1
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   float _OutlineWidth;fixed4 _OutlineColor;
   float4 vert(appdata_base v):SV_POSITION {UNITY_SETUP_INSTANCE_ID(v);float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;float3 n=UnityObjectToWorldNormal(v.normal);return mul(UNITY_MATRIX_VP,float4(p+n*_OutlineWidth,1));}
   fixed4 frag():SV_Target{clip(_OutlineWidth-.00001);return _OutlineColor;}
   ENDCG
  }
  Pass {
   Name "PAINT" Tags {"LightMode"="ForwardBase"} Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #pragma multi_compile_fwdbase
   #pragma multi_compile_fog
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   #include "Lighting.cginc"
   #include "AutoLight.cginc"
   #include "GardenPlantBend.cginc"
   fixed4 _Color,_ShadeColor,_EmissionColor,_RimColor;float _Metallic,_WindStrength,_PlantHeight,_Hanging,_Touch,_VertexColorStrength;float _Surface,_Softness,_Translucency,_Roughness,_Variation;float4 _TouchDirection,_ContactBend;
   struct v2f {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 normal:TEXCOORD1;UNITY_FOG_COORDS(2) SHADOW_COORDS(3) fixed4 color:COLOR;float3 localLight:TEXCOORD4;};
   v2f vert(appdata_full v) {
    UNITY_SETUP_INSTANCE_ID(v);v2f o;float3 w=mul(unity_ObjectToWorld,v.vertex).xyz;
    float3 root=mul(unity_ObjectToWorld,float4(0,0,0,1)).xyz;
    w=GardenBendWorld(w,root,_PlantHeight,_WindStrength,_Hanging,_Touch,_TouchDirection.xyz,_ContactBend.xyz);
    v.vertex=mul(unity_WorldToObject,float4(w,1));
    o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.normal=UnityObjectToWorldNormal(v.normal);o.color=v.color;
    o.localLight=0;
    #ifdef VERTEXLIGHT_ON
    o.localLight=Shade4PointLights(unity_4LightPosX0,unity_4LightPosY0,unity_4LightPosZ0,unity_LightColor[0].rgb,unity_LightColor[1].rgb,unity_LightColor[2].rgb,unity_LightColor[3].rgb,unity_4LightAtten0,o.world,normalize(o.normal));
    #endif
    UNITY_TRANSFER_FOG(o,o.pos);TRANSFER_SHADOW(o);return o;
   }
   float hash(float3 p){p=frac(p*.1031);p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);}
   float noise(float3 p){float3 a=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(lerp(hash(a),hash(a+float3(1,0,0)),f.x),lerp(hash(a+float3(0,1,0)),hash(a+float3(1,1,0)),f.x),f.y),lerp(lerp(hash(a+float3(0,0,1)),hash(a+float3(1,0,1)),f.x),lerp(hash(a+float3(0,1,1)),hash(a+1),f.x),f.y),f.z);}
   float4 frag(v2f i,fixed facing:VFACE):SV_Target {
    float3 n=normalize(i.normal)*(facing>=0?1:-1);float3 l=normalize(_WorldSpaceLightPos0.xyz);float3 v=normalize(_WorldSpaceCameraPos-i.world);
    UNITY_LIGHT_ATTENUATION(atten,i,i.world);
    float light=dot(n,l)*.5+.5;float soft=max(_Softness,.025);
    float band=.18+smoothstep(.36-soft,.36+soft,light)*.43+smoothstep(.76-soft,.76+soft,light)*.39;
    float3 paint=_Color.rgb*lerp(float3(1,1,1),i.color.rgb,_VertexColorStrength);
    float variation=noise(i.world*2.2)-.5;
    if(_Surface>1.5&&_Surface<2.5)variation=(sin((i.world.x*.8+i.world.z*.7)*20+noise(i.world*2)*4)*.35+noise(i.world*.7)-.5);
    paint*=1+variation*_Variation;
    float3 ambient=max(ShadeSH9(float4(n,1)),float3(.075,.085,.12));
    float3 color=paint*(_ShadeColor.rgb*.26+_LightColor0.rgb*band*atten*.85+ambient*.75+i.localLight*.9);
    float back=pow(saturate(dot(-n,l)),1.6)*_Translucency;
    color+=paint*_LightColor0.rgb*back*.38*atten;
    float rim=pow(1-saturate(dot(n,v)),3);color+=_RimColor.rgb*rim*lerp(.11,.035,step(3.5,_Surface));
    float spec=pow(saturate(dot(n,normalize(l+v))),lerp(72,8,_Roughness));
    color+=spec*_Metallic*_LightColor0.rgb*.45*atten;
    color+=_EmissionColor.rgb;
    UNITY_APPLY_FOG(i.fogCoord,color);return float4(color,1);
   }
   ENDCG
  }
  Pass {
   Name "SHADOWCASTER" Tags {"LightMode"="ShadowCaster"} ZWrite On Cull Off
   CGPROGRAM
   #pragma vertex shadowVert
   #pragma fragment shadowFrag
   #pragma multi_compile_shadowcaster
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   #include "GardenPlantBend.cginc"
   float _PlantHeight,_WindStrength,_Hanging,_Touch;float4 _TouchDirection,_ContactBend;
   struct shadowOutput {V2F_SHADOW_CASTER;};
   shadowOutput shadowVert(appdata_base v){UNITY_SETUP_INSTANCE_ID(v);shadowOutput o;float3 root=mul(unity_ObjectToWorld,float4(0,0,0,1)).xyz;float3 w=GardenBendWorld(mul(unity_ObjectToWorld,v.vertex).xyz,root,_PlantHeight,_WindStrength,_Hanging,_Touch,_TouchDirection.xyz,_ContactBend.xyz);v.vertex=mul(unity_WorldToObject,float4(w,1));TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 shadowFrag(shadowOutput i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
 FallBack "Diffuse"
}
