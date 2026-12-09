using UnityEngine;

namespace WitchGarden.V2
{
    public class GardenSound : MonoBehaviour
    {
        public bool Muted;
        AudioSource music,fx,steps;
        AudioClip[] cues;
        AudioClip[][] footsteps;
        public AudioClip PreviewCue(int kind)=>cues[kind];
        public AudioClip PreviewStep(int surface,int variant)=>footsteps[surface][variant];
        float lastRustle=-10;
        AudioClip paperWind;
        public int PaperWindCount {get;private set;}
        public AudioClip PaperWindClip=>paperWind;
        public string LastSurface {get;private set;}
        public int LastCue {get;private set;}=-1;
        struct StoneFace { public Vector3 a,b,c; }
        readonly System.Collections.Generic.List<StoneFace> stones=new System.Collections.Generic.List<StoneFace>();
        void Awake()
        {
            music=gameObject.AddComponent<AudioSource>();music.loop=true;music.volume=.14f;
            fx=gameObject.AddComponent<AudioSource>();fx.volume=.4f;
            steps=gameObject.AddComponent<AudioSource>();steps.volume=.08f;
            cues=new AudioClip[11];
            for(int k=0;k<cues.Length;k++)cues[k]=CreateCue(k);
            footsteps=new AudioClip[3][];
            for(int surface=0;surface<3;surface++){footsteps[surface]=new AudioClip[4];for(int v=0;v<4;v++)footsteps[surface][v]=CreateStep(surface,v);}
            CacheStoneFaces();
            music.clip=CreateMusic();music.Play();
        }
        public void ToggleMute(){Muted=!Muted;music.mute=fx.mute=steps.mute=Muted;if(GardenGame.Instance)GardenGame.Instance.Notify(Muted?"声音已关闭 · M 开启":"声音已开启 · M 关闭");}
        void Update(){var g=GardenGame.Instance;bool talking=g&&g.Companion&&g.Companion.Speaking;if(music)music.volume=Mathf.Lerp(music.volume,talking?.075f:.14f,Time.unscaledDeltaTime*4);}
        public void PaperWind()
        {
            if(Muted)return;
            if(!paperWind){var data=new float[24000*3];var random=new System.Random(529);float low=0;for(int i=0;i<data.Length;i++){float t=i/24000f,n=(float)random.NextDouble()*2-1;low=Mathf.Lerp(low,n,.025f);float envelope=Mathf.Sin(Mathf.PI*t/3);data[i]=(low*.7f+(n-low)*.025f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*19)),8))*envelope;}paperWind=Clip("Wind through the wishing papers",data);}
            PaperWindCount++;fx.PlayOneShot(paperWind,.7f);
        }
        public void Cue(int kind)
        {
            if(!fx||Muted)return;
            if(kind==5){if(Time.unscaledTime-lastRustle<.18f)return;lastRustle=Time.unscaledTime;}
            LastCue=Mathf.Clamp(kind,0,cues.Length-1);fx.PlayOneShot(cues[LastCue],kind==5?.55f:.8f);
        }
        public string SurfaceAt(Vector3 feet)
        {
            if(Physics.Raycast(feet+Vector3.up*.35f,Vector3.down,out RaycastHit hit,1.1f,~((1<<8)|(1<<9)),QueryTriggerInteraction.Ignore))
            {
                string n=hit.collider.name.ToLowerInvariant();
                if(n.Contains("bridge walk"))return "Wood";
                if(n.Contains("floor")||n.Contains("terrace")||n.Contains("stair")||n.Contains("pavilion"))return "Stone";
                if(n.Contains("island surface")){
                    foreach(var f in stones){
                        if(f.a.y<hit.point.y-.12f||f.a.y>hit.point.y+.28f)continue;
                        float x=feet.x,z=feet.z;
                        float d1=(x-f.b.x)*(f.a.z-f.b.z)-(f.a.x-f.b.x)*(z-f.b.z);
                        float d2=(x-f.c.x)*(f.b.z-f.c.z)-(f.b.x-f.c.x)*(z-f.c.z);
                        float d3=(x-f.a.x)*(f.c.z-f.a.z)-(f.c.x-f.a.x)*(z-f.a.z);
                        if(!((d1<0||d2<0||d3<0)&&(d1>0||d2>0||d3>0)))return "Stone";
                    }
                }
            }
            return "Grass";
        }
        void CacheStoneFaces()
        {
            foreach(var filter in FindObjectsOfType<MeshFilter>()){
                var renderer=filter.GetComponent<Renderer>();var mesh=filter.sharedMesh;
                if(!renderer||!mesh||!mesh.isReadable)continue;
                var mats=renderer.sharedMaterials;var vertices=mesh.vertices;
                for(int sub=0;sub<Mathf.Min(mats.Length,mesh.subMeshCount);sub++){
                    if(!mats[sub])continue;string n=mats[sub].name.ToLowerInvariant();
                    if(!n.Contains("limestone")&&!n.Contains("ivory"))continue;
                    var indices=mesh.GetTriangles(sub);
                    for(int i=0;i<indices.Length;i+=3){
                        Vector3 a=filter.transform.TransformPoint(vertices[indices[i]]),b=filter.transform.TransformPoint(vertices[indices[i+1]]),c=filter.transform.TransformPoint(vertices[indices[i+2]]);
                        if(Mathf.Abs(Vector3.Cross(b-a,c-a).normalized.y)<.8f||Mathf.Max(a.y,Mathf.Max(b.y,c.y))>.6f)continue;
                        stones.Add(new StoneFace{a=a,b=b,c=c});
                    }
                }
            }
        }
        public void Step(Vector3 feet)
        {
            if(!steps||Muted)return;LastSurface=SurfaceAt(feet);
            int surface=LastSurface=="Stone"?1:LastSurface=="Wood"?2:0;
            steps.volume=surface==0?.23f:.3f;steps.pitch=Random.Range(.94f,1.06f);
            steps.PlayOneShot(footsteps[surface][Random.Range(0,4)],Random.Range(.88f,1f));
        }
        AudioClip Clip(string name,float[] data){var clip=AudioClip.Create(name,data.Length,1,24000,false);clip.SetData(data,0);return clip;}
        AudioClip CreateStep(int surface,int variant)
        {
            const int rate=24000;float length=surface==0?.25f:.22f;var data=new float[(int)(rate*length)];var rng=new System.Random(314+surface*17+variant);float low=0,prev=0;
            for(int i=0;i<data.Length;i++){
                float t=(float)i/rate,n=(float)rng.NextDouble()*2-1;low=Mathf.Lerp(low,n,.12f);float high=n-prev;prev=n;
                float impact=Mathf.Sin(2*Mathf.PI*(surface==2?145+variant*7:surface==1?210:90)*t)*Mathf.Exp(-t*(surface==2?28:55));
                float texture=surface==0?low*(.65f+.35f*Mathf.Sin(t*93))*Mathf.Exp(-t*14):high*Mathf.Exp(-t*65)*.22f;
                float ring=surface==2?Mathf.Sin(2*Mathf.PI*370*t)*Mathf.Exp(-t*36)*.13f:0;
                data[i]=(impact*(surface==0?.12f:.28f)+texture*(surface==0?.7f:.3f)+ring)*Mathf.Min(1,t*1300)*Mathf.Clamp01((length-t)*50);
            }
            return Clip(new[]{"Grass","Stone","Wood"}[surface]+" step "+variant,data);
        }
        AudioClip CreateCue(int kind)
        {
            const int rate=24000;float length=kind==1?1.7f:kind==4?2.2f:kind==5?.38f:kind==2?.48f:kind==3||kind==8?1.1f:.5f;
            var data=new float[(int)(rate*length)];var rng=new System.Random(41+kind);float low=0,previous=0;
            for(int i=0;i<data.Length;i++){
                float t=(float)i/rate,n=(float)rng.NextDouble()*2-1;low=Mathf.Lerp(low,n,.11f);float high=n-previous;previous=n;float sample=0;
                if(kind==5)sample=(low*.7f+high*.035f)*Mathf.Pow(Mathf.Sin(Mathf.PI*t/length),1.8f)*(.65f+.35f*Mathf.Sin(t*61))*.5f;
                else if(kind==1)sample=low*.23f*(.65f+.35f*Mathf.Sin(t*57))*Mathf.Sin(Mathf.PI*t/length);
                else if(kind==2)sample=low*.15f*Mathf.Sin(Mathf.PI*t/length)+Mathf.Sin(t*2*Mathf.PI*180)*Mathf.Exp(-t*30)*.055f;
                else if(kind==0||kind==6||kind==10){sample=(Mathf.Sin(t*2*Mathf.PI*(kind==6?720:330))*.12f+low*.12f)*Mathf.Exp(-t*38);}
                else {
                    // Soft overlapping notes: device bloom, tree awakening, portal and final completion have distinct phrases.
                    int[] notes=kind==4?new[]{0,4,7,12}:kind==8?new[]{0,7,12}:kind==9?new[]{0,7}:new[]{0,4,7};
                    float baseHz=kind==4?392:kind==8?261.63f:kind==9?196:329.63f;
                    for(int k=0;k<notes.Length;k++){float q=t-k*(kind==4?.24f:.13f);if(q<0)continue;float f=baseHz*Mathf.Pow(2,notes[k]/12f);sample+=(Mathf.Sin(2*Mathf.PI*f*q)+.12f*Mathf.Sin(2*Mathf.PI*f*2*q))*Mathf.Min(1,q*35)*Mathf.Exp(-q*4)*.105f;}
                    sample+=low*.025f*Mathf.Sin(Mathf.PI*t/length);
                }
                data[i]=sample*Mathf.Min(1,t*350)*Mathf.Clamp01((length-t)*12);
            }
            return Clip("Garden interaction "+kind,data);
        }
        AudioClip CreateMusic()
        {
            const int rate=24000,seconds=24;float[] data=new float[rate*seconds];float[] notes={220,261.6256f,329.6276f,293.6648f};
            for(int i=0;i<data.Length;i++)
            {
                float t=(float)i/rate;float value=0;
                for(int k=0;k<4;k++)value+=Mathf.Sin(2*Mathf.PI*notes[k]*t)*(.55f+.45f*Mathf.Sin(2*Mathf.PI*t/seconds+k))*.027f;
                float p=t%3;value+=Mathf.Sin(2*Mathf.PI*notes[((int)(t/3))%4]*2*t)*Mathf.Exp(-p*2)*.045f;
                value*=Mathf.Min(1,t/.4f)*Mathf.Min(1,(seconds-t)/.4f);data[i]=value;
            }
            var clip=AudioClip.Create("Stardew gentle ambient",data.Length,1,rate,false);clip.SetData(data,0);return clip;
        }
    }
}
