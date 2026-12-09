using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace WitchGarden.V1
{
    // Opt-in runtime acceptance scenario. Uses the production motor, colliders,
    // aim ray and interaction methods. It does not claim human keyboard testing.
    public class GardenSmoke : MonoBehaviour
    {
        public string ReportDirectory;
        public bool QuitOnFinish;
        public static bool Running;
        [Serializable]public class Check {public string name,detail;public bool pass;}
        [Serializable]public class Report {public bool pass;public string version="Garden V1",device,resolution,mode;public float seconds,averageFps;public Check[] checks;public string[] errors;}
        readonly List<Check> checks=new List<Check>();
        readonly List<string> errors=new List<string>();
        GardenGame g;GardenMotor p;
        float began,frames,frameSeconds;
        bool quit;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            if(Environment.GetCommandLineArgs().Contains("-gardenSmoke"))new GameObject("Garden runtime smoke").AddComponent<GardenSmoke>();
            else
            {
                string request=Path.GetFullPath(Path.Combine(Application.dataPath,"../AcceptanceRequest.txt"));
                if(File.Exists(request))
                {
                    string directory=File.ReadAllText(request).Trim();File.Move(request,request+".used-"+DateTime.UtcNow.Ticks);
                    var runner=new GameObject("Garden runtime smoke").AddComponent<GardenSmoke>();runner.ReportDirectory=directory;runner.QuitOnFinish=true;
                }
            }
        }
        IEnumerator Start()
        {
            DontDestroyOnLoad(gameObject);Running=true;began=Time.realtimeSinceStartup;
            var args=Environment.GetCommandLineArgs();quit=QuitOnFinish||args.Contains("-gardenSmoke");int i=Array.IndexOf(args,"-gardenReportDir");
            if(i>=0&&i+1<args.Length)ReportDirectory=args[i+1];
            if(string.IsNullOrEmpty(ReportDirectory))ReportDirectory=Path.Combine(Application.persistentDataPath,"Smoke");Directory.CreateDirectory(ReportDirectory);
            Application.logMessageReceived+=OnLog;
            yield return new WaitForSecondsRealtime(.6f);
            g=GardenGame.Instance;p=g?g.Player:null;
            CheckThat("game_player_camera",g&&p&&p.View&&p.GetComponent<CharacterController>(),"Production capsule and first-person camera");
            if(!p){Finish();yield break;}
            p.InputEnabled=false;p.SetPaused(false);if(!g.Sounds.Muted)g.Sounds.ToggleMute();
            CheckThat("square_hands",p.RightHand&&p.LeftHand&&p.RightHand.GetComponentsInChildren<MeshRenderer>().Length>=2,"Both block hands and sleeves");
            CheckThat("all_14_models_present",Enumerable.Range(1,14).All(n=>FindObjectsOfType<Transform>().Any(t=>t.name.StartsWith("WG_"+n.ToString("00")+"_"))),"Fourteen named core assets in scene");
            CheckThat("materials_no_error_shader",FindObjectsOfType<Renderer>().All(r=>r.sharedMaterials.All(m=>m&&m.shader&&m.shader.isSupported&&m.shader.name!="Hidden/InternalErrorShader")),"All active scene renderers");
            CheckThat("initial_progress",g.Progress==0&&!g.HasCan&&g.FirstGate.activeSelf&&g.SecondGate.activeSelf,"Fresh scene, two closed seals");
            yield return Capture("01_Start");
            // An independent gate collision check, then return to the start for the full route.
            p.Teleport(new Vector3(-4.8f,.3f,0),90);
            for(float t=0;t<1.2f;t+=Time.deltaTime){p.MoveWorld(Vector3.right*3,Time.deltaTime);yield return null;}
            CheckThat("closed_bridge_gate_blocks",p.transform.position.x< -3.95f,"x="+p.transform.position.x.ToString("F3"));
            p.Teleport(new Vector3(-9,.32f,4.75f),180);
            CheckThat("prerequisites_rejected",!g.Mirror.Use(p)&&!g.Crystal.Use(p)&&!g.Telescope.Use(p)&&g.Progress==0,"No out-of-order quest progress");
            yield return AimAndUse(g.Can,"pick_up_can");
            CheckThat("can_equipped",g.HasCan&&g.Progress==0,"Pickup is not a quest milestone");
            CheckThat("pickup_idempotent",!g.Can.Use(p)&&g.Progress==0,"Repeated pickup ignored");
            yield return Walk(new Vector3(-7.3f,0,3.45f),"walk_to_flowers");
            yield return AimAndUse(g.Flowers,"water_flowers");
            CheckThat("watering_stream_visible",GameObject.Find("Moonwater pouring stream")!=null,"Visible stream from held can to flower roots");
            yield return Capture("02a_Watering");
            yield return new WaitForSeconds(1.8f);
            CheckThat("flowers_awakened",g.Watered&&g.Progress==1&&!p.Busy,"Watering coroutine completed");
            CheckThat("flower_growth",g.FlowerVisuals.All(v=>v.Growth>.95f&&v.DesiredGlow>0),"Visible growth and emission target");
            g.Flowers.Use(p);CheckThat("watering_idempotent",g.Progress==1,"Replay VFX without duplicate progress");
            g.FlowerVisuals[0].Poke();yield return new WaitForSeconds(.15f);
            var b=new MaterialPropertyBlock();g.FlowerVisuals[0].Renderers[0].GetPropertyBlock(b);
            CheckThat("touch_spring_feedback",Mathf.Abs(b.GetFloat("_Touch"))>.03f,"Shader touch="+b.GetFloat("_Touch"));
            yield return Capture("02_Flowers");
            yield return Walk(new Vector3(-9,0,3.65f),"approach_greenhouse");
            yield return Walk(new Vector3(-9,0,2.4f),"greenhouse_entry_steps");
            yield return Walk(new Vector3(-9,0,1.05f),"reach_mirror_altar");
            var rotation=g.Mirror.MovingParts.Select(t=>t.localRotation).ToArray();
            for(int k=0;k<3;k++){yield return AimAndUse(g.Mirror,"align_mirror_"+(k+1));yield return new WaitForSeconds(.75f);}
            CheckThat("three_mirrors_aligned",g.MirrorTurns==3&&g.Progress==2&&!g.FirstGate.activeSelf,"First seal opens");
            CheckThat("independent_mirror_pivots",g.Mirror.MovingParts.Select((t,k)=>Quaternion.Angle(t.localRotation,rotation[k])>25).All(v=>v),"Three distinct moving mirror nodes");
            CheckThat("three_visible_light_paths",g.MirrorBeams.All(o=>o.activeSelf),"Three line-renderer beams");
            g.Mirror.Use(p);CheckThat("mirrors_idempotent",g.MirrorTurns==3&&g.Progress==2,"No fourth turn or duplicated milestone");
            yield return Capture("03_Mirrors");
            yield return Walk(new Vector3(-9,0,2.5f),"leave_altar");
            yield return Walk(new Vector3(-9,0,3.7f),"exit_greenhouse");
            yield return Walk(new Vector3(-6.6f,0,2.4f),"garden_side_path");
            yield return Walk(new Vector3(-4.8f,0,0),"approach_first_bridge");
            int respawns=p.Respawns;
            yield return Walk(new Vector3(4.9f,0,0),"cross_sagging_first_bridge",8);
            CheckThat("first_bridge_no_fall",p.Respawns==respawns&&p.transform.position.y>-.9f,"Actual CharacterController crossing");
            yield return Walk(new Vector3(5.4f,0,.6f),"approach_star_crystal");
            yield return AimAndUse(g.Crystal,"awaken_star_tree");yield return new WaitForSeconds(.4f);
            CheckThat("tree_awakened",g.TreeAwake&&g.Progress==3&&g.TreeEffects.activeSelf&&!g.SecondGate.activeSelf,"Tree particles and second bridge unlocked");
            g.Crystal.Use(p);CheckThat("tree_idempotent",g.Progress==3,"Repeat star burst does not add progress");
            yield return Capture("04_Tree");
            yield return Walk(new Vector3(6.3f,0,-2.5f),"walk_around_tree");
            yield return Walk(new Vector3(9,0,-4.5f),"approach_second_bridge");
            yield return Walk(new Vector3(9,0,-13.8f),"cross_sagging_second_bridge",8);
            CheckThat("second_bridge_no_fall",p.Respawns==respawns,"Both suspended paths remain grounded");
            yield return Walk(new Vector3(9.7f,0,-15.4f),"pavilion_approach");
            yield return Walk(new Vector3(9.7f,0,-16.7f),"pavilion_entry");
            yield return AimAndUse(g.Telescope,"use_telescope");yield return new WaitForSeconds(.8f);
            CheckThat("telescope_zoom",p.Inspecting&&p.View.fieldOfView<30&&g.Completed,"Production view FOV="+p.View.fieldOfView.ToString("F2"));
            Vector3 skyPoint=p.View.WorldToViewportPoint(new Vector3(9.3f,8.4f,-45.8f));
            CheckThat("constellation_in_scope",skyPoint.z>0&&skyPoint.x>0&&skyPoint.x<1&&skyPoint.y>0&&skyPoint.y<1,"Star field viewport="+skyPoint);
            CheckThat("scope_clear_of_roof",!Physics.Raycast(p.View.transform.position,p.View.transform.forward,15,~(1<<8),QueryTriggerInteraction.Ignore),"Telescope view is outside the pavilion roof");
            yield return Capture("05_Observatory");
            yield return new WaitForSecondsRealtime(3.1f);
            CheckThat("completion_pause",p.Paused&&Time.timeScale==0,"Completion UI pauses the experience");
            yield return Capture("06_Completed");
            g.Hud.HideCompletion();p.SetInspect(false);CheckThat("resume_from_completion",!p.Paused&&Time.timeScale==1,"Continue exploring");
            p.SetPaused(true);CheckThat("pause_cursor",Cursor.lockState==CursorLockMode.None&&Time.timeScale==0,"Pause releases cursor");p.SetPaused(false);
            p.Teleport(new Vector3(0,-8,30),0);p.MoveWorld(Vector3.zero,.016f);CheckThat("fall_recovery",p.Respawns==respawns+1&&p.transform.position.y>-.5f,"Off-island fall returns to checkpoint");
            // Load the actual scene again and verify the visit resets in the built player too.
            g.Restart();yield return null;yield return new WaitForSecondsRealtime(.8f);g=GardenGame.Instance;p=g.Player;p.InputEnabled=false;if(!g.Sounds.Muted)g.Sounds.ToggleMute();
            CheckThat("restart_resets_visit",g.Progress==0&&!g.HasCan&&!g.Completed&&g.FirstGate.activeSelf&&g.SecondGate.activeSelf,"Scene restart restores quest and gates");
            p.SetPaused(false);yield return Capture("07_Restarted");
            yield return new WaitForSecondsRealtime(1);
            Finish();
        }
        void Update(){if(Time.deltaTime>0&&Time.deltaTime<.2f){frames++;frameSeconds+=Time.deltaTime;}}
        void OnLog(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(message+"\n"+trace);}
        void CheckThat(string name,bool pass,string detail){checks.Add(new Check{name=name,pass=pass,detail=detail});Debug.Log("GARDEN_SMOKE "+(pass?"PASS ":"FAIL ")+name+" "+detail);}
        IEnumerator AimAndUse(GardenInteractable target,string name)
        {
            p.AimAt(target.AimPoint);yield return null;p.Probe();
            CheckThat(name+"_ray",p.Target==target,"hit="+(p.Target?p.Target.Action.ToString():"none")+" distance="+Vector3.Distance(p.View.transform.position,target.AimPoint).ToString("F2"));
            bool used=p.Target==target&&p.Target.Use(p);if(used)p.Gesture();CheckThat(name+"_action",used,"Production ray target action");yield return new WaitForSeconds(.15f);
        }
        IEnumerator Walk(Vector3 destination,string name,float timeout=6)
        {
            float start=Time.realtimeSinceStartup;float distance=99;
            while(Time.realtimeSinceStartup-start<timeout)
            {
                var direction=destination-p.transform.position;direction.y=0;distance=direction.magnitude;if(distance<.18f)break;
                p.AimAt(p.View.transform.position+direction.normalized*3);p.MoveWorld(direction.normalized*Mathf.Min(3.4f,distance*5),Time.deltaTime);yield return null;
            }
            CheckThat(name,distance<.2f,"distance="+distance.ToString("F3")+" at="+p.transform.position);
        }
        IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(ReportDirectory,name+".png"));yield return new WaitForSecondsRealtime(.15f);
        }
        void Finish()
        {
            var report=new Report{pass=checks.All(c=>c.pass)&&errors.Count==0,device=SystemInfo.graphicsDeviceName,resolution=Screen.width+"x"+Screen.height,mode=Application.isEditor?"Unity Play mode":"Windows standalone",seconds=Time.realtimeSinceStartup-began,averageFps=frameSeconds>0?frames/frameSeconds:0,checks=checks.ToArray(),errors=errors.ToArray()};
            File.WriteAllText(Path.Combine(ReportDirectory,"smoke-report.json"),JsonUtility.ToJson(report,true));
            Application.logMessageReceived-=OnLog;Running=false;Debug.Log("GARDEN_SMOKE_FINISHED "+report.pass);
            if(quit)Application.Quit(report.pass?0:2);else {p.InputEnabled=true;p.SetPaused(true);Destroy(gameObject);}
        }
    }
}
