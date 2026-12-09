using UnityEngine;
using UnityEngine.UI;

namespace WitchGarden.V1
{
    public class GardenHud : MonoBehaviour
    {
        Font font;
        Canvas canvas;
        RectTransform root;
        Text objective,prompt,toast,progress,marker,region,help;
        Image reticle;
        GameObject pause,completion;
        Color ink=new Color(.97f,.92f,.85f),gold=new Color(1,.8f,.42f),panel=new Color(.12f,.09f,.22f,.88f);
        void Start()
        {
            font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},24);
            canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=100;
            var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            gameObject.AddComponent<GraphicRaycaster>();root=transform as RectTransform;
            var header=Panel("Title card",root,new Vector2(-670,440),new Vector2(530,130),panel);
            Label("Garden title",header,new Vector2(0,25),new Vector2(475,45),"星露庭院",32,gold);
            Label("Garden subtitle",header,new Vector2(0,-23),new Vector2(475,38),"见习魔女的初次来访",20,ink);
            var task=Panel("Objective card",root,new Vector2(0,425),new Vector2(650,88),panel);
            objective=Label("Objective",task,new Vector2(0,0),new Vector2(605,70),"",24,ink);objective.alignment=TextAnchor.MiddleCenter;
            var counts=Panel("Progress card",root,new Vector2(770,440),new Vector2(280,130),panel);
            progress=Label("Progress",counts,new Vector2(0,0),new Vector2(245,95),"星露印记  0 / 3",23,gold);progress.alignment=TextAnchor.MiddleCenter;
            var hint=Panel("Interaction card",root,new Vector2(0,-390),new Vector2(760,78),panel);
            prompt=Label("Interaction",hint,Vector2.zero,new Vector2(715,68),"",24,ink);prompt.alignment=TextAnchor.MiddleCenter;
            toast=Label("Story message",root,new Vector2(0,-295),new Vector2(1000,78),"",23,gold);toast.alignment=TextAnchor.MiddleCenter;
            help=Label("Controls",root,new Vector2(0,-495),new Vector2(1500,45),"WASD 移动   鼠标环顾   E 交互   Shift 快走   Esc 暂停   M 声音",18,new Color(.92f,.87f,.94f));help.alignment=TextAnchor.MiddleCenter;
            region=Label("Region",root,new Vector2(-740,-475),new Vector2(360,40),"",19,gold);
            marker=Label("Destination",root,Vector2.zero,new Vector2(430,70),"",20,gold);marker.alignment=TextAnchor.MiddleCenter;
            var aim=Panel("Crosshair",root,Vector2.zero,new Vector2(7,7),ink);reticle=aim.GetComponent<Image>();
            pause=CreateMenu("Pause", "稍作休息", "花园会在这里等你",false);
            completion=CreateMenu("Completion","星露庭院已苏醒","月光花、日光镜与星辉树都记住了这次来访。",true);
            pause.SetActive(false);completion.SetActive(false);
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
            var card=Panel("Menu card",overlay,Vector2.zero,new Vector2(760,590),panel);
            var h=Label("Title",card,new Vector2(0,205),new Vector2(700,80),title,38,gold);h.alignment=TextAnchor.MiddleCenter;
            var sub=Label("Subtitle",card,new Vector2(0,130),new Vector2(675,75),subtitle,21,ink);sub.alignment=TextAnchor.MiddleCenter;
            Button(card,new Vector2(0,30),finish?"继续漫游":"返回花园",()=>{completion.SetActive(false);GardenGame.Instance.Player.SetInspect(false);GardenGame.Instance.Player.SetPaused(false);});
            Button(card,new Vector2(0,-65),"重新开始",()=>GardenGame.Instance.Restart());
            Button(card,new Vector2(0,-160),"退出",()=>GardenGame.Instance.Quit());
            return overlay.gameObject;
        }
        void Button(Transform parent,Vector2 position,string caption,UnityEngine.Events.UnityAction action)
        {
            var rect=Panel(caption,parent,position,new Vector2(440,70),new Color(.34f,.22f,.43f));var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=rect.GetComponent<Image>();button.onClick.AddListener(action);
            var text=Label("Caption",rect,Vector2.zero,new Vector2(420,65),caption,24,ink);text.alignment=TextAnchor.MiddleCenter;
        }
        void Update()
        {
            var g=GardenGame.Instance;if(!g||!g.Player||!objective)return;
            objective.text=g.Objective;progress.text="星露印记  "+g.Progress+" / 3";
            var p=g.Player;prompt.text=p.Inspecting?"观星中 · E / 右键退出":p.Busy?"正在浇灌……":p.Target?"[ E ]  "+p.Target.Prompt:"走近花朵、光镜或发光装置，按 E 交互";
            reticle.color=p.Target?gold:ink;reticle.rectTransform.sizeDelta=Vector2.one*(p.Target?10:6);
            toast.text=g.Toast;
            region.text=p.transform.position.z<-12?"03  星海观景亭":p.transform.position.x>4?"02  星辉树庭":"01  月光温室";
            pause.SetActive(p.Paused&&!completion.activeSelf);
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
        public void ShowCompletion(){completion.SetActive(true);GardenGame.Instance.Player.SetPaused(true);}
        public void HideCompletion(){completion.SetActive(false);GardenGame.Instance.Player.SetPaused(false);}
    }
}
