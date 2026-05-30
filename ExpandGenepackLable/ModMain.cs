using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ExpandGenepackLabel
{
    [StaticConstructorOnStartup]
    public static class ModMain
    {
        static ModMain()
        {
            var harmony = new Harmony("com.dongjin.expandgenepacklabel");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(Genepack), "get_LabelNoCount")]
    public static class Patch_Genepack_LabelNoCount
    {
        [HarmonyPostfix]
        public static void Postfix(Genepack __instance, ref string __result)
        {
            try
            {
                // 기본 검증
                if (__instance == null || string.IsNullOrEmpty(__result)) return;

                // geneSet 획득
                var geneSetField = AccessTools.Field(typeof(GeneSetHolderBase), "geneSet");
                if (geneSetField == null) return;
                var geneSet = geneSetField.GetValue(__instance) as GeneSet;
                if (geneSet == null) return;

                // genes 리스트 획득
                var genesField = AccessTools.Field(typeof(GeneSet), "genes");
                if (genesField == null) return;
                var genesList = genesField.GetValue(geneSet) as List<GeneDef>;
                if (genesList.NullOrEmpty()) return;

                // 모든 유전자 한글 이름 쉼표 연결
                string allGeneLabels = string.Join(", ", genesList.Select(g => g.label));

                // [핵심 변경점] 
                // 원래 게임이 만든 정상 문자열(__result)의 형태는 "유전자묶음 (첫번째유전자 +N)" 입니다.
                // 첫 번째 괄호 '(' 가 시작되는 위치를 찾아서 그 뒤를 우리가 만든 전체 목록으로 갈아끼웁니다.
                int openBracketIndex = __result.IndexOf('(');
                if (openBracketIndex != -1)
                {
                    // "유전자묶음 " 까지만 잘라내고, 뒤에 고유 유전자 목록을 안전하게 붙여줍니다.
                    string baseLabel = __result.Substring(0, openBracketIndex);
                    __result = baseLabel + "(" + allGeneLabels + ")";
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[ExpandGenepackLabel] 오류 발생: {ex}");
            }
        }
    }
}