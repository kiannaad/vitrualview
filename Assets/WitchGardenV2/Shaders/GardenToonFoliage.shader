Shader "WitchGarden/V2/ToonFoliage" {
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
  _OutlineWidth("Ink width",Float)=0
  _WindStrength("Wind",Float)=.02
  _PlantHeight("Plant height",Float)=1
  _Hanging("Hanging",Float)=0
  _Touch("Contact spring",Float)=0
  _ContactBend("Sustained contact bend",Vector)=(0,0,0,0)
  _TouchDirection("Contact direction",Vector)=(1,0,.3,0)
  _VertexColorStrength("Paint variation",Range(0,1))=0
 }
 SubShader {
  Tags {"RenderType"="Opaque"} LOD 200
  UsePass "WitchGarden/V2/Toon/PAINT"
  UsePass "WitchGarden/V2/Toon/SHADOWCASTER"
 }
 FallBack "Diffuse"
}
