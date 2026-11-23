using System.Collections.Generic;
using System.IO;
using SSW.Core.Audio;
using SSW.PixelUI;
using SSW.Title;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace SSW.EditorTools.Title
{
    public static class TitleSceneBuilder
    {
        private const string ScenePath = "Assets/SSW/Scenes/Title.unity";
        private const string ThemePath = "Assets/SSW/Data/PixelTheme.asset";
        private const string MixerPath = "Assets/SSW/Audio/GameAudio.mixer";

        [MenuItem("SSW/Build/Title Scene")]
        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject root = new GameObject("TitleApp");
            SynthUiSoundPlayer sound = root.AddComponent<SynthUiSoundPlayer>();
            TitleApp app = root.AddComponent<TitleApp>();
            AudioMixer mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);

            SerializedObject fields = new SerializedObject(app);
            fields.FindProperty("theme").objectReferenceValue = AssetDatabase.LoadAssetAtPath<PixelTheme>(ThemePath);
            fields.FindProperty("mixer").objectReferenceValue = mixer;
            fields.FindProperty("sfxGroup").objectReferenceValue = FindGroup(mixer, "SFX");
            fields.FindProperty("musicGroup").objectReferenceValue = FindGroup(mixer, "Music");
            fields.FindProperty("soundPlayer").objectReferenceValue = sound;
            fields.ApplyModifiedPropertiesWithoutUndo();

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                throw new IOException("Failed to save scene: " + ScenePath);
            }

            RegisterInBuild();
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

            throw new System.InvalidOperationException("Mixer group not found: " + name);
        }

        private static void RegisterInBuild()
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
            foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
            {
                if (existing.path != ScenePath && File.Exists(existing.path))
                {
                    scenes.Add(existing);
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
