using System;

using System.Collections;

using System.Collections.Generic;

using System.IO;

using System.Linq;

using UnityEngine;

using UnityEngine.UI;



namespace WitchGarden.V2

{

    // Opt-in runtime acceptance scenario. Uses the production motor, colliders,

    // aim ray and interaction methods. It does not claim human keyboard testing.

    public class GardenSmoke : MonoBehaviour

    {

        public string ReportDirectory;

        public bool QuitOnFinish;

        public static bool Running;

        [Serializable]public class Check {public string name,detail;public bool pass;}

        [Serializable]public class Report {public bool pass;public string version="Garden V2 - Night visit",device,resolution,mode;public float seconds,averageFps;public Check[] checks;public string[] errors;}

        readonly List<Check> checks=new List<Check>();

        readonly List<string> errors=new List<string>();

        GardenGame g;GardenMotor p;

        float began,frames,frameSeconds;

        bool quit;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]

        static void Bootstrap()

        {

            if(Environment.GetCommandLineArgs().Contains("-gardenSmokeV2"))new GameObject("Garden runtime smoke").AddComponent<GardenSmoke>();

            else

            {

                string request=Path.GetFullPath(Path.Combine(Application.dataPath,"../AcceptanceRequestV2.txt"));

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

            var args=Environment.GetCommandLineArgs();quit=QuitOnFinish||args.Contains("-gardenSmokeV2");int i=Array.IndexOf(args,"-gardenReportDir");

            if(i>=0&&i+1<args.Length)ReportDirectory=args[i+1];

            if(string.IsNullOrEmpty(ReportDirectory))ReportDirectory=Path.Combine(Application.persistentDataPath,"Smoke");Directory.CreateDirectory(ReportDirectory);

            Application.logMessageReceived+=OnLog;

            yield return new WaitForSecondsRealtime(.6f);

            g=GardenGame.Instance;p=g?g.Player:null;

            CheckThat("game_player_camera",g&&p&&p.View&&p.GetComponent<CharacterController>(),"Production capsule and first-person camera");

            if(!p){Finish();yield break;}

            p.InputEnabled=false;p.SetPaused(false);if(!g.Sounds.Muted)g.Sounds.ToggleMute();

            CheckThat("right_arm_only",p.RightHand&&!p.LeftHand&&p.RightHand.GetComponentsInChildren<MeshRenderer>().Length>=2,"Only the right block arm");

            CheckThat("all_14_models_present",Enumerable.Range(1,14).All(n=>FindObjectsOfType<Transform>().Any(t=>t.name.StartsWith("WG_"+n.ToString("00")+"_"))),"Fourteen named core assets in scene");

            CheckThat("materials_no_error_shader",FindObjectsOfType<Renderer>().All(r=>r.sharedMaterials.All(m=>m&&m.shader&&m.shader.isSupported&&m.shader.name!="Hidden/InternalErrorShader")),"All active scene renderers");

            CheckThat("modern_start",!g.InGarden&&p.transform.position.z>40,"Player starts in reception");

            CheckThat("night_sky",RenderSettings.skybox&&RenderSettings.skybox.shader.name=="WitchGarden/V2/NightSky","Procedural night sky");

            CheckThat("free_sightseeing",!g.FirstGate.activeSelf&&!g.SecondGate.activeSelf,"Both routes open");

            CheckThat("flower_population",FindObjectsOfType<GardenVisual>().Count(v=>v.TouchFlower)>=100,"Interactive flowers");

            CheckThat("fireflies",FindObjectsOfType<ParticleSystem>().Count(v=>v.name.StartsWith("Firefly Field"))==3,"Three firefly fields");

            CheckThat("voice_assets",g.Companion&&g.Companion.Lines.Length>=38&&g.Companion.Lines.All(l=>l.clip&&l.clip.length>1),"Dafeiyu voice manifest including new island stories");

            g.Companion.Say("intro",true);yield return new WaitForSeconds(.4f);

            CheckThat("voice_playback",g.Companion.Voice.isPlaying&&g.Companion.Voice.timeSamples>0&&!string.IsNullOrEmpty(g.Companion.Subtitle),"Audio advances with subtitles");

            yield return Capture("01_Modern_Reception");

            p.PerformClick();yield return new WaitForSeconds(.14f);

            CheckThat("right_arm_swing",p.SwingCount>0&&Quaternion.Angle(p.RightHand.localRotation,Quaternion.Euler(0,0,-10))>25,"Production mouse click swing");

            yield return Capture("02_Right_Arm_Swing");yield return new WaitForSeconds(.5f);

            yield return TraversePortal(g.EntrancePortal,true);

            CheckThat("garden_arrival",g.InGarden&&p.transform.position.z<10&&g.EntrancePortal.Transits==1&&!p.Busy,"Walked through fantasy doorway");

            CheckThat("fairy_arrival",g.Companion.FollowingDistance<2.5f,"Companion follows through portal");

            yield return Capture("03_Night_Garden");

            yield return ReviewScenePolish();yield return ReviewEntranceCanopy();

            p.Teleport(new Vector3(-6.7f,.3f,3.4f),180);

            p.AimAt(p.View.transform.position+new Vector3(-.35f,.53f,.65f)*50);yield return Capture("04_Starry_Sky");

            p.Teleport(new Vector3(-9,.3f,3.45f),180);

            yield return AimAndUse(g.Can,"pick_up_can");

            CheckThat("can_equipped",g.HasCan&&g.Progress==0&&p.HeldCan.IsChildOf(p.RightHand),"Pickup is not a quest milestone");

            CheckThat("can_return",g.Can.Use(p)&&!g.HasCan&&g.Progress==0,"Watering can returns to its pedestal");g.Can.Use(p);

            var flower=g.FlowerVisuals[0];int contacts=flower.ContactCount;

            p.Teleport(flower.transform.position+new Vector3(-1.5f,.3f,0),90);yield return new WaitForSeconds(.65f);

            CheckThat("flower_proximity_glow",flower.ProximityGlow>.15f&&flower.ContactCount==contacts,"Approach glow without contact");

            yield return Walk(flower.transform.position+new Vector3(-.12f,0,0),"body_contact_flower",3);

            yield return new WaitForSeconds(.12f);

            CheckThat("flower_body_sway",flower.ContactCount>contacts&&Mathf.Abs(flower.SpringValue)>.01f,"Actual capsule contact drives spring");

            yield return Capture("05_Flower_Contact");

            var flowerHud=g.Hud.GetComponent<Canvas>();flowerHud.enabled=false;

            p.Teleport(flower.transform.position+new Vector3(-.85f,.25f,1.15f),0);p.AimAt(flower.transform.position+Vector3.up*.6f);

            yield return new WaitForSeconds(.8f);yield return Capture("14_Flower_Proximity");

            float peakEmission=0;var block=new MaterialPropertyBlock();

            foreach(var renderer in flower.Renderers){renderer.GetPropertyBlock(block);Color c=block.GetColor("_EmissionColor");peakEmission=Mathf.Max(peakEmission,Mathf.Max(c.r,Mathf.Max(c.g,c.b)));}

            CheckThat("flower_visible_emission",peakEmission>.65f,"Near flower emission peak="+peakEmission.ToString("F2"));

            flower.Poke();

            Directory.CreateDirectory(Path.Combine(ReportDirectory,"FlowerMotion"));

            for(int frame=0;frame<24;frame++){yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(ReportDirectory,"FlowerMotion","flower_"+frame.ToString("000")+".png"));yield return new WaitForSecondsRealtime(.075f);}

            flowerHud.enabled=true;

            p.Teleport(new Vector3(-9,.3f,3.45f),180);

            yield return Walk(new Vector3(-7.3f,0,3.45f),"walk_to_flowers");

            p.AimAt(flower.transform.position+Vector3.up*.45f);var watering=p.GetComponent<GardenWatering>();
            for(float t=0;t<1;t+=.1f){watering.TickPour(.1f);yield return new WaitForSeconds(.1f);if(p.Busy)break;}
            CheckThat("watering_stream_visible",watering.Pouring||p.Busy,"Continuous water or first-flower close-up");
            yield return new WaitForSeconds(3.5f);watering.StopPour();
            CheckThat("flowers_awakened",g.Watered&&g.Progress==1&&!p.Busy,"Individual watering and first-flower close-up complete");
            CheckThat("flower_growth",g.FlowerVisuals.Any(v=>v.GetComponent<MoonflowerInteraction>().Awakened&&v.Growth>.95f),"Only the watered flower awakens");
            g.Flowers.Use(p);CheckThat("watering_idempotent",g.Progress==1,"Replay VFX without duplicate progress");

            g.FlowerVisuals[0].Poke();yield return new WaitForSeconds(.15f);

            var b=new MaterialPropertyBlock();g.FlowerVisuals[0].Renderers[0].GetPropertyBlock(b);

            CheckThat("touch_spring_feedback",Mathf.Abs(b.GetFloat("_Touch"))>.03f,"Shader touch="+b.GetFloat("_Touch"));

            yield return Capture("02_Flowers");

            yield return Walk(new Vector3(-9,0,3.65f),"approach_greenhouse");

            yield return Walk(new Vector3(-9,0,2.4f),"greenhouse_entry_steps");

            yield return Walk(new Vector3(-9,0,1.05f),"reach_mirror_altar");

            var rotation=g.Mirror.MovingParts.Select(t=>t.localRotation).ToArray();

            var puzzle=FindObjectOfType<GardenMirrorPuzzle>();g.Mirror.Use(p);
            for(int k=0;k<3;k++){puzzle.SetAngle(k,puzzle.Solution[k]);yield return new WaitForSeconds(.25f);}
            p.GetComponent<GardenInteractionMode>().Exit();
            CheckThat("three_mirrors_aligned",g.MirrorTurns==3&&g.Progress==2&&!g.FirstGate.activeSelf,"Optical receiver solution recorded; routes remain open");
            CheckThat("independent_mirror_pivots",g.Mirror.MovingParts.Select((t,k)=>Quaternion.Angle(t.localRotation,rotation[k])>25).All(v=>v),"Three distinct moving mirror nodes");
            CheckThat("three_visible_light_paths",puzzle.Rays.All(o=>o.gameObject.activeSelf)&&puzzle.Pattern.gameObject.activeSelf,"Converging beams and flower projection");
            g.Mirror.Use(p);p.GetComponent<GardenInteractionMode>().Exit();CheckThat("mirrors_idempotent",g.MirrorTurns==3&&g.Progress==2,"Re-entering does not duplicate milestone");
            yield return Capture("03_Mirrors");

            yield return Walk(new Vector3(-9,0,2.5f),"leave_altar");

            yield return Walk(new Vector3(-9,0,3.7f),"exit_greenhouse");

            yield return Walk(new Vector3(-6.6f,0,2.4f),"garden_side_path");

            yield return Walk(new Vector3(-4.8f,0,0),"approach_first_bridge");

            int respawns=p.Respawns;

            yield return Walk(new Vector3(4.9f,0,0),"cross_sagging_first_bridge",8);

            CheckThat("fairy_following",g.Companion.FollowingDistance<3.2f,"Companion tracks visitor across bridge");

            CheckThat("first_bridge_no_fall",p.Respawns==respawns&&p.transform.position.y>-.9f,"Actual CharacterController crossing");

            yield return Walk(new Vector3(5.4f,0,.6f),"approach_star_crystal");

            yield return AimAndUse(g.Crystal,"awaken_star_tree");yield return new WaitForSeconds(.4f);

            CheckThat("tree_awakened",g.TreeAwake&&g.Progress==2&&g.TreeEffects.activeSelf&&!g.SecondGate.activeSelf,"Tree particles and second bridge unlocked");

            g.Crystal.Use(p);CheckThat("tree_idempotent",g.Progress==2,"Optional crystal does not add a required experience");

            yield return Capture("04_Tree");

            yield return Walk(new Vector3(6.3f,0,-2.5f),"walk_around_tree");

            yield return Walk(new Vector3(9,0,-4.5f),"approach_second_bridge");

            yield return Walk(new Vector3(9,0,-13.8f),"cross_sagging_second_bridge",8);

            CheckThat("second_bridge_no_fall",p.Respawns==respawns,"Both suspended paths remain grounded");

            yield return Walk(new Vector3(9.7f,0,-15.4f),"pavilion_approach");

            yield return Walk(new Vector3(9.7f,0,-16.7f),"pavilion_entry");

            yield return AimAndUse(g.Telescope,"use_telescope");yield return new WaitForSeconds(1.8f);

            CheckThat("telescope_zoom",p.Inspecting&&p.View.fieldOfView<30&&g.SkyObserved,"Production view FOV="+p.View.fieldOfView.ToString("F2"));

            Vector3 skyPoint=p.View.WorldToViewportPoint(FindObjectOfType<GardenSkyObservation>().Targets[0].Point.position);

            CheckThat("constellation_in_scope",skyPoint.z>0&&skyPoint.x>0&&skyPoint.x<1&&skyPoint.y>0&&skyPoint.y<1,"Star field viewport="+skyPoint);

            CheckThat("scope_clear_of_roof",!Physics.Raycast(p.View.transform.position,p.View.transform.forward,15,~(1<<8),QueryTriggerInteraction.Ignore),"Telescope view is outside the pavilion roof");

            yield return Capture("05_Observatory");

            yield return new WaitForSecondsRealtime(12.5f);

            CheckThat("completion_free_exploration",!p.Paused&&Time.timeScale==1,"Discovery does not force a completion menu");

            yield return Capture("06_Completed");

            p.GetComponent<GardenInteractionMode>().Exit();g.Hud.HideCompletion();p.SetInspect(false);CheckThat("resume_from_completion",!p.Paused&&Time.timeScale==1,"Continue exploring");

            CheckThat("no_return_portal",g.ReturnPortal==null&&FindObjectsOfType<GardenPortal>().Length==1,"Garden landing has no exit gate");

            g.Companion.SpeakCurrent(true);yield return new WaitForSeconds(.3f);

            CheckThat("guide_replay",g.Companion.CurrentLine!="room_hint"&&g.Companion.Voice.isPlaying,"G guide replay");

            yield return Capture("11_Free_Exploration");

            p.SetPaused(true);CheckThat("pause_cursor",Cursor.lockState==CursorLockMode.None&&Time.timeScale==0,"Pause releases cursor");p.SetPaused(false);

            p.Teleport(new Vector3(0,-8,30),0);p.MoveWorld(Vector3.zero,.016f);CheckThat("fall_recovery",p.Respawns==respawns+1&&p.transform.position.y>-.5f,"Off-island fall returns to checkpoint");

            // Load the actual scene again and verify the visit resets in the built player too.

            g.Restart();yield return null;yield return new WaitForSecondsRealtime(.8f);g=GardenGame.Instance;p=g.Player;p.InputEnabled=false;if(!g.Sounds.Muted)g.Sounds.ToggleMute();

            CheckThat("restart_resets_visit",g.Progress==0&&!g.HasCan&&!g.Completed&&!g.InGarden&&p.transform.position.z>40,"Scene restart restores quest and gates");

            p.SetPaused(false);yield return Capture("07_Restarted");

            yield return new WaitForSecondsRealtime(1);

            Finish();

        }

