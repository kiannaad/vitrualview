using UnityEngine;
using System.Collections;

namespace WitchGarden
{
    public class WitchGardenInteractable : MonoBehaviour
    {
        public string Prompt = "唤醒花园";
        public int Kind;
        public Transform[] Targets;
        public Light Glow;
        int turns;
        bool complete;
        public void Use(WitchGardenPlayer player)
        {
            if (complete) return;
            turns++;
            if (Kind == 1) transform.Rotate(0, 45, 0);
            if (Kind == 1 && turns < 3) { Prompt = "转动光镜（" + turns + "/3）"; return; }
            complete = true;
            player.Progress++;
            foreach (var target in Targets) if (target != null) StartCoroutine(Reveal(target));
            if (Glow != null) Glow.intensity = 4;
            Prompt = Kind == 0 ? "月光花已绽放" : Kind == 1 ? "光路已接通，藤蔓桥已生长" : "星辉树已苏醒 · 欢迎来到星露庭院";
        }
        IEnumerator Reveal(Transform target)
        {
            target.gameObject.SetActive(true);
            // Reveal individual petals / bridge sections / stars in a visible sequence.
            foreach (Transform child in target) child.gameObject.SetActive(false);
            foreach (Transform child in target)
            {
                child.gameObject.SetActive(true);
                yield return new WaitForSeconds(Kind == 0 ? .015f : .055f);
            }
        }
    }
}
