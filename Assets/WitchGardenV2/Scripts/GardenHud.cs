using UnityEngine;
using UnityEngine.UI;

namespace WitchGarden.V2
{
    public class GardenHud : MonoBehaviour
    {
        Font font;
        Canvas canvas;
        RectTransform root;
        Text objective,prompt,toast,progress,marker,region,help;
        Image reticle;
        GameObject pause,completion,titleScreen;
        GameObject dialogueCard;
        Text speech,titleLabel;
        Image fade;
        public float PortalFade;
        Color ink=new Color(.97f,.92f,.85f),gold=new Color(1,.8f,.42f),panel=new Color(.12f,.09f,.22f,.88f);
        void Start()
        {
            font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},24);
            canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=100;
            var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            gameObject.AddComponent<GraphicRaycaster>();root=transform as RectTransform;
            var header=Panel("Title card",root,new Vector2(-670,440),new Vector2(530,130),panel);
            titleLabel=Label("Garden title",header,new Vector2(0,25),new Vector2(475,45),"异境参观室",32,gold);
            Label("Garden subtitle",header,new Vector2(0,-23),new Vector2(475,38),"夜间参观 · 精灵随行导览",20,ink);
            var task=Panel("Objective card",root,new Vector2(0,425),new Vector2(650,88),panel);
            objective=Label("Objective",task,new Vector2(0,0),new Vector2(605,70),"",24,ink);objective.alignment=TextAnchor.MiddleCenter;
            var counts=Panel("Progress card",root,new Vector2(765,405),new Vector2(300,200),panel);
            progress=Label("Progress",counts,new Vector2(0,0),new Vector2(270,185),"参观印记  0 / 4",20,gold);progress.alignment=TextAnchor.MiddleCenter;
            var hint=Panel("Interaction card",root,new Vector2(0,-390),new Vector2(760,78),panel);
            prompt=Label("Interaction",hint,Vector2.zero,new Vector2(715,68),"",24,ink);prompt.alignment=TextAnchor.MiddleCenter;
            toast=Label("Story message",root,new Vector2(0,320),new Vector2(1200,68),"",22,gold);toast.alignment=TextAnchor.MiddleCenter;
            help=Label("Controls",root,new Vector2(0,-495),new Vector2(1600,45),"WASD 移动   鼠标环顾   左键挥手 / 持壶按住浇水   E 互动   G 精灵导览   Shift 快走   Esc 暂停   M 声音",17,new Color(.92f,.87f,.94f));help.alignment=TextAnchor.MiddleCenter;
            region=Label("Region",root,new Vector2(-740,-475),new Vector2(360,40),"",19,gold);
            marker=Label("Destination",root,Vector2.zero,new Vector2(430,70),"",20,gold);marker.alignment=TextAnchor.MiddleCenter;
            var aim=Panel("Crosshair",root,Vector2.zero,new Vector2(7,7),ink);reticle=aim.GetComponent<Image>();
            pause=CreateMenu("Pause", "稍作休息", "花园会在这里等你",false);
            completion=CreateMenu("Completion","此行星光，已入心间","照料花开 · 相映成光 · 心愿有寄 · 仰观星河\n四项体验已完成，愿下一程也有好风景。",true);
            titleScreen=CreateTitle();titleScreen.SetActive(false);
            pause.SetActive(false);completion.SetActive(false);
            var dialogue=Panel("Lumi speech",root,new Vector2(-310,-255),new Vector2(1080,155),new Color(.055f,.075f,.17f,.92f));dialogueCard=dialogue.gameObject;
            Label("Speaker",dialogue,new Vector2(-10,47),new Vector2(1015,38),"◇  露米 · 星露精灵",20,new Color(.48f,.9f,1));
            speech=Label("Spoken subtitle",dialogue,new Vector2(0,-18),new Vector2(1015,95),"",23,ink);speech.alignment=TextAnchor.MiddleLeft;
            dialogueCard.SetActive(false);
            var fadeRect=Panel("Portal fade",root,Vector2.zero,new Vector2(4000,2500),new Color(.015f,.02f,.06f,0));fade=fadeRect.GetComponent<Image>();fade.raycastTarget=false;
        }
        RectTransform Panel(string name,Transform parent,Vector2 position,Vector2 size,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);var rect=(RectTransform)go.transform;rect.sizeDelta=size;rect.anchoredPosition=position;go.GetComponent<Image>().color=color;return rect;
        }
        Text Label(string name,Transform parent,Vector2 position,Vector2 size,string text,int sizeFont,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);var rect=(RectTransform)go.transform;rect.sizeDelta=size;rect.anchoredPosition=position;
            var t=go.GetComponent<Text>();t.font=font;t.fontSize=sizeFont;t.color=color;t.text=text;t.alignment=TextAnchor.MiddleLeft;t.supportRichText=false;t.raycastTarget=false;return t;
        }
        GameObject CreateMenu(string name,string title,string subtitle,bool finish)
        {
            var overlay=Panel(name,root,Vector2.zero,new Vector2(4000,2500),new Color(.035f,.025f,.09f,.82f));
            var card=Panel("Menu card",overlay,Vector2.zero,new Vector2(760,690),panel);
            var h=Label("Title",card,new Vector2(0,255),new Vector2(700,80),title,38,gold);h.alignment=TextAnchor.MiddleCenter;
            var sub=Label("Subtitle",card,new Vector2(0,170),new Vector2(675,75),subtitle,21,ink);sub.alignment=TextAnchor.MiddleCenter;
            if(finish)
            {
                Button(card,new Vector2(0,25),"继续漫游",()=>GardenGame.Instance.Visit.ContinueRoaming());
                Button(card,new Vector2(0,-80),"结束参观",()=>GardenGame.Instance.Visit.EndVisit());
            }
            else
            {
                Button(card,new Vector2(0,45),"返回花园",()=>GardenGame.Instance.Player.SetPaused(false));
                Button(card,new Vector2(0,-50),"结束参观",()=>GardenGame.Instance.Visit.EndVisit());
                Button(card,new Vector2(0,-145),"重新开始",()=>GardenGame.Instance.Restart());
                Button(card,new Vector2(0,-240),"退出游戏",()=>GardenGame.Instance.Quit());
            }
            return overlay.gameObject;
        }
        GameObject CreateTitle()
        {
            var overlay=Panel("Visit title screen",root,Vector2.zero,new Vector2(4000,2500),new Color(.035f,.025f,.09f,1));
            var title=Label("Title",overlay,new Vector2(0,175),new Vector2(1000,100),"星露庭院",64,gold);title.alignment=TextAnchor.MiddleCenter;
            var subtitle=Label("Subtitle",overlay,new Vector2(0,70),new Vector2(1000,80),"花有所期，愿有所寄。\n谢谢你，来过这片星光。",26,ink);subtitle.alignment=TextAnchor.MiddleCenter;
            Button(overlay,new Vector2(0,-80),"开启新的参观",()=>GardenGame.Instance.Restart());
            Button(overlay,new Vector2(0,-185),"退出游戏",()=>GardenGame.Instance.Quit());return overlay.gameObject;
        }
        public void ShowTitle(){completion.SetActive(false);pause.SetActive(false);titleScreen.SetActive(true);}
        void Button(Transform parent,Vector2 position,string caption,UnityEngine.Events.UnityAction action)
        {
            var rect=Panel(caption,parent,position,new Vector2(440,70),new Color(.34f,.22f,.43f));var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=rect.GetComponent<Image>();button.onClick.AddListener(action);
            var text=Label("Caption",rect,Vector2.zero,new Vector2(420,65),caption,24,ink);text.alignment=TextAnchor.MiddleCenter;
        }
        void Update()
        {
            var g=GardenGame.Instance;if(!g||!g.Player||!objective)return;
            titleLabel.text=g.InGarden?"星露庭院":"异境参观室";
            objective.text=g.Objective;progress.text=g.InGarden?"参观印记  "+g.Progress+" / 4\n"+Stamp(g.Visit,GardenExperience.Flowers,"照料花开")+"  "+Stamp(g.Visit,GardenExperience.Mirrors,"光镜相映")+"\n"+Stamp(g.Visit,GardenExperience.Wishes,"心愿有寄")+"  "+Stamp(g.Visit,GardenExperience.Stars,"仰观星河"):"夜间参观\n精灵随行导览";
            var p=g.Player;prompt.text=g.Transitioning?"正在穿越异境之门……":p.Inspecting?"观星中 · E / 右键退出":p.Busy?"正在浇灌……":p.Target?"[ E ]  "+p.Target.Prompt:"自由参观 · 左键挥手 · E 互动 · G 听露米介绍";
            reticle.color=p.Target?gold:ink;reticle.rectTransform.sizeDelta=Vector2.one*(p.Target?10:6);
            toast.text=g.Toast;
            region.text=!g.InGarden?"00  现代参观接待室":p.transform.position.z<-12?"03  星海观景亭":p.transform.position.x>4?"02  星辉树庭":"01  月光温室";
            bool speaking=g.Companion&&!string.IsNullOrEmpty(g.Companion.Subtitle)&&!p.Paused;
            dialogueCard.SetActive(speaking);if(speaking)speech.text=g.Companion.Subtitle;
            fade.color=new Color(.015f,.02f,.06f,Mathf.Clamp01(PortalFade));
            pause.SetActive(p.Paused&&!completion.activeSelf&&!(g.Visit&&g.Visit.AtTitle));
            if(g.ObjectiveTarget && !p.Paused)
            {
                var point=p.View.WorldToScreenPoint(g.ObjectiveTarget.AimPoint+Vector3.up*.4f);
                float w=Screen.width,h=Screen.height;float scale=root.rect.width/w;
                if(point.z<0){point.x=w-point.x;point.y=h*.6f;}
                point.x=Mathf.Clamp(point.x,170,w-170);point.y=Mathf.Clamp(point.y,150,h-230);
                marker.rectTransform.anchoredPosition=new Vector2((point.x-w/2)*scale,(point.y-h/2)*scale);
                marker.text="◇  "+g.ObjectiveTarget.Title+"\n"+Vector3.Distance(p.transform.position,g.ObjectiveTarget.AimPoint).ToString("0")+" 米";
            }
            else marker.text="";
        }
        void LateUpdate()
        {
            var g=GardenGame.Instance;if(!g||!g.Player||!root)return;var mode=g.Player.GetComponent<GardenInteractionMode>();
            bool cinematic=mode&&(mode.Current==GardenMode.Sequence||mode.Current==GardenMode.Farewell);
            bool immersive=cinematic||(mode&&mode.Current==GardenMode.Sky);
            foreach(string name in new[]{"Title card","Objective card","Progress card","Destination","Region","Controls","Story message"}){var child=root.Find(name);if(child)child.gameObject.SetActive(!immersive&&!(g.Visit&&(g.Visit.AtTitle||g.Visit.Returning||g.Visit.CompletionOpen)));}
            reticle.gameObject.SetActive(!cinematic&&!(g.Visit&&(g.Visit.AtTitle||g.Visit.Returning||g.Visit.CompletionOpen)));
            var hint=root.Find("Interaction card");if(hint)hint.gameObject.SetActive(!(g.Visit&&(g.Visit.AtTitle||g.Visit.Returning||g.Visit.CompletionOpen)));
            if(mode&&mode.Current==GardenMode.Sky)prompt.text=FindObjectOfType<GardenSkyObservation>().Hint+" · E / 右键 / Esc 返回";
            if(mode&&mode.Current==GardenMode.Wish)prompt.text="写下此刻的心愿 · Esc 取消";
            if(mode&&mode.Current==GardenMode.Reading)prompt.text="阅读风中的心愿 · Esc 合上";
            if(cinematic)prompt.text=mode.Current==GardenMode.Farewell?"Esc 跳过告别 · 花有所期，愿有所寄":"Esc 跳过 · 一树月色，心有所寄";
            else if(mode&&mode.Current==GardenMode.Mirror){var puzzle=FindObjectOfType<GardenMirrorPuzzle>();prompt.text="光镜 "+(puzzle.Selected+1)+" · A / D 调整角度 · E / Esc 返回 · 汇聚 "+puzzle.HitCount+" / 3";}
        }
        string Stamp(GardenVisitFlow visit,GardenExperience experience,string label){return (visit&&visit.Has(experience)?"● ":"○ ")+label;}
        public void ShowCompletion(){completion.SetActive(true);GardenGame.Instance.Player.SetPaused(true);}
        public void HideCompletion(){completion.SetActive(false);GardenGame.Instance.Player.SetPaused(false);}
    }
}
