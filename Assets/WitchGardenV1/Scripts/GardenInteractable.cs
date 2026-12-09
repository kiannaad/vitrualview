using UnityEngine;

namespace WitchGarden.V1
{
    public enum GardenAction { WateringCan, FlowerBed, SunMirror, StarCrystal, Telescope, Lantern, Guide }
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
                    case GardenAction.WateringCan:return g.HasCan ? "浇水壶已拿取" : "拿起月光浇水壶";
                    case GardenAction.FlowerBed:return g.Watered ? "轻触月光花 · 再看一次星露绽放" : g.HasCan ? "浇灌月光花" : "先去拿取月光浇水壶";
                    case GardenAction.SunMirror:return !g.Watered ? "先唤醒温室门前的月光花" : g.MirrorsAligned ? "光路已接通" : "调整光镜  " + g.MirrorTurns + " / 3";
                    case GardenAction.StarCrystal:return !g.MirrorsAligned ? "先接通温室里的三面光镜" : g.TreeAwake ? "再次释放星光" : "将星露注入星辉树";
                    case GardenAction.Telescope:return g.TreeAwake ? "通过望远镜观赏星海" : "星辉树苏醒后再来观星";
                    case GardenAction.Lantern:return "切换星灯";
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
