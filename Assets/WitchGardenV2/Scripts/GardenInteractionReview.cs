using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace WitchGarden.V2
{
    // Explicitly invoked by the Editor review bridge, never attached to the visitor scene.
    public class GardenInteractionReview : MonoBehaviour
    {
        public bool Full;
        bool standalone;
        const string Folder="D:/大肥鱼/Media/三岛交互重设计";
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            if(Environment.GetCommandLineArgs().Contains("-gardenInteractionReview")){var review=new GameObject("Interaction acceptance").AddComponent<GardenInteractionReview>();review.Full=true;review.standalone=true;}
            else if(Environment.GetCommandLineArgs().Contains("-gardenWishInputReview")){GardenWishStore.AcceptancePath=Folder+"/ui-wish.json";new GameObject("Wish UI acceptance").AddComponent<GardenWishInputReview>();}
        }
        [Serializable] public class Result {public bool pass;public string[] passed,failed;public string utc;}
        [Serializable] public class Cue {public string key;public float seconds;}
        [Serializable] public class Timeline {public Cue[] cues;public int frames;}
        readonly List<string> passed=new List<string>(),failed=new List<string>();
        void Check(string name,bool value){(value?passed:failed).Add(name);}
        IEnumerator Start()
        {
            yield return new WaitForSeconds(1);
            var g=GardenGame.Instance;var p=g.Player;p.InputEnabled=false;p.SetPaused(false);
            g.Can.Use(p);Check("can_pickup",g.HasCan&&g.Can.GetComponentsInChildren<Renderer>().All(r=>!r.enabled));
            g.Can.Use(p);Check("can_return",!g.HasCan&&g.Can.GetComponentsInChildren<Renderer>().All(r=>r.enabled));
            g.Can.Use(p);Check("can_pickup_again",g.HasCan);
            g.Companion.Say("intro",true);yield return null;
            var flowers=g.FlowerVisuals.Select(f=>f.GetComponent<MoonflowerInteraction>()).ToArray();
            var flower=flowers[0];
            p.Teleport(flower.transform.position+new Vector3(0,.2f,1.8f),180);p.AimAt(flower.transform.position+Vector3.up*.45f);
            var water=p.GetComponent<GardenWatering>();water.TickPour(.1f);
            Check("pour_interrupts_voice",!g.Companion.Speaking&&string.IsNullOrEmpty(g.Companion.Subtitle));
            Check("aim_hits_individual_flower",water.LastFlower!=null);
            var hit=water.LastFlower;if(hit)hit.ApplyWater(.9f);
            Check("first_flower_wakes",g.Watered&&hit&&hit.Awakened);
            Check("other_flowers_not_auto_completed",flowers.Any(f=>f!=hit&&!f.Awakened));
            yield return new WaitForSeconds(3.2f);
            water.StopPour();var other=flowers.First(f=>f!=hit);other.ApplyWater(.9f);
            Check("second_flower_wakes_after_progress",other.Awakened);
            int count=other.WaterHits;other.ApplyWater(.2f);Check("repeat_watering_responds",other.WaterHits>count);
            water.StopPour();Check("stop_stream",!water.Pouring);
            var mode=p.GetComponent<GardenInteractionMode>();Vector3 position=p.transform.position;Quaternion view=p.View.transform.localRotation;
            Check("mode_enter",mode.TryEnter(GardenMode.Sequence));Check("mode_rejects_overlap",!mode.TryEnter(GardenMode.Wish));
            p.View.transform.position+=Vector3.up*7;mode.Exit();mode.Exit();
            Check("mode_restores_view",Vector3.Distance(p.transform.position,position)<.01f&&Quaternion.Angle(view,p.View.transform.localRotation)<.01f&&!p.Busy);
            g.Can.Use(p);Check("can_return_after_watering",!g.HasCan);
            var puzzle=FindObjectOfType<GardenMirrorPuzzle>();Check("mirror_puzzle_present",puzzle);
            if(puzzle)
            {
                p.Teleport(new Vector3(-9,.2f,2.7f),180);
                for(int i=0;i<3;i++){p.AimAt(puzzle.Mirrors[i].position);p.Probe();var handle=p.Target?p.Target.GetComponent<GardenMirrorHandle>():null;Check("mirror_aim_selects_"+i,handle&&handle.Index==i);if(handle){p.Target.Use(p);Check("mirror_use_enters_"+i,puzzle.Selected==i);mode.Exit();}}
                int solutions=0;for(int a=0;a<3;a++)for(int b=0;b<3;b++)for(int c=0;c<3;c++){puzzle.SetAngle(0,a);puzzle.SetAngle(1,b);puzzle.SetAngle(2,c);if(puzzle.Aligned)solutions++;}
                Check("mirror_27_combinations_one_solution_actual_"+solutions,solutions==1);
                for(int n=0;n<3;n++)puzzle.SetAngle(n,puzzle.Solution[n]);Check("mirror_projection_on",puzzle.Pattern.gameObject.activeSelf&&puzzle.HitCount==3);
                p.Teleport(new Vector3(-9,.2f,2.7f),180);p.AimAt(puzzle.Receiver.position);yield return new WaitForSeconds(2.2f);Capture("mirror-aligned",p.View);
                puzzle.SetAngle(0,0);Check("mirror_can_be_unsolved_again",!puzzle.Aligned&&!puzzle.Pattern.gameObject.activeSelf&&puzzle.EverAligned&&g.MirrorsAligned);
                yield return null;Capture("mirror-unsolved",p.View);
                Check("mirror_mode_enter",puzzle.Enter(1));mode.Exit();Check("mirror_mode_exit",puzzle.Selected==-1&&!p.Busy);
            }
            string testStore="D:/大肥鱼/Media/三岛交互重设计/synthetic-wish.json";
            GardenWishStore.Save(new GardenWishStore.Wish{text="测试心愿：愿明日有光。",color=2},testStore);
            var reload=GardenWishStore.Load(testStore);Check("wish_unicode_disk_roundtrip",reload.text=="测试心愿：愿明日有光。"&&reload.color==2);
            Check("wish_limit_unicode",GardenWishStore.Limit(string.Concat(Enumerable.Repeat("花🌸",40))).Length==90);
            File.WriteAllText(testStore,"broken json");Check("wish_corruption_safe",GardenWishStore.Load(testStore).text=="");
            GardenWishStore.Save(new GardenWishStore.Wish{text="合成测试"},testStore);Check("wish_corrupt_original_preserved",Directory.GetFiles(Path.GetDirectoryName(testStore),"synthetic-wish.json.damaged-*").Length>0);
            var wishes=FindObjectOfType<GardenWishTree>();Check("wish_scene_present",wishes&&FindObjectsOfType<GardenWishTag>(true).Length>=7);
            if(wishes){Check("wish_window_open",wishes.Open());yield return null;Check("wish_input_exists",FindObjectsOfType<UnityEngine.UI.InputField>().Length==1);mode.Exit();yield return null;Check("wish_cancel_returns_control",!p.Busy&&FindObjectsOfType<UnityEngine.UI.InputField>().Length==0);}
            var sequence=FindObjectOfType<GardenSakuraSequence>();Check("five_sakura_shots",sequence&&sequence.Shots.Length==5&&sequence.Shots.Select(s=>s.From.position).Distinct().Count()==5);
            if(sequence)
            {
                Vector3 before=p.transform.position;Quaternion beforeLook=p.View.transform.localRotation;
                Check("sakura_sequence_starts",sequence.Play());yield return new WaitForSeconds(.8f);
                Check("sakura_player_hidden",!p.RightHand.GetComponentInChildren<Renderer>().enabled);
                mode.Exit();yield return null;Check("sakura_skip_restores_player",!sequence.Playing&&!p.Busy&&Vector3.Distance(before,p.transform.position)<.01f&&Quaternion.Angle(beforeLook,p.View.transform.localRotation)<.01f);
            }
            var sky=FindObjectOfType<GardenSkyObservation>();Check("four_sky_targets",sky&&sky.Targets.Length==4);
            if(sky)
            {
                Check("sky_enter",sky.Enter());var before=sky.FoundCount;
                Vector3 direction=(sky.Targets[0].Point.position-p.View.transform.position).normalized;
                sky.ObserveDirection(direction,.5f);Check("sky_requires_dwell",sky.ActiveTarget==-1);
                sky.ObserveDirection(direction,.6f);Check("sky_dwell_recognizes",sky.ActiveTarget==0);
                int spoken=g.Companion.SpokenCount;sky.ObserveDirection(Quaternion.AngleAxis(4,Vector3.up)*direction,.5f);Check("sky_hysteresis_no_replay",g.Companion.SpokenCount==spoken&&sky.ActiveTarget==0);
                sky.AimAt(sky.Targets[0].Point.position);yield return new WaitForSeconds(.3f);Capture("sky-0",p.View);
                for(int i=1;i<4;i++){direction=(sky.Targets[i].Point.position-p.View.transform.position).normalized;sky.ObserveDirection(direction,.6f);sky.ObserveDirection(direction,1.1f);Check("sky_target_"+i,sky.ActiveTarget==i);sky.AimAt(sky.Targets[i].Point.position);yield return new WaitForSeconds(.3f);Capture("sky-"+i,p.View);}
                Check("sky_four_discoveries",sky.FoundCount==4);mode.Exit();Check("sky_exit_restores",!sky.Observing&&!p.Inspecting&&!p.Busy&&!g.Companion.HoldPosition);
            }
            var fallback=Array.Find(g.Companion.Lines,l=>l.key=="tour_hint");var savedClip=fallback.clip;fallback.clip=null;
            Check("voice_missing_clip_subtitle_fallback",g.Companion.Say("tour_hint",true)&&g.Companion.Subtitle==fallback.text&&!g.Companion.Speaking);fallback.clip=savedClip;g.Companion.Interrupt();
            if(Full&&sequence)
            {
                Directory.CreateDirectory(Folder+"/StoryFrames");p.Teleport(new Vector3(3.8f,.25f,0),90);
                float began=Time.time;var cues=new List<Cue>();Action<string> cue=key=>cues.Add(new Cue{key=key,seconds=Time.time-began});sequence.ClipStarted+=cue;
                sequence.Play();int frame=0,last=-1;float next=Time.time,shotBegan=Time.time;bool shotCaptured=false;
                while(sequence.Playing)
                {
                    yield return new WaitForEndOfFrame();
                    if(Time.time>=next){next+=1f/12;Capture("StoryFrames/frame-"+(frame++).ToString("0000"),p.View);}
                    if(sequence.CurrentShot>=0&&sequence.CurrentShot!=last){last=sequence.CurrentShot;shotBegan=Time.time;shotCaptured=false;}
                    if(last>=0&&!shotCaptured&&Time.time-shotBegan>1.3f){shotCaptured=true;Capture("sakura-shot-"+last,p.View);}
                }
                Check("sakura_full_sequence_returns",!p.Busy&&sequence.Seen);
                Check("sakura_paper_wind_sound",g.Sounds.PaperWindCount>0&&g.Sounds.PaperWindClip);
                File.WriteAllText(Folder+"/story-frame-count.txt",frame.ToString());
                sequence.ClipStarted-=cue;File.WriteAllText(Folder+"/story-timeline.json",JsonUtility.ToJson(new Timeline{cues=cues.ToArray(),frames=frame},true));
                Directory.CreateDirectory(Folder+"/SkipFrames");int skipFrame=0;
                for(int shot=0;shot<5;shot++)
                {
                    sequence.Play(shot);for(int i=0;i<12;i++){yield return new WaitForSeconds(1f/12);yield return new WaitForEndOfFrame();Capture("SkipFrames/frame-"+(skipFrame++).ToString("0000"),p.View);}
                    mode.Exit();for(int i=0;i<5;i++){yield return new WaitForSeconds(1f/12);yield return new WaitForEndOfFrame();Capture("SkipFrames/frame-"+(skipFrame++).ToString("0000"),p.View);}
                    Check("sakura_skip_shot_"+shot,!sequence.Playing&&!p.Busy&&p.RightHand.GetComponentInChildren<Renderer>().enabled);
                }
                File.WriteAllText(Folder+"/skip-frame-count.txt",skipFrame.ToString());
            }
            var result=new Result{pass=failed.Count==0,passed=passed.ToArray(),failed=failed.ToArray(),utc=DateTime.UtcNow.ToString("O")};
            Directory.CreateDirectory(Folder);File.WriteAllText(Folder+(Full?"/full-review.json":"/slice1-review.json"),JsonUtility.ToJson(result,true));
            Debug.Log("INTERACTION_SLICE1 "+result.pass+" checks="+(passed.Count+failed.Count));
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#endif
            if(standalone)Application.Quit(result.pass?0:1);
        }
        void Capture(string name,Camera camera)
        {
            if(standalone&&(name.StartsWith("StoryFrames/")||name.StartsWith("SkipFrames/"))){var screen=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Folder+"/"+name+".png",screen.EncodeToPNG());Destroy(screen);return;}
            Directory.CreateDirectory(Folder);var rt=new RenderTexture(960,540,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);var old=camera.targetTexture;var active=RenderTexture.active;
            camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;var image=new Texture2D(960,540,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,960,540),0,0);image.Apply();File.WriteAllBytes(Folder+"/"+name+".png",image.EncodeToPNG());camera.targetTexture=old;RenderTexture.active=active;Destroy(image);rt.Release();Destroy(rt);
        }
    }
}
