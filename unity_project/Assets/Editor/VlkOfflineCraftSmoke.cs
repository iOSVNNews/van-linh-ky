#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using IOSVN.TuTien.Core;
using UnityEditor;
using UnityEngine;

namespace IOSVN.TuTien.Editor
{
    public static class VlkOfflineCraftSmoke
    {
        [MenuItem("iOSVN/QA/Check offline crafting")]
        public static void Run()
        {
            const BindingFlags flags = BindingFlags.Static | BindingFlags.NonPublic;
            var type = typeof(PrototypeBootstrap).Assembly.GetType("IOSVN.TuTien.Core.VlkOfflineCraft",true);
            var recipes = (Array)type.GetField("Recipes",flags).GetValue(null);
            var plan = type.GetMethod("TryPlan",flags);
            var bag = new Dictionary<string,long> { ["mat_yeu_dan"]=1, ["hoi_xuan_dan"]=3 };
            Func<string,long> owned = id => bag.TryGetValue(id,out var n) ? n : 0;
            bool Try(object recipe,int realm,int stones,out IDictionary output)
            {
                var args = new object[]{recipe,realm,stones,owned,null,null};
                var result = (bool)plan.Invoke(null,args);
                output = (IDictionary)args[4];
                return result;
            }
            void Check(bool ok,string step)
            {
                if (!ok) throw new InvalidOperationException("Offline craft: "+step);
            }
            Check(!Try(recipes.GetValue(0),0,200,out var missing)&&missing==null,"ingredient missing");
            bag["mat_linh_thao"]=1;
            Check(!Try(recipes.GetValue(0),0,79,out var poor)&&poor==null,"stones missing");
            Check(Try(recipes.GetValue(0),0,80,out var done),"exact price");
            Check((int)done["hoi_xuan_dan"]==5&&(int)done["mat_yeu_dan"]==0&&(int)done["mat_linh_thao"]==0,"batch quantities");
            Check(bag["hoi_xuan_dan"]==3&&bag["mat_yeu_dan"]==1,"plan never changes input");
            Check(!Try(recipes.GetValue(5),1,500,out var low)&&low==null,"realm lock");
            bag["hoi_xuan_dan"]=int.MaxValue;
            Check(!Try(recipes.GetValue(0),0,500,out var full)&&full==null,"quantity overflow");
            Debug.Log("VLK_OFFLINE_CRAFT_SMOKE_PASS");
        }
    }
}
#endif
