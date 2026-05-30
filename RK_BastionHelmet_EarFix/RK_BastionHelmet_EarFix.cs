using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace RK_BastionHelmet_EarFix
{
    [StaticConstructorOnStartup]
    public class Main
    {
        static Main()
        {
            var harmony = new Harmony("com.rkbastionhelmetearfix.patch");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            Log.Message("[RK_BastionHelmet_EarFix] Harmony patches applied successfully");
        }
    }

    public static class Helper
    {
        // 대상 헬멧 목록 정의
        private static readonly string[] TargetHelmets = new[]
        {
            "RK_Apparel_SpaceArmorHelmet",
            "RK_Apparel_VacsuitHelmet"
        };

        // 대상 헬멧(RK_Apparel_SpaceArmorHelmet) 착용 여부 확인
        public static bool HasTargetHelmet(Pawn pawn)
        {
            if (pawn?.apparel?.WornApparel == null) return false;
            
            var worn = pawn.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++)
            {
                if (TargetHelmets.Contains(worn[i].def.defName))
                    return true;
            }
            return false;
        }

        // 귀를 표시해야 하는 상황 판단
        public static bool ShouldShowEar(Pawn pawn)
        {
            if (pawn == null) return false;

            // 소집 중일 때 귀를 숨김 옵션이 켜져있고, 소집되었다면 귀를 숨김 (헬멧 밀폐)
            if (EarFixMod.settings.hideDrafted && pawn.Drafted) return false;

            // 실외 체크 옵션이 켜져있고, 야외에 있는 경우 귀를 숨김
            if (EarFixMod.settings.hideOutdoors && pawn.Position.IsValid)
            {
                Room room = pawn.GetRoom();
                if (room == null || room.OutdoorsForWork) return false;
            }

            // 그 외에는 귀를 표시
            return true;
        }
    }

    // 소집(Draft) 상태 변경 시 캐릭터 그래픽 새로고침
    [HarmonyPatch(typeof(Pawn_DraftController), nameof(Pawn_DraftController.Drafted), MethodType.Setter)]
    public static class Pawn_DraftController_Drafted_Patch
    {
        public static void Postfix(Pawn_DraftController __instance)
        {
            if (!EarFixMod.settings.hideDrafted) return;

            if (Helper.HasTargetHelmet(__instance.pawn))
            {
                __instance.pawn.Drawer?.renderer?.SetAllGraphicsDirty();
            }
        }
    }

    // 실내와 야외 경계를 넘어갈 때 캐릭터 그래픽 새로고침
    [HarmonyPatch(typeof(Pawn_PathFollower), "TryEnterNextPathCell")]
    public static class Pawn_PathFollower_TryEnterNextPathCell_Patch
    {
        public static void Postfix(Pawn ___pawn)
        {
            if (!EarFixMod.settings.hideOutdoors || ___pawn == null) return;

            if (Helper.HasTargetHelmet(___pawn))
            {
                Map map = ___pawn.Map;
                if (map == null) return;

                Room currentRoom = ___pawn.GetRoom();
                bool currentOutdoors = currentRoom == null || currentRoom.OutdoorsForWork;

                IntVec3 nextCell = ___pawn.pather.nextCell;
                Room nextRoom = nextCell.GetRoom(map);
                bool nextOutdoors = nextRoom == null || nextRoom.OutdoorsForWork;

                if (currentOutdoors != nextOutdoors)
                {
                    ___pawn.Drawer?.renderer?.SetAllGraphicsDirty();
                }
            }
        }
    }

    // HAR(Humanoid Alien Races)의 의류 조건 그래픽(ConditionApparel) 패치
    [HarmonyPatch]
    public static class Patch_HAR_ConditionApparel_Satisfied
    {
        public static MethodBase TargetMethod()
        {
            Type type = AccessTools.TypeByName("AlienRace.ExtendedGraphics.ConditionApparel");
            if (type != null)
            {
                return AccessTools.Method(type, "Satisfied", (Type[])null, (Type[])null);
            }
            return null;
        }

        public static void Postfix(object __instance, object pawn, ref bool __result)
        {
            try
            {
                // HAR에서 사용하는 감싼 폰(WrappedPawn) 객체 추출
                Pawn realPawn = Traverse.Create(pawn).Property("WrappedPawn", (object[])null).GetValue<Pawn>();
                if (realPawn == null) return;

                if (Helper.HasTargetHelmet(realPawn))
                {
                    // ShouldShowEar에 따라 HAR 조건 만족 여부 결정 (true: 귀 표시, false: 귀 숨김)
                    if (Helper.ShouldShowEar(realPawn))
                    {
                        __result = true;
                    }
                    else
                    {
                        __result = false;
                    }
                }
            }
            catch { }
        }
    }
}