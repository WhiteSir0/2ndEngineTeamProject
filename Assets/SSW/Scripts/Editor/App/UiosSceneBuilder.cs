using System;
using System.Collections.Generic;
using System.IO;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace SSW.EditorTools.App
{
    public static class UiosSceneBuilder
    {
        public const string ScenesFolder = "Assets/SSW/Scenes";
        private const string ThemePath = "Assets/SSW/Data/PixelTheme.asset";
        private const string MixerPath = "Assets/SSW/Audio/GameAudio.mixer";
        private static readonly string[] BuildOrder = { "Title", "Tutorial", "UserSelect", "Stage" };

        public static void Build<TApp>(string sceneName, Action<SerializedObject> wireExtras = null) where TApp : MonoBehaviour
        {
            string scenePath = ScenePath(sceneName);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject root = new GameObject(typeof(TApp).Name);
            SynthUiSoundPlayer sound = root.AddComponent<SynthUiSoundPlayer>();
            TApp app = root.AddComponent<TApp>();
            AudioMixer mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);

            SerializedObject fields = new SerializedObject(app);
            fields.FindProperty("assets.theme").objectReferenceValue = AssetDatabase.LoadAssetAtPath<PixelTheme>(ThemePath);
            fields.FindProperty("assets.mixer").objectReferenceValue = mixer;
            fields.FindProperty("assets.sfxGroup").objectReferenceValue = FindGroup(mixer, "SFX");
            fields.FindProperty("assets.musicGroup").objectReferenceValue = FindGroup(mixer, "Music");
            fields.FindProperty("soundPlayer").objectReferenceValue = sound;
            wireExtras?.Invoke(fields);
            fields.ApplyModifiedPropertiesWithoutUndo();

            Directory.CreateDirectory(ScenesFolder);
            if (!EditorSceneManager.SaveScene(scene, scenePath))
            {
                throw new IOException("Failed to save scene: " + scenePath);
            }

            RegisterInBuild(scenePath);
        }

        public static string ScenePath(string sceneName)
        {
            return ScenesFolder + "/" + sceneName + ".unity";
        }

        private static AudioMixerGroup FindGroup(AudioMixer mixer, string name)
        {
            foreach (AudioMixerGroup group in mixer.FindMatchingGroups(name))
            {
                if (group.name == name)
                {
                    return group;
                }
            }

            throw new InvalidOperationException("Mixer group not found: " + name);
        }

        private static void RegisterInBuild(string scenePath)
        {
            List<EditorBuildSettingsScene> ordered = new List<EditorBuildSettingsScene>();
            List<EditorBuildSettingsScene> others = new List<EditorBuildSettingsScene>();
            HashSet<string> seen = new HashSet<string>();
            foreach (string name in BuildOrder)
            {
                string path = ScenePath(name);
                if (File.Exists(path) && seen.Add(path))
                {
                    ordered.Add(new EditorBuildSettingsScene(path, true));
                }
            }

            foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
            {
                if (File.Exists(existing.path) && seen.Add(existing.path))
                {
                    others.Add(existing);
                }
            }

            if (seen.Add(scenePath))
            {
                ordered.Add(new EditorBuildSettingsScene(scenePath, true));
            }

            ordered.AddRange(others);
            EditorBuildSettings.scenes = ordered.ToArray();
        }
    }
}
