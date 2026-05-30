using Verse;
using UnityEngine;

namespace RK_BastionHelmet_EarFix
{
    public class EarFixSettings : ModSettings
    {
        public bool hideDrafted = true; // 기본값: 소집시 귀 숨기기
        public bool hideOutdoors = false; // 기본값: 실외 귀 숨기기 안함

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref hideDrafted, "hideDrafted", true);
            Scribe_Values.Look(ref hideOutdoors, "hideOutdoors", false);
        }
    }
}
