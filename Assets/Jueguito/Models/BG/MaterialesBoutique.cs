// Específico para BoutiqueUV.fbx. Instalar en Assets, fuera de Editor.
// Los materiales se generan en edición. No hay trabajo al ejecutar el juego.
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System.Linq;
#endif

[DisallowMultipleComponent]
public sealed class MaterialesBoutique : MonoBehaviour
{
    [Tooltip("Opcional. Si está vacío se busca 11111AA en Assets.")]
    public Texture2D imagen11111AA;
    [Tooltip("Reduce a cero el valor metálico del suelo y del techo.")]
    public bool sueloYTechoSinMetal = true;
    [Tooltip("Asigna materiales opacos a ambas caras. Útil si miras desde fuera.")]
    public bool dobleCara;
    [Tooltip("El FBX indica emisión negra. Activa solo si quieres luz blanca visible en Material.011.")]
    [Range(0,20)] public float emisionBlanca;

#if UNITY_EDITOR
    // Los índices son los sufijos de los materiales de Blender. 0 corresponde a Material.
    static readonly Dictionary<string,int[]> Ranuras = new Dictionary<string,int[]> {
        {"PAREDDER", new[]{1,6,4}}, {"PAREDFONDO", new[]{4,2,8}},
        {"Plane", new[]{10,11}}, {"Plane.001", new[]{4,5,0}},
        {"Plane.002", new[]{13,12,14,15,16}}, {"SUELO", new[]{7}}, {"TECHO", new[]{17}}
    };
    static string Nombre(int i) => i == 0 ? "Material" : "Material." + i.ToString("000");

    void Reset()
    {
        EditorApplication.delayCall += () => {
            if (this && !Application.isPlaying && gameObject.scene.IsValid()
                && !EditorUtility.IsPersistent(this)) Aplicar();
        };
    }

    static Color Base(int i)
    {
        switch(i) {
            case 10: return new Color(.568043f,.281173f,.241883f);
            case 12: return new Color(.350462f,.014092f,.273738f);
            case 13: return new Color(.036423f,.350462f,.141277f);
            case 14: return new Color(.048320f,.024478f,.350477f);
            case 15: return new Color(.875256f,.454044f,.117190f);
            case 16: return new Color(.026443f,.026443f,.026443f);
            case 0: return Color.white; // Multiplicador neutro para la foto
            default: return new Color(.8f,.8f,.8f,i==8 ? .6f : 1f);
        }
    }

    static float Brillo(int i)
    {
        // Inversa de Shininess = 100 * (1 - roughness)^2 del exportador.
        switch(i) {
            case 0: return .884615f;
            case 1: case 5: return .5f;
            case 2: return .407692f;
            case 4: return .630769f;
            case 7: case 8: case 17: return .707692f;
            default: return 0f;
        }
    }

    Texture2D Imagen()
    {
        if (imagen11111AA) return imagen11111AA;
        var rutas = AssetDatabase.FindAssets("11111AA t:Texture2D",new[]{"Assets"})
            .Select(g=>AssetDatabase.GUIDToAssetPath(g))
            .Where(p=>string.Equals(System.IO.Path.GetFileNameWithoutExtension(p),
                "11111AA",System.StringComparison.OrdinalIgnoreCase)).ToArray();
        if (rutas.Length==1) return AssetDatabase.LoadAssetAtPath<Texture2D>(rutas[0]);
        Debug.LogWarning("Asigna 11111AA.jpeg en el componente y pulsa Aplicar. Coincidencias: "+rutas.Length,this);
        return null;
    }

    static void Valor(Material m,string key,float value)
    {
        if(m.HasProperty(key)) m.SetFloat(key,value);
    }

