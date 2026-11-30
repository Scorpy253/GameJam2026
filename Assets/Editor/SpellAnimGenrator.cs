using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class SpellAnimGenerator : EditorWindow
{
    private string spellName = "";
    private string animsFolder = "Assets/Resources/Animations/IndividualAnims";
    private string overrideFolder = "Assets/Resources/Animations/EveryOverride";
    private string prefabFolder = "Assets/Resources/SpellPrefabs";
    private RuntimeAnimatorController mainController;

    [MenuItem("Tools/Spell Setup Generator")]
    public static void ShowWindow()
    {
        GetWindow<SpellAnimGenerator>("Spell Setup Generator");
    }

    private void OnGUI()
    {
        spellName = EditorGUILayout.TextField("Spell Name", spellName);
        animsFolder = EditorGUILayout.TextField("Anims Folder", animsFolder);
        overrideFolder = EditorGUILayout.TextField("Override Folder", overrideFolder);
        prefabFolder = EditorGUILayout.TextField("Prefab Folder", prefabFolder);
        mainController = (RuntimeAnimatorController)EditorGUILayout.ObjectField(
            "Main Controller", mainController, typeof(RuntimeAnimatorController), false);

        EditorGUILayout.Space(12);
        GUI.enabled = !string.IsNullOrWhiteSpace(spellName) && mainController != null;
        if (GUILayout.Button($"Create {spellName}", GUILayout.Height(34)))
        {
            Generate();
        }
        GUI.enabled = true;
    }

    private void Generate()
    {
        string cleanName = spellName.Trim();
        string cleanAnimsFolder = animsFolder.TrimEnd('/');
        string cleanOverrideFolder = overrideFolder.TrimEnd('/');
        string cleanPrefabFolder = prefabFolder.TrimEnd('/');

        // 1 & 2. Create AnimatorOverrideController with Main Controller attached
        AnimatorOverrideController overrideCtrl = new AnimatorOverrideController(mainController);
        overrideCtrl.name = $"{cleanName}_Override";

        var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>(overrideCtrl.overridesCount);
        overrideCtrl.GetOverrides(overrides);

        // 3. Create {SpellName}{State}.anim directly inside animsFolder and attach to override
        for (int i = 0; i < overrides.Count; i++)
        {
            AnimationClip originalClip = overrides[i].Key;
            if (originalClip == null) continue;

            string stateName = originalClip.name;
            AnimationClip newClip = new AnimationClip();
            string clipPath = $"{cleanAnimsFolder}/{cleanName}{stateName}.anim";
            AssetDatabase.CreateAsset(newClip, clipPath);

            overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(originalClip, newClip);
        }

        overrideCtrl.ApplyOverrides(overrides);
        AssetDatabase.CreateAsset(overrideCtrl, $"{cleanOverrideFolder}/{cleanName}.overrideController");

        // 4. Create root object with SpriteRenderer, Animator (referencing override), AudioSource, and non-looping ParticleSystem child
        GameObject root = new GameObject(cleanName);
        root.AddComponent<SpriteRenderer>();

        Animator anim = root.AddComponent<Animator>();
        anim.runtimeAnimatorController = overrideCtrl;

        root.AddComponent<AudioSource>();

        GameObject particleChild = new GameObject($"{cleanName}_Particles");
        particleChild.transform.SetParent(root.transform, false);
        ParticleSystem ps = particleChild.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = false;

        string prefabPath = $"{cleanPrefabFolder}/{cleanName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        DestroyImmediate(root);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath));
    }
}