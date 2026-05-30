using UnityEngine;
using Verse;
using RimWorld;

namespace RK_BastionHelmet_EarFix
{
    public class EarFixMod : Mod
    {
        public static EarFixSettings settings;

        public EarFixMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<EarFixSettings>();
        }

        public override string SettingsCategory()
        {
            return "RK Bastion Helmet Ear Fix";
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listingStandard = new Listing_Standard();
            listingStandard.Begin(inRect);

            listingStandard.CheckboxLabeled("RK_Setting_HideDrafted".Translate(), ref settings.hideDrafted, "RK_Setting_HideDrafted_Tooltip".Translate());
            listingStandard.CheckboxLabeled("RK_Setting_HideOutdoors".Translate(), ref settings.hideOutdoors, "RK_Setting_HideOutdoors_Tooltip".Translate());

            listingStandard.End();
            base.DoSettingsWindowContents(inRect);
        }

        public override void WriteSettings()
        {
            base.WriteSettings();
            
            if (Current.ProgramState == ProgramState.Playing)
            {
                foreach (Pawn pawn in PawnsFinder.AllMaps_FreeColonists)
                {
                    // 헬멧을 입고 있는 폰의 그래픽만 새로고침
                    if (pawn?.apparel?.WornApparel.Any(x => x.def.defName == "RK_Apparel_SpaceArmorHelmet") == true)
                    {
                        pawn.Drawer?.renderer?.SetAllGraphicsDirty();
                    }
                }
            }
        }
    }
}
