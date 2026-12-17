using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System.Linq;
#endif

[DisallowMultipleComponent]
public sealed class MaterialesVestidor : MonoBehaviour
{
#if UNITY_EDITOR
    static readonly Dictionary<string,int[]> Slots = new Dictionary<string,int[]> {
        {"Cube.001",new[]{4,5}}, {"Plane",new[]{1,2,3,6}}, {"Plane.001",new[]{7,8,9}}
    };

    static string Nombre(int id) => "Material." + id.ToString("000");
    void Reset()
    {
        EditorApplication.delayCall += () => { if(this) Aplicar(); };
    }

    static Material Crear(int id, Texture2D atlas, Shader shader, bool urp)
    {
        float metal, suave;
        Color color;
        bool usarMapa;
        switch(id)
        {
            case 1: metal=0.4769231f; suave=0.7461538f; color=Color.white; usarMapa=true; break;
            case 2: metal=0.5461538f; suave=0.8230769f; color=new Color(0.1968789f,0.1968789f,0.1968789f).gamma; usarMapa=false; break;
            case 3: metal=0.4769231f; suave=0.7461538f; color=Color.white; usarMapa=true; break;
            case 4: metal=0.1769231f; suave=0.0000000f; color=Color.white; usarMapa=true; break;
            case 5: metal=0.7769231f; suave=0.0000000f; color=new Color(0.1319808f,0.1319808f,0.1319808f).gamma; usarMapa=false; break;
            case 6: metal=1.0000000f; suave=0.0000000f; color=new Color(0.1319805f,0.1319805f,0.1319805f).gamma; usarMapa=false; break;
            case 7: metal=0.0000000f; suave=0.5000000f; color=Color.white; usarMapa=true; break;
            case 8: metal=0.0000000f; suave=0.0000000f; color=Color.white; usarMapa=true; break;
            case 9: metal=0.0000000f; suave=0.0000000f; color=Color.white; usarMapa=true; break;

            default: throw new System.ArgumentOutOfRangeException(nameof(id));
        }
        var mat = new Material(shader) {name="Vestidor_"+id.ToString("000")};
        mat.SetColor(urp ? "_BaseColor" : "_Color", color);
        if(usarMapa) mat.SetTexture(urp ? "_BaseMap" : "_MainTex", atlas);
        mat.SetFloat("_Metallic",metal);
        mat.SetFloat(urp ? "_Smoothness" : "_Glossiness",suave);
        if(urp) mat.SetFloat("_Cull",0f);
        return mat;
    }

    [ContextMenu("Aplicar materiales del vestidor")]
    public void Aplicar()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorUtility.IsPersistent(this) || !gameObject.scene.IsValid()) return;
        var pipeline=GraphicsSettings.currentRenderPipeline;
        bool urp=pipeline && pipeline.GetType().Name=="UniversalRenderPipelineAsset";
        if(pipeline && !urp) { Debug.LogError("Se necesita URP o Built-in.",this); return; }
        var shader=Shader.Find(urp ? "Universal Render Pipeline/Lit" : "Standard");
        if(!shader || !shader.isSupported) {Debug.LogError("No se encuentra el shader de iluminación.",this);return;}
        var hijos=GetComponentsInChildren<MeshRenderer>(true);
        var plan=new Dictionary<MeshRenderer,int[]>();
        var mapas=new Dictionary<int,Texture2D>();
        string raiz=null;
        foreach(var par in Slots)
        {
            var candidatos=hijos.Where(x=>x.name==par.Key).ToArray();
            if(candidatos.Length!=1){Debug.LogError("Añade el componente a la raíz de VestidorUV. Revisa "+par.Key,this);return;}
            var r=candidatos[0];
            var mf=r.GetComponent<MeshFilter>();
            if(!mf || !mf.sharedMesh || mf.sharedMesh.subMeshCount!=par.Value.Length){
                Debug.LogError("Revisa la importación de materiales de VestidorUV.fbx en "+r.name,r);return;}
            string ruta=AssetDatabase.GetAssetPath(mf.sharedMesh);
            if(!ruta.EndsWith("/VestidorUV.fbx",System.StringComparison.OrdinalIgnoreCase)){
                Debug.LogError("Usa el archivo VestidorUV.fbx del paquete.",this);return;}
            raiz=ruta.Substring(0,ruta.LastIndexOf('/'));
            string png=raiz+"/Mapas/"+r.name+"_Atlas.png";
            var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(png);
            if(!atlas){Debug.LogError("Falta "+png,this);return;}
            foreach(int id in par.Value) mapas.Add(id,atlas);
            var ids=r.sharedMaterials.Select(a=>System.Array.FindIndex(par.Value,
                id=>a && (a.name==Nombre(id) || a.name=="Vestidor_"+id.ToString("000")))).ToArray();
            plan.Add(r,ids.Length==par.Value.Length && !ids.Contains(-1) && ids.Distinct().Count()==ids.Length
                ? ids.Select(index=>par.Value[index]).ToArray() : par.Value);
        }
        string carpeta=raiz+"/Materiales";
        if(!AssetDatabase.IsValidFolder(carpeta)) AssetDatabase.CreateFolder(raiz,"Materiales");
        if(!AssetDatabase.IsValidFolder(carpeta)){Debug.LogError("No se pudo crear "+carpeta,this);return;}
        var materiales=new Dictionary<int,Material>();
        foreach(var par in mapas)
        {
            string path=carpeta+"/Vestidor_"+par.Key.ToString("000")+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){
                m=Crear(par.Key,par.Value,shader,urp);
                AssetDatabase.CreateAsset(m,path);
                if(!AssetDatabase.Contains(m)){Debug.LogError("No se pudo guardar "+path,this);return;}
            }
            materiales.Add(par.Key,m);
        }
        Undo.RecordObjects(plan.Keys.Cast<UnityEngine.Object>().ToArray(),"Asignar vestidor");
        foreach(var par in plan){
            par.Key.sharedMaterials=par.Value.Select(i=>materiales[i]).ToArray();
            if(PrefabUtility.IsPartOfPrefabInstance(par.Key))
                PrefabUtility.RecordPrefabInstancePropertyModifications(par.Key);
        }
        Debug.Log("Vestidor listo. Guarda la escena. Materiales en "+carpeta,this);
    }
#endif
}

#if UNITY_EDITOR
[CustomEditor(typeof(MaterialesVestidor))]
public sealed class InspectorMaterialesVestidor : Editor
{
    public override void OnInspectorGUI()
    {
        EditorGUILayout.HelpBox("Se reutilizan los materiales existentes para conservar tus ajustes.",MessageType.Info);
        using(new EditorGUI.DisabledScope(Application.isPlaying || EditorUtility.IsPersistent(target))){
            if(GUILayout.Button("Aplicar materiales del vestidor")) ((MaterialesVestidor)target).Aplicar();
        }
    }
}
#endif
