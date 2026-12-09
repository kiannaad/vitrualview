using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace WitchGarden.V2
{
    public class GardenVisitReview : MonoBehaviour
    {
        const string Folder="D:/大肥鱼/Media/参观组合收尾";
        readonly List<string> yes=new List<string>(),no=new List<string>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Bootstrap(){if(Environment.GetCommandLineArgs().Contains("-gardenVisitReview")&&!FindObjectOfType<GardenVisitReview>()){GardenWishStore.AcceptancePath=Folder+"/synthetic-wish.json";var r=new GameObject("Visit acceptance").AddComponent<GardenVisitReview>();DontDestroyOnLoad(r.gameObject);}}
        void Check(bool value,string name){(value?yes:no).Add(name);}
        IEnumerator Start()
        {
            yield return new WaitForSeconds(1);
            for(int a=0;a<4;a++)for(int b=0;b<4;b++)for(int c=0;c<4;c++)for(int d=0;d<4;d++)
            {
                int[] order={a,b,c,d};if(order.Distinct().Count()!=4)continue;
                var go=new GameObject("Order probe");var f=go.AddComponent<GardenVisitFlow>();f.AutoCompletion=false;
                for(int i=0;i<4;i++){f.Mark((GardenExperience)(1<<order[i]));f.Mark((GardenExperience)(1<<order[i]));Check(f.Count==i+1&&f.Ready==(i==3),"order_"+string.Join("",order.Select(n=>n.ToString()).ToArray())+"_step_"+i);}
                Destroy(go);
            }
            for(int last=0;last<4;last++)
            {
                if(last>0){yield return SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);yield return new WaitForSeconds(.8f);}
                var g=GardenGame.Instance;var p=g.Player;var f=g.Visit;f.AutoCompletion=false;p.InputEnabled=false;g.SetLocation(true);g.Companion.Interrupt();var mode=p.GetComponent<GardenInteractionMode>();
                var sequence=FindObjectOfType<GardenSakuraSequence>();sequence.Automatic=false;
                // Each experience is exercised last once, using its production entry point.
                var order=new List<int>();for(int i=0;i<4;i++)if(i!=last)order.Add(i);order.Add(last);
                foreach(int action in order)
                {
                    if(action==0)
                    {
                        var flower=FindObjectsOfType<MoonflowerInteraction>().First(x=>x.transform.position.x<0&&!g.FlowerVisuals.Contains(x.GetComponent<GardenVisual>()));
                        if(!g.HasCan)g.Can.Use(p);p.Teleport(flower.transform.position+new Vector3(0,.15f,1.3f),180);p.AimAt(flower.transform.position+Vector3.up*.2f);
                        var water=p.GetComponent<GardenWatering>();for(int k=0;k<9;k++)water.TickPour(.1f);water.StopPour();yield return new WaitForSeconds(3.2f);Check(f.Has(GardenExperience.Flowers)&&flower.Awakened,"production_flower_last_"+last);
                    }
                    else if(action==1)
                    {
                        var puzzle=FindObjectOfType<GardenMirrorPuzzle>();puzzle.Enter(0);for(int i=0;i<3;i++)puzzle.SetAngle(i,puzzle.Solution[i]);Check(f.Has(GardenExperience.Mirrors)&&puzzle.Aligned,"production_mirror_last_"+last);
                        yield return new WaitForSeconds(.8f);Check(!f.Presented,"no_ending_inside_mirror_"+last);mode.Exit();
                    }
                    else if(action==2)
                    {
                        var wish=FindObjectOfType<GardenWishTree>();wish.Open();Check(!f.Has(GardenExperience.Wishes),"wish_open_is_not_completion_"+last);mode.Exit();wish.Open();wish.SkipWish();Check(f.Has(GardenExperience.Wishes),"production_skip_wish_last_"+last);
                    }
                    else
                    {
                        var sky=FindObjectOfType<GardenSkyObservation>();sky.Enter();var direction=(sky.Targets[0].Point.position-p.View.transform.position).normalized;sky.ObserveDirection(direction,.5f);sky.ObserveDirection(direction,.6f);Check(f.Has(GardenExperience.Stars)&&g.SkyObserved,"production_sky_last_"+last);yield return new WaitForSeconds(.8f);Check(!f.Presented,"no_ending_inside_sky_"+last);mode.Exit();
                    }
                    if(f.Count<4)Check(!f.Ready&&!f.Presented,"incomplete_combination_last_"+last+"_action_"+action);
                }
                Check(f.Count==4&&f.Ready&&g.Completed&&!g.TreeAwake&&!sequence.Seen,"four_experiences_without_story_or_crystal_"+last);
                f.AutoCompletion=true;p.InputEnabled=true;g.Companion.Say("tour_hint",true);yield return new WaitForSeconds(.9f);Check(!f.Presented,"waits_for_existing_narration_"+last);g.Companion.Interrupt();p.SetPaused(true);yield return new WaitForSecondsRealtime(.8f);Check(!f.Presented,"waits_for_unpause_"+last);p.SetPaused(false);
                yield return new WaitForSeconds(1);Check(f.Presented&&mode.Current==GardenMode.Farewell&&g.Companion.CurrentLine=="visit_farewell","farewell_starts_after_safe_exit_"+last);Check(g.Companion.Voice.clip&&g.Companion.Voice.clip.length>1,"farewell_has_dafeiyu_audio_"+last);
                if(last==0)yield return new WaitForSecondsRealtime(9.5f);else mode.Exit();yield return null;
                Check(f.CompletionOpen&&p.Paused&&Cursor.visible&&Time.timeScale==0,"completion_card_pauses_with_cursor_"+last);
                if(last==0){ScreenCapture.CaptureScreenshot(Folder+"/completion.png");yield return new WaitForSecondsRealtime(.2f);}
                ButtonByName("继续漫游").onClick.Invoke();Check(!f.CompletionOpen&&!p.Paused&&!p.Busy&&Time.timeScale==1,"continue_button_restores_play_"+last);g.Companion.Interrupt();yield return new WaitForSeconds(1);Check(!f.CompletionOpen&&f.Presented,"completion_not_repeated_"+last);
                if(last==3)
                {
                    var flower=FindObjectsOfType<GardenVisual>().First(x=>x.TouchFlower&&x.transform.position.x<0);p.Teleport(flower.transform.position+Vector3.right*.4f,0);yield return new WaitForSeconds(.5f);Check(flower.ContactBend.x<-.08f,"flower_bends_away_in_world_space");p.Teleport(flower.transform.position+Vector3.left*.4f,0);yield return new WaitForSeconds(.5f);Check(flower.ContactBend.x>.08f,"flower_contact_reverses_direction");p.Teleport(flower.transform.position+Vector3.right*3,0);yield return new WaitForSeconds(1.6f);Check(flower.ContactBend.magnitude<.025f,"flower_relaxes_after_departure");Check(Shader.GetGlobalFloat("_GardenContactEnabled")>.5f,"grass_contact_global_enabled");p.Teleport(new Vector3(9,.3f,2),0);yield return null;p.Teleport(new Vector3(9.3f,.3f,2),0);yield return null;Check(p.GetComponent<GardenPlantContact>().TrailStrength>0,"grass_contact_leaves_soft_trail");
                    p.SetPaused(true);yield return null;ButtonByName("结束参观").onClick.Invoke();yield return new WaitForSecondsRealtime(.9f);Check(f.AtTitle&&p.Paused&&!p.InputEnabled&&Cursor.visible,"end_returns_to_title");Check(Shader.GetGlobalFloat("_GardenContactEnabled")==0,"title_disables_vegetation_contact");ScreenCapture.CaptureScreenshot(Folder+"/title.png");yield return new WaitForSecondsRealtime(.2f);
                    ButtonByName("开启新的参观").onClick.Invoke();yield return new WaitForSecondsRealtime(1);g=GardenGame.Instance;Check(g.Visit.Count==0&&!g.Completed&&!g.Visit.Presented&&!g.Visit.AtTitle&&g.Player.InputEnabled&&Time.timeScale==1,"title_new_visit_resets_progress_and_input");
                }
            }
            var result=new GardenInteractionReview.Result{pass=no.Count==0,passed=yes.ToArray(),failed=no.ToArray(),utc=DateTime.UtcNow.ToString("O")};File.WriteAllText(Folder+"/visit-review.json",JsonUtility.ToJson(result,true));Application.Quit(no.Count==0?0:1);
        }
        Button ButtonByName(string name){return Resources.FindObjectsOfTypeAll<Button>().First(x=>x.gameObject.name==name&&x.gameObject.activeInHierarchy);}
    }
}
