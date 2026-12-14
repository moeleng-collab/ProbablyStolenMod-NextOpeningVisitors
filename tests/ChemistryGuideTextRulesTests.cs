using System;
using System.Linq;
using NextOpeningVisitors;

namespace NextOpeningVisitors.Tests
{
    internal static class ChemistryGuideTextRulesTests
    {
        private const string ZhP2 = "- 取下上一步使用的容器\n- 将其放入加热板\n- 加入相当于梦帽菇糊体积3至6倍的溶剂（酒精）\n- 将混合物加热至40-60°C，使梦帽菇糊转化为梦帽菇萃取液";
        private const string ZhP3S3 = "- （可选）用韧棉织物过滤上一步所得溶液，以去除大颗粒污染物\n- 将容器放入蒸发器\n- 确保蒸发器装有能量电池供电\n- 等到第二天，让蒸发器完成处理";
        private const string ZhP4S2 = "N-羟甲基碱中含有稳定剂，既能防止化学品降解，也会阻止其发生反应。因此必须设法将稳定剂去除。";
        private const string ZhP4S3 = "接下来需要一种能向N-羟甲基碱提供电子的物质，使其通过化学反应转化为芬太。\n\n我们推测，该过程还必须在高温下进行，因此需要升级过的加热板。";
        private const string ZhP3S2 = "- 取下上一步使用的容器\n- 将其放入加热板\n- （可选但推荐）加入相当于咖啡豆糊体积3至6倍的溶剂（酒精）\n- 将混合物加热到至少80°C";

