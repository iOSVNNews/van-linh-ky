using System;
using System.Collections.Generic;

namespace IOSVN.TuTien.Core
{
    internal static class VlkOfflineCraft
    {
        internal sealed class Recipe
        {
            internal readonly string Output;
            internal readonly int Quantity, Stones, Realm;
            internal readonly (string Id, int Count)[] Materials;
            internal Recipe(string output, int quantity, int stones, int realm, params (string Id, int Count)[] materials)
            {
                Output=output; Quantity=quantity; Stones=stones; Realm=realm; Materials=materials;
            }
        }

        internal static readonly Recipe[] Recipes =
        {
            new Recipe("hoi_xuan_dan",2,80,0,("mat_linh_thao",1),("mat_yeu_dan",1)),
            new Recipe("hoi_linh_dan",2,90,0,("mat_linh_thao",2),("mat_yeu_dan",1)),
            new Recipe("bo_y",1,140,0,("mat_linh_thao",2),("mat_yeu_dan",1)),
            new Recipe("moc_bua",1,170,0,("mat_van_thiet",2),("mat_yeu_dan",1)),
            new Recipe("truc_but",1,200,0,("mat_linh_thao",2),("mat_van_thiet",1)),
            new Recipe("o_thiet_doan_chuy",1,260,2,("mat_van_thiet",3),("mat_yeu_dan",1)),
        };

        internal static string Check(Recipe recipe, int realm, int stones, Func<string,long> owned)
        {
            if (Array.IndexOf(Recipes,recipe) < 0) return "Không tìm thấy công thức.";
            if (realm < recipe.Realm) return "Chưa đủ cảnh giới.";
            if (stones < recipe.Stones) return "Không đủ linh thạch.";
            foreach (var material in recipe.Materials)
            {
                var count = owned(material.Id);
                if (count < material.Count) return "Thiếu nguyên liệu.";
                if (count > int.MaxValue) return "Số lượng trong túi không hợp lệ.";
            }
            if (owned(recipe.Output) > int.MaxValue - recipe.Quantity) return "Túi đã đầy loại vật phẩm này.";
            return null;
        }

        internal static bool TryPlan(Recipe recipe, int realm, int stones, Func<string,long> owned,
            out Dictionary<string,int> quantities, out string why)
        {
            quantities = null;
            why = Check(recipe,realm,stones,owned);
            if (why != null) return false;
            var changes = new Dictionary<string,int>(StringComparer.Ordinal);
            foreach (var mat in recipe.Materials) changes.Add(mat.Id,(int)(owned(mat.Id)-mat.Count));
            changes.Add(recipe.Output,(int)(owned(recipe.Output)+recipe.Quantity));
            quantities = changes;
            return true;
        }
    }
}
