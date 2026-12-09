using UnityEngine;

namespace WitchGarden.V1
{
    public class GardenSound : MonoBehaviour
    {
        public bool Muted;
        AudioSource music,fx,steps;
        AudioClip[] cues;
        void Awake()
        {
            music=gameObject.AddComponent<AudioSource>();music.loop=true;music.volume=.14f;
            fx=gameObject.AddComponent<AudioSource>();fx.volume=.4f;
            steps=gameObject.AddComponent<AudioSource>();steps.volume=.08f;
            cues=new AudioClip[6];
            for(int k=0;k<cues.Length;k++)cues[k]=CreateCue(k);
            music.clip=CreateMusic();music.Play();
        }
        public void ToggleMute(){Muted=!Muted;music.mute=fx.mute=steps.mute=Muted;if(GardenGame.Instance)GardenGame.Instance.Notify(Muted?"声音已关闭 · M 开启":"声音已开启 · M 关闭");}
        public void Cue(int kind){if(fx && !Muted)fx.PlayOneShot(cues[Mathf.Clamp(kind,0,cues.Length-1)]);}
        public void Step(){if(steps&&!Muted){steps.pitch=Random.Range(.87f,1.1f);steps.PlayOneShot(cues[5]);}}
        AudioClip CreateCue(int kind)
        {
            const int rate=24000;float length=kind==1?1.7f:kind==4?2.1f:kind==5?.15f:.75f;
            var data=new float[(int)(rate*length)];var rng=new System.Random(41+kind);
            for(int i=0;i<data.Length;i++)
            {
                float t=(float)i/rate;float sample;
                if(kind==1)sample=((float)rng.NextDouble()*2-1)*.12f*(.6f+.4f*Mathf.Sin(t*57))*Mathf.Sin(Mathf.PI*t/length);
                else if(kind==5)sample=((float)rng.NextDouble()*2-1)*Mathf.Exp(-t*28)*.24f;
                else
                {
                    int note=(int)(t/.16f);float f=(kind==2?523.25f:659.25f)*Mathf.Pow(2,(note%4)*3/12f);
                    float local=t% .16f;sample=(Mathf.Sin(2*Mathf.PI*f*t)+.25f*Mathf.Sin(2*Mathf.PI*f*2*t))*Mathf.Exp(-local*14)*Mathf.Min(1,t*90)*.16f*Mathf.Exp(-t/length);
                }
                data[i]=sample;
            }
            var clip=AudioClip.Create("Garden cue "+kind,data.Length,1,rate,false);clip.SetData(data,0);return clip;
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
