using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BoutiqueMainMenu))]
public class BoutiqueCreditsInspector : Editor
{
    public override void OnInspectorGUI()
    {
        var menu = (BoutiqueMainMenu)target;
        if (menu.contenido)
        {
            EditorGUILayout.LabelField("Texto de créditos", EditorStyles.boldLabel);
            if (Application.isPlaying)
                EditorGUILayout.HelpBox("Los cambios durante Play son temporales.", MessageType.Info);
            bool migrar = menu.UsarAnterior;
            string actual = migrar ? menu.textoCreditos : menu.contenido.text;
            EditorGUI.BeginChangeCheck();
            string nuevo = EditorGUILayout.TextArea(actual,EditorStyles.textArea,GUILayout.MinHeight(155));
            if (EditorGUI.EndChangeCheck())
                Guardar(menu,nuevo,!menu.HayDosVersiones);
            if (migrar)
            {
                EditorGUILayout.HelpBox("Se han recuperado los créditos del menú anterior.", MessageType.Info);
                if (GUILayout.Button("Pasar a TextMeshPro")) Guardar(menu,menu.textoCreditos,true);
            }
            else if (menu.HayDosVersiones)
            {
                EditorGUILayout.HelpBox("Hay dos versiones. El juego muestra el texto superior. Esta es la versión anterior de MenuPrincipal.", MessageType.Warning);
                EditorGUILayout.SelectableLabel(menu.textoCreditos,EditorStyles.textArea,GUILayout.MinHeight(110));
                if (GUILayout.Button("Conservar texto superior")) Guardar(menu,menu.contenido.text,true);
                if (GUILayout.Button("Usar versión anterior")) Guardar(menu,menu.textoCreditos,true);
            }
        }
        else EditorGUILayout.HelpBox("Asigna TextoCreditos en Contenido.", MessageType.Error);
        DrawDefaultInspector();
    }

    static void Guardar(BoutiqueMainMenu menu,string valor,bool resolver)
    {
        Undo.RecordObjects(new Object[]{menu,menu.contenido},"Editar créditos");
        menu.contenido.text = valor;
        if (resolver) menu.textoCreditos = BoutiqueMainMenu.Plantilla;
        EditorUtility.SetDirty(menu);
        EditorUtility.SetDirty(menu.contenido);
        if (!Application.isPlaying)
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(menu.gameObject.scene);
    }
}
