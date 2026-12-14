#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using IOSVN.TuTien.Core;
using UnityEditor;
using UnityEngine;

namespace IOSVN.TuTien.Editor
{
    public static class VlkOfflineSkillsSmoke
    {
        [MenuItem("iOSVN/QA/Check offline skill slots")]
        public static void Run()
        {
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
            var game = typeof(PrototypeBootstrap).Assembly;
            var logic = game.GetType("IOSVN.TuTien.Core.VlkOfflineSkillSlots",true);
            var presetType = game.GetType("IOSVN.TuTien.Core.VlkOfflineSkillPreset",true);
            object Call(string method, params object[] args) => logic.GetMethod(method,flags).Invoke(null,args);
            var catalog = OfflineHuntCatalogData.Load();
            var available = (List<OfflineSkillData>)Call("Available",catalog.skills,"kiem",0);
            var preset = Activator.CreateInstance(presetType,true);
            presetType.GetField("mon").SetValue(preset,"kiem");
            OfflineSkillData[] Resolve(object record) => (OfflineSkillData[])Call("Resolve",available,record);
            bool Assign(int i,string id) => (bool)Call("Assign",available,preset,i,id);
            void Check(bool ok,string name)
            {
                if (!ok) throw new InvalidOperationException("Offline skill slots: "+name);
            }
            Check(available.Count>=2,"starter arts");
            Check(Resolve(null)[0]!=null,"legacy default has skills");
            Check(Resolve(preset)[0]==null,"explicit empty is not auto");
            var id=available[0].id;
            Check(Assign(4,id) && Resolve(preset)[4]?.id==id,"assign to fifth");
            Check(Assign(1,id) && Resolve(preset)[4]==null && Resolve(preset)[1]?.id==id,"move without duplicate");
            Check(!Assign(2,"invalid"),"reject missing id");
            var reopened = JsonUtility.FromJson(JsonUtility.ToJson(preset),presetType);
            Check(Resolve(reopened)[1]?.id==id && Resolve(reopened)[4]==null,"reopen exact slot");
            Check(Assign(1,null) && Resolve(preset)[1]==null,"clear without automatic replacement");
            Debug.Log("VLK_OFFLINE_SKILLS_SMOKE_PASS");
        }
    }
}
#endif