    Material Crear(int i, Shader shader, bool urp, Texture2D foto)
    {
        var m = new Material(shader) {name=Nombre(i)};
        m.SetColor(urp ? "_BaseColor" : "_Color",Base(i).gamma);
        if(i==0 && foto) m.SetTexture(urp ? "_BaseMap" : "_MainTex",foto);
        bool metal = i==4 || i==8 || ((i==7 || i==17) && !sueloYTechoSinMetal);
        Valor(m,"_Metallic",metal ? 1f : 0f);
        Valor(m,urp ? "_Smoothness" : "_Glossiness",Brillo(i));
        if(dobleCara && i!=8) Valor(m,"_Cull",0);
        if(i==11 && emisionBlanca>0) {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor",Color.white*emisionBlanca);
            m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.BakedEmissive;
        }
        if(i==8) {
            m.SetOverrideTag("RenderType","Transparent");
            Valor(m,"_Surface",1); Valor(m,"_Mode",2); Valor(m,"_Blend",0);
            Valor(m,"_BlendModePreserveSpecular",0);
            Valor(m,"_SrcBlend",(float)BlendMode.SrcAlpha);
            Valor(m,"_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
            Valor(m,"_SrcBlendAlpha",1);
            Valor(m,"_DstBlendAlpha",(float)BlendMode.OneMinusSrcAlpha);
            Valor(m,"_ZWrite",0);
            m.EnableKeyword(urp ? "_SURFACE_TYPE_TRANSPARENT" : "_ALPHABLEND_ON");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.SetShaderPassEnabled("ShadowCaster",false);
            m.renderQueue=(int)RenderQueue.Transparent;
        }
        return m;
    }

    [ContextMenu("Aplicar materiales del escenario")]
    public void Aplicar()
    {
        if(Application.isPlaying || EditorUtility.IsPersistent(this) || !gameObject.scene.IsValid()) return;
        var rp=GraphicsSettings.currentRenderPipeline;
        bool urp=rp && rp.GetType().Name=="UniversalRenderPipelineAsset";
        if(rp && !urp) { Debug.LogError("Compatible con URP o Built-in. No se hicieron cambios.",this); return; }
        var shader=Shader.Find(urp ? "Universal Render Pipeline/Lit" : "Standard");
        if(!shader || !shader.isSupported) { Debug.LogError("Shader no disponible.",this); return; }
        var todos=GetComponentsInChildren<MeshRenderer>(true);
        var plan=new Dictionary<MeshRenderer,int[]>();
        foreach(var par in Ranuras) {
            var candidatos=todos.Where(r=>r.name==par.Key).ToArray();
            if(candidatos.Length!=1) { Debug.LogError("Se esperaba un objeto "+par.Key+". Selecciona la raíz de BoutiqueUV.fbx.",this); return; }
            var r=candidatos[0];
            var mf=r.GetComponent<MeshFilter>();
            if(!mf || !mf.sharedMesh || mf.sharedMesh.subMeshCount!=par.Value.Length) {
                Debug.LogError("Submallas inesperadas en "+r.name+". Activa la importación de materiales del FBX.",r); return;
            }
            // Si el importador cambió el orden, priorizar los nombres reales.
            var nombres=r.sharedMaterials.Select(m=>m ? m.name : "").ToArray();
            var orden=nombres.Select(n=>System.Array.FindIndex(par.Value,i=>Nombre(i)==n)).ToArray();
            plan[r]=orden.Length==par.Value.Length && !orden.Contains(-1) && orden.Distinct().Count()==orden.Length
                ? orden.Select(k=>par.Value[k]).ToArray() : par.Value;
        }
        var fuente = AssetDatabase.GetAssetPath(plan.Keys.First().GetComponent<MeshFilter>().sharedMesh);
        if (!fuente.EndsWith("/BoutiqueUV.fbx", System.StringComparison.OrdinalIgnoreCase)) {
            Debug.LogError("Usa el modelo BoutiqueUV.fbx del paquete, con las UV nuevas.", this); return;
        }
        var dir = fuente.Substring(0,fuente.LastIndexOf('/')+1)+"Mapas/";
        var mapas = new Dictionary<int,Texture2D>();
        foreach(var par in plan) {
            foreach(int id in par.Value) {
                if(id!=1 && id!=2 && id!=5 && id!=6 && id!=7 && id!=8 && id!=11 && id!=17) continue;
                string ruta=dir+par.Key.name+"_Atlas.png";
                var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
                if(!tex){ Debug.LogError("Falta "+ruta,this); return; }
                mapas.Add(id,tex);
            }
        }
        var foto=Imagen();
        // Cada aplicación genera una carpeta nueva para proteger los ajustes manuales.
        string carpeta=AssetDatabase.GUIDToAssetPath(AssetDatabase.CreateFolder("Assets","Boutique_Materiales"));
        if(string.IsNullOrEmpty(carpeta)) {Debug.LogError("No se pudo crear la carpeta de materiales.",this);return;}
        var mats=new Dictionary<int,Material>();
        foreach(int i in plan.Values.SelectMany(a=>a).Distinct()) {
            var m=Crear(i,shader,urp,foto);
            if(mapas.TryGetValue(i,out var texMapa)) {
                m.SetTexture(urp ? "_BaseMap" : "_MainTex",texMapa);
                m.SetColor(urp ? "_BaseColor" : "_Color",new Color(1,1,1,i==8 ? .6f : 1f));
            }
            AssetDatabase.CreateAsset(m,carpeta+"/"+Nombre(i)+".mat");
            if(!AssetDatabase.Contains(m)) {Debug.LogError("No se pudo guardar "+m.name,this); return;}
            mats.Add(i,m);
        }
        Undo.RecordObjects(plan.Keys.Cast<UnityEngine.Object>().ToArray(),"Asignar materiales de Escenario");
        foreach(var par in plan) {
            par.Key.sharedMaterials=par.Value.Select(i=>mats[i]).ToArray();
            PrefabUtility.RecordPrefabInstancePropertyModifications(par.Key);
        }
        Debug.Log("Escenario: 7 mallas y "+mats.Count+" materiales en "+carpeta+". Guarda la escena.",this);
    }
#endif
}

#if UNITY_EDITOR
[CustomEditor(typeof(MaterialesBoutique))]
public sealed class InspectorMaterialesBoutique : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.HelpBox("Aplicar genera una nueva carpeta de materiales en Assets. Se conservan las versiones anteriores. Doble cara requiere URP.",MessageType.Info);
        using(new EditorGUI.DisabledScope(Application.isPlaying || EditorUtility.IsPersistent(target))) {
            if(GUILayout.Button("Aplicar materiales del escenario")) ((MaterialesBoutique)target).Aplicar();
        }
    }
}
#endif