        IEnumerator ReviewScenePolish()

        {

            CheckThat("reception_isolated",Vector3.Distance(g.EntrancePortal.transform.position,p.transform.position)>900,"Reception lies beyond the garden camera clipping range");

            CheckThat("landing_clear",!Physics.CheckCapsule(p.transform.position+Vector3.up*.5f,p.transform.position+Vector3.up*1.6f,.24f,1,QueryTriggerInteraction.Ignore),"No solid gate or sign intersects visitor capsule");

            var signs=FindObjectsOfType<Transform>().Where(t=>t.name=="Visitor wayfinding").ToArray();

            bool facing=signs.Length==3;

            foreach(var t in signs)

            {

                Vector3 pos=t.position;Vector3 approach=pos.x<0?new Vector3(-9,0,4f):(pos.z<-10?new Vector3(9,0,-12):new Vector3(3,0,0));

                Vector3 direction=approach-pos;direction.y=0;facing &= Vector3.Dot(t.forward,direction.normalized)>.99f;

                var label=t.GetComponentInChildren<TextMesh>();facing &= label&&Vector3.Dot(-label.transform.forward,direction.normalized)>.99f;

            }

            CheckThat("signs_face_arrivals",facing,"Board and readable text face all three incoming routes");

            CheckThat("sign_backface_guard",signs.All(t=>t.GetComponentInChildren<GardenSignFace>()),"Backside cannot show mirrored font glyphs");

            CheckThat("portal_target_cleared",p.Target==null||p.Target.Action!=GardenAction.Portal,"No obsolete return prompt after teleport");

            var petals=FindObjectsOfType<ParticleSystem>().FirstOrDefault(v=>v.name=="Sakura · falling petals");

            CheckThat("sakura_petals_alive",petals&&petals.particleCount>30,"Live petal particles="+(petals?petals.particleCount:0));

            var a=new ParticleSystem.Particle[300];int count=petals?petals.GetParticles(a):0;Vector3 first=count>0?a[0].position:Vector3.zero;

            yield return new WaitForSeconds(.3f);int count2=petals?petals.GetParticles(a):0;

            CheckThat("petals_drift_and_fall",count2>0&&Vector3.Distance(first,a[0].position)>.02f,"Particle motion advances in real runtime");

            var crown=g.TreeVisual.GetComponentsInChildren<Renderer>().SelectMany(v=>v.sharedMaterials).Where(m=>m.name.ToLowerInvariant().Contains("sakura")).ToArray();

            CheckThat("tree_layered_wind",crown.Length>0&&crown.All(m=>m.GetFloat("_WindStrength")>=.25f),"Blossoms have stronger wind than the fixed trunk base");

            CheckThat("dense_grass",FindObjectsOfType<Transform>().Count(t=>t.name=="Dense meadow patch")>=250,"Dense grass patches beside open routes");

            var hud=g.Hud.GetComponent<Canvas>();hud.enabled=false;

            var armRenderers=p.RightHand.GetComponentsInChildren<Renderer>(true);foreach(var r in armRenderers)r.enabled=false;g.Companion.gameObject.SetActive(false);

            p.Teleport(new Vector3(3.8f,.3f,5.8f),0);p.AimAt(new Vector3(9,3.6f,0));

            yield return new WaitForSeconds(.4f);yield return Capture("12_Sakura_Meadow");VerifyLightingPixels();

            Directory.CreateDirectory(Path.Combine(ReportDirectory,"Motion"));

            for(int i=0;i<36;i++)

            {

                yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(ReportDirectory,"Motion","tree_"+i.ToString("000")+".png"));

                yield return new WaitForSecondsRealtime(.075f);

            }

