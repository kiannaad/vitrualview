using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace WitchGarden.V2
{
    public class GardenWishTree : MonoBehaviour
    {
        public GardenWishTag PersonalTag;
        public Transform Table;
        public bool Hanging {get;private set;}
        public bool HasWish=>!string.IsNullOrWhiteSpace(saved.text);
        public GardenWishStore.Wish saved {get;private set;}=new GardenWishStore.Wish();
        readonly Color[] colors={new Color(.96f,.78f,.81f),new Color(.95f,.86f,.62f),new Color(.7f,.84f,.86f)};
        GameObject window;InputField input;Text notice;int selectedColor;
        Font font;bool editing;
        void Start(){saved=GardenWishStore.Load();ApplyTag();}
        void ApplyTag()
        {
            PersonalTag.gameObject.SetActive(HasWish);PersonalTag.Message=saved.text;
            var r=PersonalTag.GetComponent<Renderer>();if(r){var b=new MaterialPropertyBlock();b.SetColor("_Color",colors[Mathf.Clamp(saved.color,0,2)]);r.SetPropertyBlock(b);}
        }
        public bool Open(GardenWishTag tag=null)
        {
            var g=GardenGame.Instance;var mode=g.Player.GetComponent<GardenInteractionMode>();
            editing=tag==null||tag.Personal;if(!mode.TryEnter(editing?GardenMode.Wish:GardenMode.Reading))return false;
            if(g.Companion)g.Companion.Interrupt();selectedColor=saved.color;BuildWindow(editing?"愿有所寄，心有所安":"风中的心愿");
            mode.OnExit=()=>{if(window)Destroy(window);window=null;Input.imeCompositionMode=IMECompositionMode.Auto;};
            if(editing)
            {
                input=Box("愿望",window.transform,new Vector2(0,35),new Vector2(630,165),new Color(.1f,.09f,.16f)).AddComponent<InputField>();
                var text=Label(input.transform,Vector2.zero,new Vector2(600,140),saved.text,24);text.alignment=TextAnchor.UpperLeft;
                input.textComponent=text;input.lineType=InputField.LineType.MultiLineNewline;input.text=saved.text;
                var placeholder=Label(input.transform,Vector2.zero,new Vector2(600,140),"此刻，你有什么愿望，想托给这一树春风？",22);placeholder.color=new Color(.6f,.58f,.65f);placeholder.alignment=TextAnchor.UpperLeft;input.placeholder=placeholder;
                input.onValueChanged.AddListener(value=>{if(string.IsNullOrEmpty(Input.compositionString)){string limited=GardenWishStore.Limit(value);if(limited!=value)input.SetTextWithoutNotify(limited);}});
                notice=Label(window.transform,new Vector2(0,-70),new Vector2(630,35),"最多 60 字 · 愿望只保存在这台电脑",18);
                for(int i=0;i<3;i++){int index=i;Button(new Vector2(-200+i*200,-120),new[]{"桃粉","暖金","青碧"}[i],()=>{selectedColor=index;notice.text="已选签纸："+new[]{"桃粉","暖金","青碧"}[index];});}
                Button(new Vector2(-210,-195),"挂上心愿",Submit);Button(new Vector2(0,-195),"取下自己的签",Remove);Button(new Vector2(210,-195),"取消",mode.Exit);
                Button(new Vector2(0,-250),"暂不留愿",SkipWish);
                Input.imeCompositionMode=IMECompositionMode.On;input.ActivateInputField();
            }
            else{Label(window.transform,new Vector2(0,10),new Vector2(620,230),tag.Message,30).alignment=TextAnchor.MiddleCenter;Button(new Vector2(0,-195),"愿你如愿 · 合上",mode.Exit);}
            return true;
        }
        public bool SaveWish(string text,int color)
        {
            text=GardenWishStore.Limit(text).Trim();if(string.IsNullOrWhiteSpace(text))return false;
            var next=new GardenWishStore.Wish{text=text,color=Mathf.Clamp(color,0,2)};
            try{GardenWishStore.Save(next);saved=next;ApplyTag();return true;}catch(System.Exception){return false;}
        }
        void Submit()
        {
            if(!string.IsNullOrEmpty(Input.compositionString)){notice.text="请先确认正在输入的汉字";return;}
            if(!SaveWish(input.text,selectedColor)){notice.text="请写下心愿；若保存失败，请检查磁盘空间";return;}
            GardenGame.Instance.Player.GetComponent<GardenInteractionMode>().Exit();StartCoroutine(Hang());
        }
        public void SkipWish(){var g=GardenGame.Instance;g.Player.GetComponent<GardenInteractionMode>().Exit();if(g.Visit)g.Visit.Mark(GardenExperience.Wishes);g.Notify("愿在心中，也很好。",3);}
        void Remove()
        {
            var next=new GardenWishStore.Wish();try{GardenWishStore.Save(next);saved=next;ApplyTag();GardenGame.Instance.Player.GetComponent<GardenInteractionMode>().Exit();}catch(System.Exception){notice.text="暂时无法保存，请稍后再试";}
        }
        IEnumerator Hang()
        {
            Hanging=true;Vector3 end=PersonalTag.transform.position,start=Table.position+Vector3.up*.5f;
            for(float t=0;t<1;t+=Time.deltaTime){PersonalTag.transform.position=Vector3.Lerp(start,end,Mathf.SmoothStep(0,1,t))+Vector3.up*Mathf.Sin(t*Mathf.PI)*.5f;yield return null;}
            PersonalTag.transform.position=end;Hanging=false;var g=GardenGame.Instance;if(g.Visit)g.Visit.Mark(GardenExperience.Wishes);g.Burst(end,new Color(1,.8f,.6f),25);if(g.Companion)g.Companion.Say("wish_done",true);
        }
        void BuildWindow(string title)
        {
            font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei"},24);
            var canvas=new GameObject("Wish reading canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;canvas.GetComponent<Canvas>().sortingOrder=200;
            var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);
            window=Box("心愿",canvas.transform,Vector2.zero,new Vector2(760,600),new Color(.1f,.08f,.18f,.98f));window.AddComponent<GardenWindowLifetime>().Canvas=canvas;
            Label(window.transform,new Vector2(0,210),new Vector2(660,60),title,32).alignment=TextAnchor.MiddleCenter;
        }
        GameObject Box(string name,Transform parent,Vector2 pos,Vector2 size,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);var rect=(RectTransform)go.transform;rect.sizeDelta=size;rect.anchoredPosition=pos;go.GetComponent<Image>().color=color;return go;
        }
        Text Label(Transform parent,Vector2 pos,Vector2 size,string value,int fontSize)
        {
            var go=new GameObject("Text",typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);var rect=(RectTransform)go.transform;rect.sizeDelta=size;rect.anchoredPosition=pos;var t=go.GetComponent<Text>();t.font=font;t.fontSize=fontSize;t.color=new Color(1,.9f,.73f);t.text=value;t.supportRichText=false;t.raycastTarget=false;return t;
        }
        void Button(Vector2 pos,string caption,UnityEngine.Events.UnityAction action)
        {
            var go=Box(caption,window.transform,pos,new Vector2(190,50),new Color(.3f,.22f,.34f));go.AddComponent<Button>().onClick.AddListener(action);Label(go.transform,Vector2.zero,new Vector2(185,48),caption,20).alignment=TextAnchor.MiddleCenter;
        }
    }
}
