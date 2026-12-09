#ifndef WITCH_GARDEN_PLANT_BEND
#define WITCH_GARDEN_PLANT_BEND
float _GardenContactEnabled;
float4 _GardenContactPoints[4];
float3 GardenBendWorld(float3 w,float3 root,float plantHeight,float wind,float hanging,float touch,float3 direction,float3 contact)
{
    float h=saturate((w.y-root.y)/max(plantHeight,.15));h=lerp(h,1-h,hanging);h*=h;
    float gust=.72+.28*sin(_Time.y*.43+w.x*.09+w.z*.06);
    float3 bend=float3(sin(_Time.y*1.25+w.x*.23+w.z*.18),0,cos(_Time.y*.93+w.z*.21)*.65);
    bend+=float3(sin(_Time.y*3.1+w.x*2.3+w.y*3),0,cos(_Time.y*2.8+w.z*2.1))*.17;
    float3 offset=bend*wind*gust+touch*direction*.32+contact;
    // Short, rooted vegetation only: architecture, tree crowns and hanging vines stay unaffected.
    if(_GardenContactEnabled>.5&&wind>.001&&plantHeight<.85&&hanging<.5)
    {
        float strongest=0;float2 away=0;
        [unroll]for(int i=0;i<4;i++)
        {
            float2 d=w.xz-_GardenContactPoints[i].xz;float distance=length(d);
            float amount=(1-smoothstep(.18,.95,distance))*_GardenContactPoints[i].w*(1-smoothstep(.8,1.7,abs(root.y-_GardenContactPoints[i].y)));
            if(amount>strongest){strongest=amount;away=d/max(distance,.035);}
        }
        offset+=float3(away.x*.34,-.075,away.y*.34)*strongest;
    }
    return w+h*offset;
}
#endif