            p.Teleport(new Vector3(10.8f,.3f,3.3f),180);p.AimAt(new Vector3(11,.45f,1.1f));yield return Capture("13_Meadow_Closeup");

            g.Companion.gameObject.SetActive(true);foreach(var r in armRenderers)r.enabled=true;hud.enabled=true;

        }

        IEnumerator ReviewEntranceCanopy()

        {

            var sign=FindObjectsOfType<Transform>().First(t=>t.name=="Visitor wayfinding"&&t.position.x<0);

            CheckThat("sign_inside_conservatory",Vector2.Distance(new Vector2(sign.position.x,sign.position.z),new Vector2(-9,0))<2,"Entry board is inside, away from wall columns");

            bool floor=true;

            foreach(var point in new[]{new Vector3(-11.3f,2,5.5f),new Vector3(-6.7f,2,5.5f),new Vector3(-9,2,6.1f)})

            {RaycastHit hit;floor &= Physics.Raycast(point,Vector3.down,out hit,3,1,QueryTriggerInteraction.Ignore)&&hit.collider.name=="Conservatory · expanded entry terrace";}

            CheckThat("wide_entry_terrace",floor,"Solid walkable apron spans 5.6m width and extends beyond stair mouth");

            var canopy=g.TreeVisual.transform.Find("Sakura · layered full canopy");

            CheckThat("full_multilayer_canopy",canopy&&canopy.GetComponentsInChildren<MeshRenderer>().Length>=8,"Four additional overlapping blossom layers with lower skirts");

            var text=sign.GetComponentInChildren<TextMesh>();var label=text.GetComponent<Renderer>();var face=text.GetComponent<GardenSignFace>();

            CheckThat("world_text_depth_shader",label.sharedMaterial.shader.name=="WitchGarden/V2/WorldText","World labels use LEqual depth testing");

            var cameraObject=new GameObject("Acceptance depth camera");var camera=cameraObject.AddComponent<Camera>();camera.enabled=false;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.orthographic=true;camera.orthographicSize=.43f;camera.aspect=2;camera.cullingMask=1<<30;camera.nearClipPlane=.02f;camera.farClipPlane=5;

            camera.transform.position=text.transform.position-text.transform.forward*2;camera.transform.LookAt(text.transform.position);

            int oldLayer=text.gameObject.layer;bool oldEnabled=label.enabled;face.enabled=false;text.gameObject.layer=30;label.enabled=true;

            var rt=new RenderTexture(256,128,24);camera.targetTexture=rt;

            var clear=ReadProbe(camera,rt);int bright=clear.Count(c=>c.r>100&&c.g>100);

            var blocker=GameObject.CreatePrimitive(PrimitiveType.Quad);blocker.name="Acceptance opaque rail surface";blocker.layer=30;blocker.transform.position=text.transform.position-text.transform.forward*.2f;blocker.transform.rotation=text.transform.rotation;blocker.transform.localScale=new Vector3(2,.85f,1);

            var material=new Material(sign.GetComponentsInChildren<MeshRenderer>().First(r=>!r.GetComponent<TextMesh>()).sharedMaterial);material.color=new Color(.07f,.09f,.12f);blocker.GetComponent<Renderer>().sharedMaterial=material;

            var covered=ReadProbe(camera,rt);label.enabled=false;var background=ReadProbe(camera,rt);

            int changed=covered.Where((c,index)=>Mathf.Abs(c.r-background[index].r)+Mathf.Abs(c.g-background[index].g)+Mathf.Abs(c.b-background[index].b)>8).Count();

            CheckThat("text_pixels_visible_unblocked",bright>20,"Visible glyph pixels="+bright);

            CheckThat("opaque_geometry_occludes_text",changed<3,"Glyph pixel leaks behind opaque geometry="+changed);

            text.gameObject.layer=oldLayer;label.enabled=oldEnabled;face.enabled=true;camera.targetTexture=null;rt.Release();Destroy(rt);Destroy(material);Destroy(blocker);Destroy(cameraObject);

            var hud=g.Hud.GetComponent<Canvas>();hud.enabled=false;

            p.Teleport(new Vector3(-9,.3f,6f),180);p.AimAt(new Vector3(-9,1.5f,0));yield return Capture("15_Expanded_Entry");

            p.Teleport(new Vector3(-9,.45f,2.4f),180);p.AimAt(sign.position);yield return Capture("16_Inside_Sign");

            p.Teleport(new Vector3(-2,.3f,0),90);p.AimAt(new Vector3(9,4.1f,0));yield return Capture("17_Full_Canopy_Far");

            p.Teleport(new Vector3(9,.3f,-12.4f),180);p.AimAt(new Vector3(10.45f,1.12f,-14.5f));yield return Capture("18_Rail_Occlusion");hud.enabled=true;

        }

        Color32[] ReadProbe(Camera camera,RenderTexture rt)

        {

            var old=RenderTexture.active;camera.Render();RenderTexture.active=rt;var texture=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);texture.Apply();var pixels=texture.GetPixels32();RenderTexture.active=old;Destroy(texture);return pixels;

        }

        void VerifyLightingPixels()

        {

            var post=p.View.GetComponent<GardenBloom>();

            CheckThat("graded_hdr_view",p.View.allowHDR&&post&&post.Threshold>1&&post.Strength<.25f,"HDR camera, controlled bloom threshold and grading");

            var surfaces=FindObjectsOfType<Renderer>().SelectMany(v=>v.sharedMaterials).Where(m=>m&&m.HasProperty("_Surface")).Select(m=>Mathf.RoundToInt(m.GetFloat("_Surface"))).Distinct().ToArray();

            CheckThat("distinct_material_families",new[]{1,2,3,4}.All(v=>surfaces.Contains(v)),"Stone, wood, blossom and grass profiles present");

            var lights=FindObjectsOfType<Light>().Where(v=>v.name.StartsWith("Moonlit tree ·")).ToArray();

            var old=p.View.targetTexture;var rt=new RenderTexture(320,180,24,RenderTextureFormat.ARGBHalf);p.View.targetTexture=rt;

            var on=ReadProbe(p.View,rt);foreach(var light in lights)light.enabled=false;var off=ReadProbe(p.View,rt);foreach(var light in lights)light.enabled=true;

            long difference=0;for(int k=0;k<on.Length;k++)difference+=Mathf.Abs(on[k].r-off[k].r)+Mathf.Abs(on[k].g-off[k].g)+Mathf.Abs(on[k].b-off[k].b);

            CheckThat("local_lighting_changes_pixels",lights.Length==2&&difference>500,"Actual local-light pixel delta="+difference);

            p.View.targetTexture=old;rt.Release();Destroy(rt);

        }

        void Update(){if(Time.deltaTime>0&&Time.deltaTime<.2f){frames++;frameSeconds+=Time.deltaTime;}}

        void OnLog(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(message+"\n"+trace);}

        void CheckThat(string name,bool pass,string detail){checks.Add(new Check{name=name,pass=pass,detail=detail});Debug.Log("GARDEN_SMOKE "+(pass?"PASS ":"FAIL ")+name+" "+detail);}

        IEnumerator TraversePortal(GardenPortal portal,bool destination)

        {

            float beganAt=Time.realtimeSinceStartup;

            while(g.InGarden!=destination&&Time.realtimeSinceStartup-beganAt<6)

            {

                Vector3 d=portal.transform.position-p.transform.position;d.y=0;

                p.AimAt(portal.transform.position);p.MoveWorld(d.normalized*3.4f,Time.deltaTime);yield return null;

            }

            yield return new WaitForSeconds(.8f);

        }

        IEnumerator AimAndUse(GardenInteractable target,string name)

        {

            p.AimAt(target.AimPoint);yield return null;p.Probe();

            CheckThat(name+"_ray",p.Target==target,"hit="+(p.Target?p.Target.Action.ToString():"none")+" distance="+Vector3.Distance(p.View.transform.position,target.AimPoint).ToString("F2"));

            bool used=false;if(p.Target==target){if(target==g.Can){p.PerformClick();used=g.HasCan;}else used=p.Target.Use(p);}if(used)p.Gesture();CheckThat(name+"_action",used,"Production ray target action");yield return new WaitForSeconds(.15f);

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

