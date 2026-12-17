using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static class BoutiqueMenuSetup
{
    [MenuItem("Tools/Monster Boutique/Poner Menu al inicio")]
    static void SetFirst()
    {
        const string folder = "Assets/Jueguito/Scenes/";
        string[] names = {"Menu", VisitSession.Novel, VisitSession.Wardrobe, "Shop_Scene"};
        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (string name in names)
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(folder+name+".unity"))
            {
                Debug.LogError("No se encuentra la escena "+name);
                return;
            }
        list.RemoveAll(s => s.path==folder+"Menu.unity");
        foreach (string name in names)
        {
            string path = folder+name+".unity";
            if(name=="Menu") list.Insert(0,new EditorBuildSettingsScene(path,true));
            else
            {
                var old = list.Find(s=>s.path==path);
                if (old!=null) old.enabled=true;
                else list.Add(new EditorBuildSettingsScene(path,true));
            }
        }
        EditorBuildSettings.scenes = list.ToArray();
        Debug.Log("Menu al inicio. Comprueba Scene List si utilizas un perfil con lista propia.");
    }
}