        internal static void Run(Action<bool, string> assert)
        {
            string r;
            string loc;

            // 梦尘 第2步：萃取
            var s = ChemistryGuideTextRules.TryApply("book_chem_p2_s2_body", "zh", ZhP2, out r, out loc);
            assert(s == GuideTextStatus.Applied && loc == "zh", "zh dream dust applied");
            assert(r == "- 取下上一步使用的容器\n- 将其放入加热板\n- 加入相当于梦帽菇糊体积3至6倍的溶剂（酒精）\n酒精量至少是梦帽菇糊的5倍时，萃取产率最高。\n- 将混合物加热至40-60°C，使梦帽菇糊转化为梦帽菇萃取液",
                "zh dream dust exact text");
            assert(OriginalLinesPreserved(ZhP2, r), "zh dream dust originals unchanged");

            // 咖啡因片 第3步：蒸发
            s = ChemistryGuideTextRules.TryApply("book_chem_p3_s3_body", "zh-Hans", ZhP3S3, out r, out loc);
            assert(s == GuideTextStatus.Applied && loc == "zh", "zh caffeine applied (zh-Hans normalized)");
            assert(r == "- （可选）用韧棉织物过滤上一步所得溶液，以去除大颗粒污染物\n- （可选）加入脂合剂，使咖啡豆带入的油脂沉淀成不溶性碎屑，再用韧棉织物过滤去除。每1份脂合剂可沉淀8份油脂。\n- 将容器放入蒸发器\n- 确保蒸发器装有能量电池供电\n- 等到第二天，让蒸发器完成处理",
                "zh caffeine exact text");

            // 芬太 准备
            s = ChemistryGuideTextRules.TryApply("book_chem_p4_s2_body", "zh", ZhP4S2, out r, out loc);
            assert(s == GuideTextStatus.Applied, "zh phanta prep applied");
            assert(r == ZhP4S2 + "\n- 加入酸或碱，使稳定剂沉淀成不溶性碎屑\n- 用韧棉织物过滤，去除碎屑", "zh phanta prep exact text");

            // 芬太 反应
            s = ChemistryGuideTextRules.TryApply("book_chem_p4_s3_body", "zh", ZhP4S3, out r, out loc);
            assert(s == GuideTextStatus.Applied, "zh phanta reaction applied");
            assert(r == ZhP4S3 + "\n- 加入还原剂，还原剂至少为能反应的N-羟甲基碱的0.75倍\n- 将混合物加热至110-130°C，使N-羟甲基碱转化为芬太\n- 120-130°C时反应较快，110-120°C时较慢",
                "zh phanta reaction exact text");

            // 非目标键（咖啡因萃取、李北文纸条、警告）不变
            foreach (string other in new[] { "book_chem_p3_s2_body", "note_li_formula_s2_body", "book_chem_p4_s3_note", "book_chem_p2_s2_note" })
            {
                s = ChemistryGuideTextRules.TryApply(other, "zh", ZhP3S2, out r, out loc);
                assert(s == GuideTextStatus.NotTarget && r == ZhP3S2, "non-target unchanged: " + other);
            }

            // 幂等：再次应用不重复
            ChemistryGuideTextRules.TryApply("book_chem_p2_s2_body", "zh", ZhP2, out string once, out loc);
            s = ChemistryGuideTextRules.TryApply("book_chem_p2_s2_body", "zh", once, out r, out loc);
            assert(s == GuideTextStatus.AlreadyPresent && r == once, "idempotent dream dust");
            ChemistryGuideTextRules.TryApply("book_chem_p4_s3_body", "zh", ZhP4S3, out once, out loc);
            s = ChemistryGuideTextRules.TryApply("book_chem_p4_s3_body", "zh", once, out r, out loc);
            assert(s == GuideTextStatus.AlreadyPresent && r == once, "idempotent phanta reaction");

            // 布局不符：不改
            s = ChemistryGuideTextRules.TryApply("book_chem_p2_s2_body", "zh", "- only one line", out r, out loc);
            assert(s == GuideTextStatus.LayoutMismatch && r == "- only one line", "layout mismatch unchanged");
            s = ChemistryGuideTextRules.TryApply("book_chem_p4_s2_body", "zh", "", out r, out loc);
            assert(s == GuideTextStatus.LayoutMismatch && r == "", "empty unchanged");

            // 其他语言：有各自译文，且保留原文各行
            foreach (string code in new[] { "en", "fr", "de", "ja", "pl", "ru", "es" })
            {
                foreach (string key in ChemistryGuideTextRules.TargetKeys.ToArray())
                {
                    string original = SampleFor(key);
                    s = ChemistryGuideTextRules.TryApply(key, code, original, out r, out loc);
                    assert(s == GuideTextStatus.Applied && loc == code, code + " applied " + key);
                    assert(OriginalLinesPreserved(original, r), code + " originals unchanged " + key);
                    assert(r.Length > original.Length, code + " grew " + key);
                }
            }

            // 不支持的语言（it/ko/pt-BR 表为空，回退英文）→ 英文新增句
            s = ChemistryGuideTextRules.TryApply("book_chem_p4_s2_body", "it", "English fallback paragraph.", out r, out loc);
            assert(s == GuideTextStatus.Applied && loc == "en" && r.Contains("- Add Acid or Base"), "unsupported locale uses English additions");
            s = ChemistryGuideTextRules.TryApply("book_chem_p4_s2_body", null, "English fallback paragraph.", out r, out loc);
            assert(s == GuideTextStatus.Applied && loc == "en", "null locale uses English additions");

            // 德语／日语／西语项目符号与原文一致
            string de = "- x\n- y\n- z\n- w".Replace("- ", "– ");
            ChemistryGuideTextRules.TryApply("book_chem_p3_s3_body", "de", de, out r, out loc);
            assert(r.Split('\n')[1].StartsWith("– (Optional) Fettbinder"), "de bullet en dash");
            string ja = "・a\n・b\n・c\n・d";
            ChemistryGuideTextRules.TryApply("book_chem_p3_s3_body", "ja", ja, out r, out loc);
            assert(r.Split('\n')[1].StartsWith("・（任意）リポボンド剤"), "ja bullet");
            string es = "— a\n— b\n— c\n— d";
            ChemistryGuideTextRules.TryApply("book_chem_p3_s3_body", "es", es, out r, out loc);
            assert(r.Split('\n')[1].StartsWith("— (Opcional) Añadir coagulante"), "es bullet");

            // CRLF 保留
            string crlf = ZhP4S3.Replace("\n", "\r\n");
            s = ChemistryGuideTextRules.TryApply("book_chem_p4_s3_body", "zh", crlf, out r, out loc);
            assert(s == GuideTextStatus.Applied && r.Contains("\r\n- 加入还原剂") && !r.Replace("\r\n", "").Contains("\n"), "crlf preserved");

            // TableEntryReference.ToString(): name form and id form. Dream-dust step 3 shares text with caffeine step 3,
            // so the id must select the caffeine key only.


        }

        private static string SampleFor(string key)
        {
            switch (key)
            {
                case "book_chem_p2_s2_body": return "- a\n- b\n- c\n- d";
                case "book_chem_p3_s3_body": return "- a\n- b\n- c\n- d";
                case "book_chem_p4_s2_body": return "paragraph";
                default: return "p1 \n\np2";
            }
        }

        private static bool OriginalLinesPreserved(string original, string result)
        {
            var res = result.Split('\n').ToList();
            int idx = 0;
            foreach (string line in original.Split('\n'))
            {
                int found = res.IndexOf(line, idx);
                if (found < 0) return false;
                idx = found + 1;
            }
            return true;
        }

    }
}
