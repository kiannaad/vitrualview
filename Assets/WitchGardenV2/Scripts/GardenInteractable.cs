using UnityEngine;

namespace WitchGarden.V2
{
    public enum GardenAction { WateringCan, FlowerBed, SunMirror, StarCrystal, Telescope, Lantern, Guide, Portal, FlowerTouch, VisitorInfo, WishTable, WishTag, SakuraView }
    public class GardenInteractable : MonoBehaviour
    {
        public GardenAction Action;
        public string Title;
        public Transform Focus;
        public Transform[] MovingParts;
        public bool Used;
        public Vector3 AimPoint => Focus ? Focus.position : transform.position + Vector3.up;
        public string Prompt
        {
            get
            {
                var g=GardenGame.Instance;
                if (!g) return Title;
                switch(Action)
                {
                    case GardenAction.WishTable:return "写下心愿 · 挂上许愿签";
                    case GardenAction.WishTag:return "阅读风中的心愿";
                    case GardenAction.SakuraView:return "再看一树月色";
                    case GardenAction.WateringCan:return g.HasCan ? "放回月光浇水壶" : "拿起月光浇水壶";
                    case GardenAction.FlowerBed:return g.HasCan ? "按住左键浇水 · 每朵花都可回应" : "先去拿取月光浇水壶";
                    case GardenAction.SunMirror:return "调整光镜 · A / D 转动 · 汇光成花";
                    case GardenAction.StarCrystal:return g.TreeAwake ? "再次释放星光" : "将星露注入星辉树";
                    case GardenAction.Telescope:return "通过望远镜观赏星海";
                    case GardenAction.Lantern:return "切换星灯";
                    case GardenAction.Portal:return g.InGarden?"返回现代参观室（也可直接走入门中）":"进入星露庭院（也可直接走入门中）";
                    case GardenAction.FlowerTouch:return g.HasCan?"按住左键浇灌这朵花":"轻触花朵 · 左键也可挥动右手";
                    case GardenAction.VisitorInfo:return "阅读参观说明 · 听露米介绍";
                    default:return "听取花园指引";
                }
            }
        }
        public bool Use(GardenMotor visitor)
        {
            var game=GardenGame.Instance;
            return game && game.Interact(this,visitor);
        }
    }
}
