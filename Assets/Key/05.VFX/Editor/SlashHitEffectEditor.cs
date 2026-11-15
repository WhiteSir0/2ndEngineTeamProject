using System.IO;
using Key.VFX;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Key.VFXEditor {
    [CustomEditor(typeof(SlashHitEffect))]
    public class SlashHitEffectEditor : Editor {
        private bool _previewing;
        private double _previewStartedAt;
        private float _previewTime;

        private void OnEnable() {
            EditorApplication.update += TickPreview;
        }

        private void OnDisable() {
            EditorApplication.update -= TickPreview;
            if (!Application.isPlaying && target != null) ((SlashHitEffect)target).Stop();
        }

        public override void OnInspectorGUI() {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            if (Application.isPlaying) {
                if (GUILayout.Button("Play Effect")) ((SlashHitEffect)target).Play();
                return;
            }
            if (GUILayout.Button(_previewing ? "Stop Preview" : "Preview Effect")) {
                _previewing = !_previewing;
                _previewStartedAt = EditorApplication.timeSinceStartup;
                if (!_previewing) ((SlashHitEffect)target).Stop();
            }
            EditorGUI.BeginChangeCheck();
            _previewTime = EditorGUILayout.Slider("Preview Time", _previewTime, 0f, 0.8f);
            if (EditorGUI.EndChangeCheck()) {
                _previewing = false;
                ((SlashHitEffect)target).PreviewAt(_previewTime);
                SceneView.RepaintAll();
                EditorApplication.QueuePlayerLoopUpdate();
            }
        }

        private void TickPreview() {
            if (!_previewing || Application.isPlaying || target == null) return;
            _previewTime = (float)((EditorApplication.timeSinceStartup - _previewStartedAt) % 1.25);
            ((SlashHitEffect)target).PreviewAt(_previewTime);
            SceneView.RepaintAll();
            EditorApplication.QueuePlayerLoopUpdate();
            Repaint();
        }
    }

    public static class SlashHitEffectSetup {
        private const string _folder = "Assets/Key/05.VFX";
        private const string _scenePath = "Assets/Key/01.Scenes/KeyTestScene.unity";

        [MenuItem("Tools/Key VFX/Create Slash Hit Demo")]
        public static void Build() {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != _scenePath) scene = EditorSceneManager.OpenScene(_scenePath);
            if (GameObject.Find("Slash Hit Demo") != null) {
                CreateArc("SlashArc", 1.65f, 0.48f);
                CreateArc("EchoArc", 1.4f, 0.16f);
                AssetDatabase.SaveAssets();
                CapturePreview();
                return;
            }
            Directory.CreateDirectory(_folder + "/Materials");
            Directory.CreateDirectory(_folder + "/Meshes");
            AssetDatabase.Refresh();
            Shader shader = Shader.Find("Key/VFX/SlashHit2D");
            if (shader == null) throw new System.InvalidOperationException("SlashHit2D shader was not imported.");
            var slashMaterial = CreateMaterial("Slash", shader, 0f);
            var flashMaterial = CreateMaterial("Flash", shader, 1f);
            var ringMaterial = CreateMaterial("Ring", shader, 2f);
            var sparkMaterial = CreateMaterial("Spark", shader, 3f);
            sparkMaterial.SetColor("_Color", new Color(2f, 2f, 2f, 1f));
            var slashMesh = CreateArc("SlashArc", 1.65f, 0.48f);
            var echoMesh = CreateArc("EchoArc", 1.4f, 0.16f);
            var quad = CreateQuad();

            var root = new GameObject("Slash Hit Demo");
            Undo.RegisterCreatedObjectUndo(root, "Create Slash Hit Demo");
            var swing = new GameObject("Swing").transform;
            swing.SetParent(root.transform, false);
            swing.localRotation = Quaternion.Euler(0f, 0f, -12f);
            var slash = CreateSurface("Slash", swing, slashMesh, slashMaterial, 105);
            var echo = CreateSurface("Afterimage", swing, echoMesh, slashMaterial, 104);
            var flash = CreateSurface("Impact Flash", swing, quad, flashMaterial, 110);
            flash.transform.localRotation = Quaternion.Euler(0f, 0f, 18f);
            var ring = CreateSurface("Shock Ring", swing, quad, ringMaterial, 106);
            var sparks = CreateSparks(swing, sparkMaterial);
            var effect = root.AddComponent<SlashHitEffect>();
            var data = new SerializedObject(effect);
            data.FindProperty("_swingRoot").objectReferenceValue = swing;
            data.FindProperty("_slash").objectReferenceValue = slash;
            data.FindProperty("_echo").objectReferenceValue = echo;
            data.FindProperty("_flash").objectReferenceValue = flash;
            data.FindProperty("_ring").objectReferenceValue = ring;
            data.FindProperty("_sparks").objectReferenceValue = sparks;
            data.ApplyModifiedPropertiesWithoutUndo();
            effect.PreviewAt(0.14f);
            PrefabUtility.SaveAsPrefabAsset(root, _folder + "/SlashHitEffect.prefab");
            Object.DestroyImmediate(root);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(
                AssetDatabase.LoadAssetAtPath<GameObject>(_folder + "/SlashHitEffect.prefab"), scene);
            instance.name = "Slash Hit Demo";
            instance.transform.position = new Vector3(2.7f, 0f, 0f);
            instance.GetComponent<SlashHitEffect>().PreviewAt(0.14f);
            ConfigureCamera();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = instance;
            Debug.Log("SLASH_HIT_SETUP_OK: " + scene.path);
            CapturePreview();
        }

        private static Material CreateMaterial(string name, Shader shader, float mode) {
            string path = _folder + "/Materials/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) {
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetFloat("_Mode", mode);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Mesh CreateArc(string name, float radius, float width) {
            string path = _folder + "/Meshes/" + name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            const int segments = 96;
            var vertices = new Vector3[(segments + 1) * 2];
            var uv = new Vector2[vertices.Length];
            var colors = new Color[vertices.Length];
            var indices = new int[segments * 6];
            for (int i = 0; i <= segments; i++) {
                float t = (float)i / segments;
                float angle = Mathf.Lerp(160f, -50f, t) * Mathf.Deg2Rad;
                float taper = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * Mathf.PI)), 0.7f);
                for (int side = 0; side < 2; side++) {
                    int index = i * 2 + side;
                    float r = radius + (side - 0.5f) * width * taper;
                    vertices[index] = new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r * 0.78f, 0f);
                    uv[index] = new Vector2(t, side);
                    colors[index] = Color.white;
                }
                if (i == segments) continue;
                int v = i * 2;
                int k = i * 6;
                indices[k] = v;
                indices[k + 1] = v + 1;
                indices[k + 2] = v + 2;
                indices[k + 3] = v + 1;
                indices[k + 4] = v + 3;
                indices[k + 5] = v + 2;
            }
            var mesh = existing != null ? existing : new Mesh { name = name };
            mesh.Clear();
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.colors = colors;
            mesh.triangles = indices;
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            if (existing == null) AssetDatabase.CreateAsset(mesh, path);
            else EditorUtility.SetDirty(mesh);
            return mesh;
        }

        private static Mesh CreateQuad() {
            string path = _folder + "/Meshes/EffectQuad.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;
            var mesh = new Mesh {
                name = "EffectQuad",
                vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(-0.5f, 0.5f),
                    new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f) },
                uv = new[] { Vector2.zero, Vector2.up, Vector2.right, Vector2.one },
                colors = new[] { Color.white, Color.white, Color.white, Color.white },
                triangles = new[] { 0, 1, 2, 1, 3, 2 }
            };
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static MeshRenderer CreateSurface(string name, Transform parent, Mesh mesh, Material material, int order) {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = order;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return renderer;
        }

        private static ParticleSystem CreateSparks(Transform parent, Material material) {
            var go = new GameObject("Hit Sparks", typeof(ParticleSystem));
            go.transform.SetParent(parent, false);
            var particles = go.GetComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.loop = false;
            main.playOnAwake = false;
            main.duration = 0.6f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.useUnscaledTime = true;
            main.maxParticles = 128;
            main.gravityModifier = 0.45f;
            var emission = particles.emission;
            emission.enabled = false;
            var shape = particles.shape;
            shape.enabled = false;
            var color = particles.colorOverLifetime;
            color.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.35f), new GradientAlphaKey(0f, 1f) });
            color.color = gradient;
            var size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 4f;
            renderer.velocityScale = 0.025f;
            renderer.cameraVelocityScale = 0f;
            renderer.sortingOrder = 108;
            renderer.maxParticleSize = 0.15f;
            return particles;
        }

        private static void ConfigureCamera() {
            var camera = Camera.main;
            if (camera != null) {
                camera.allowHDR = true;
                camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                EditorUtility.SetDirty(camera);
            }
        }

        [MenuItem("Tools/Key VFX/Capture Slash Hit Preview")]
        public static void CapturePreview() {
            var effect = Object.FindFirstObjectByType<SlashHitEffect>();
            var camera = Camera.main;
            if (effect == null || camera == null) throw new System.InvalidOperationException("Open the demo scene first.");
            Directory.CreateDirectory("Library/SlashHitPreview");
            var previous = camera.targetTexture;
            var previousActive = RenderTexture.active;
            var texture = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGBHalf);
            var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            try {
                camera.targetTexture = texture;
                float[] times = { 0.06f, 0.14f, 0.24f, 0.42f };
                foreach (float time in times) {
                    effect.PreviewAt(time);
                    camera.Render();
                    RenderTexture.active = texture;
                    image.ReadPixels(new Rect(0f, 0f, 1280f, 720f), 0, 0);
                    image.Apply();
                    File.WriteAllBytes("Library/SlashHitPreview/frame-" + Mathf.RoundToInt(time * 1000f) + ".png", image.EncodeToPNG());
                }
                var errors = ShaderUtil.GetShaderMessages(Shader.Find("Key/VFX/SlashHit2D"));
                foreach (var error in errors) Debug.Log("SLASH_SHADER: " + error.severity + " " + error.message);
                Debug.Log("SLASH_HIT_CAPTURE_OK: " + errors.Length + " shader messages; 4 frames rendered.");
            } finally {
                camera.targetTexture = previous;
                RenderTexture.active = previousActive;
                texture.Release();
                Object.DestroyImmediate(texture);
                Object.DestroyImmediate(image);
                effect.PreviewAt(0.14f);
            }
        }
    }
}
