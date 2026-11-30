
using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MicroShift.EditorTools
{
    /// <summary>
    /// 批量替换场景和 Prefab 中的 Legacy Text、TextMesh 与 TextMesh Pro 字体。
    /// </summary>
    public sealed class FontReplacementTool : EditorWindow
    {
        private const string UndoName = "批量替换字体";

        private enum ReplaceScope
        {
            OpenScenes,
            Selection,
            EntireProject
        }

        [SerializeField] private Font legacyFont;
        [SerializeField] private TMP_FontAsset tmpFont;
        [SerializeField] private bool replaceUiText = true;
        [SerializeField] private bool replaceTextMesh = true;
        [SerializeField] private bool replaceTextMeshPro = true;

        private Vector2 scrollPosition;
        private string lastResult;

        [MenuItem("Tools/字体替换")]
        public static void OpenWindow()
        {
            FontReplacementTool window = GetWindow<FontReplacementTool>("字体替换");
            window.minSize = new Vector2(430f, 390f);
            window.Show();
        }

        private void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            EditorGUILayout.LabelField("目标字体", EditorStyles.boldLabel);
            legacyFont = (Font)EditorGUILayout.ObjectField(
                new GUIContent("Legacy Text 字体", "用于 UnityEngine.UI.Text 和 UnityEngine.TextMesh"),
                legacyFont,
                typeof(Font),
                false);

            tmpFont = (TMP_FontAsset)EditorGUILayout.ObjectField(
                new GUIContent("TMP 字体资产", "用于 TextMeshProUGUI、TextMeshPro 和 TMP_Text"),
                tmpFont,
                typeof(TMP_FontAsset),
                false);

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("处理的组件", EditorStyles.boldLabel);
            replaceUiText = EditorGUILayout.ToggleLeft("UI Text", replaceUiText);
            replaceTextMesh = EditorGUILayout.ToggleLeft("3D TextMesh", replaceTextMesh);
            replaceTextMeshPro = EditorGUILayout.ToggleLeft("TextMesh Pro", replaceTextMeshPro);

            EditorGUILayout.Space(8f);
            EditorGUILayout.HelpBox(
                "当前选择：只处理 Project 窗口中选择的 .unity、.prefab 或文件夹，也支持处理 Hierarchy 中选中的对象。\n" +
                "整个项目：扫描 Assets 下所有场景和 Prefab，执行前会要求确认。",
                MessageType.Info);

            bool unavailable = EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode;
            using (new EditorGUI.DisabledScope(unavailable))
            {
                if (GUILayout.Button("替换当前打开的场景", GUILayout.Height(32f)))
                {
                    Run(ReplaceScope.OpenScenes);
                }

                if (GUILayout.Button("替换当前选择", GUILayout.Height(32f)))
                {
                    Run(ReplaceScope.Selection);
                }

                if (GUILayout.Button("替换整个项目", GUILayout.Height(32f)))
                {
                    Run(ReplaceScope.EntireProject);
                }
            }

            if (unavailable)
            {
                EditorGUILayout.HelpBox("退出 Play Mode 后才能修改并保存场景和 Prefab。", MessageType.Warning);
            }

            if (!string.IsNullOrEmpty(lastResult))
            {
                EditorGUILayout.Space(8f);
                EditorGUILayout.LabelField("上次执行结果", EditorStyles.boldLabel);
                EditorGUILayout.HelpBox(lastResult, MessageType.None);
            }

            EditorGUILayout.EndScrollView();
        }

        private void Run(ReplaceScope scope)
        {
            if (!ValidateSettings(scope))
            {
                return;
            }

            if (scope == ReplaceScope.EntireProject &&
                !EditorUtility.DisplayDialog(
                    "替换整个项目",
                    "将修改 Assets 下所有场景和 Prefab 中的文本组件，并立即保存。是否继续？",
                    "继续替换",
                    "取消"))
            {
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            ReplaceResult result = new ReplaceResult();

            try
            {
                switch (scope)
                {
                    case ReplaceScope.OpenScenes:
                        ReplaceOpenScenes(result);
                        break;

                    case ReplaceScope.Selection:
                        ReplaceSelection(result);
                        break;

                    case ReplaceScope.EntireProject:
                        ReplaceAssetPaths(FindTargetAssets(new[] { "Assets" }), result);
                        break;
                }
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                result.Warnings.Add("执行过程中出现异常，请查看 Console。");
            }
            finally
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            lastResult = BuildResultMessage(result);
            Debug.Log("[字体替换] " + lastResult);
            ShowNotification(new GUIContent(
                result.TotalAssignments > 0
                    ? $"已替换 {result.TotalAssignments} 个文本组件"
                    : "没有需要替换的文本组件"));
            Repaint();
        }

        private bool ValidateSettings(ReplaceScope scope)
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                lastResult = "请先退出 Play Mode。";
                Repaint();
                return false;
            }

            if (!replaceUiText && !replaceTextMesh && !replaceTextMeshPro)
            {
                lastResult = "请至少勾选一种要处理的文本组件。";
                Repaint();
                return false;
            }

            bool needsLegacyFont = replaceUiText || replaceTextMesh;
            if (needsLegacyFont && legacyFont == null)
            {
                lastResult = "请先指定 Legacy Text 字体（通常是 .ttf 或 .otf 文件）。";
                Repaint();
                return false;
            }

            if (replaceTextMeshPro && tmpFont == null)
            {
                lastResult = "请先指定 TMP 字体资产（通常是 .asset 的 TMP_FontAsset）。";
                Repaint();
                return false;
            }

            if (scope == ReplaceScope.Selection &&
                Selection.objects.Length == 0 &&
                Selection.gameObjects.Length == 0)
            {
                lastResult = "当前没有选中任何资源或对象。";
                Repaint();
                return false;
            }

            return true;
        }

        private void ReplaceOpenScenes(ReplaceResult result)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded)
                {
                    ReplaceScene(scene, result);
                }
            }
        }

        private void ReplaceSelection(ReplaceResult result)
        {
            HashSet<string> folders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> assets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<Scene> selectedObjectScenes = new HashSet<Scene>();

            foreach (Object selectedObject in Selection.objects)
            {
                string path = AssetDatabase.GetAssetPath(selectedObject);
                if (string.IsNullOrEmpty(path))
                {
                    continue;
                }

                if (AssetDatabase.IsValidFolder(path))
                {
                    folders.Add(path);
                }
                else if (IsSceneOrPrefab(path))
                {
                    assets.Add(path);
                }
            }

            if (folders.Count > 0)
            {
                assets.UnionWith(FindTargetAssets(folders));
            }

            foreach (GameObject selectedGameObject in Selection.gameObjects)
            {
                if (selectedGameObject == null)
                {
                    continue;
                }

                string assetPath = AssetDatabase.GetAssetPath(selectedGameObject);
                if (!string.IsNullOrEmpty(assetPath))
                {
                    // Prefab 资源交给 PrefabUtility 处理，避免只修改当前内存实例。
                    if (assetPath.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                    {
                        assets.Add(assetPath);
                    }

                    continue;
                }

                Scene scene = selectedGameObject.scene;
                if (!scene.IsValid() || !scene.isLoaded)
                {
                    continue;
                }

                int previousCount = result.TotalAssignments;
                ReplaceInHierarchy(selectedGameObject, true, result);
                if (result.TotalAssignments > previousCount)
                {
                    selectedObjectScenes.Add(scene);
                }
            }

            foreach (Scene scene in selectedObjectScenes)
            {
                SaveScene(scene);
            }

            ReplaceAssetPaths(assets, result);

            if (assets.Count == 0 && selectedObjectScenes.Count == 0)
            {
                result.Warnings.Add("当前选择中没有可处理的 Scene、Prefab、文件夹或场景对象。");
            }
        }

        private void ReplaceAssetPaths(IEnumerable<string> assetPaths, ReplaceResult result)
        {
            foreach (string path in assetPaths)
            {
                result.AssetsScanned++;

                try
                {
                    if (path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                    {
                        ReplacePrefab(path, result);
                    }
                    else if (path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                    {
                        ReplaceScenePath(path, result);
                    }
                }
                catch (Exception exception)
                {
                    result.Warnings.Add($"{path}: {exception.Message}");
                    Debug.LogException(exception);
                }
            }
        }

        private void ReplacePrefab(string path, ReplaceResult result)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                int previousCount = result.TotalAssignments;
                ReplaceInHierarchy(root, false, result);
                if (result.TotalAssignments == previousCount)
                {
                    return;
                }

                bool saved = false;
                PrefabUtility.SaveAsPrefabAsset(root, path, out saved);
                if (!saved)
                {
                    throw new InvalidOperationException("Prefab 保存失败。");
                }

                result.ModifiedAssets.Add(path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private void ReplaceScenePath(string path, ReplaceResult result)
        {
            Scene scene = EditorSceneManager.GetSceneByPath(path);
            bool openedByTool = !scene.IsValid() || !scene.isLoaded;

            if (openedByTool)
            {
                scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            }

            try
            {
                if (ReplaceScene(scene, result))
                {
                    result.ModifiedAssets.Add(path);
                }
            }
            finally
            {
                if (openedByTool && scene.IsValid() && scene.isLoaded)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }

        private bool ReplaceScene(Scene scene, ReplaceResult result)
        {
            int previousCount = result.TotalAssignments;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                ReplaceInHierarchy(root, true, result);
            }

            if (result.TotalAssignments == previousCount)
            {
                return false;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            SaveScene(scene);
            return true;
        }

        private void ReplaceInHierarchy(GameObject root, bool recordUndo, ReplaceResult result)
        {
            if (root == null)
            {
                return;
            }

            if (replaceUiText)
            {
                foreach (Text text in root.GetComponentsInChildren<Text>(true))
                {
                    if (text.font == legacyFont)
                    {
                        continue;
                    }

                    if (recordUndo)
                    {
                        Undo.RecordObject(text, UndoName);
                    }

                    text.font = legacyFont;
                    EditorUtility.SetDirty(text);
                    result.UiTextCount++;
                }
            }

            if (replaceTextMesh)
            {
                foreach (TextMesh textMesh in root.GetComponentsInChildren<TextMesh>(true))
                {
                    if (textMesh.font == legacyFont)
                    {
                        continue;
                    }

                    if (recordUndo)
                    {
                        Undo.RecordObject(textMesh, UndoName);
                    }

                    textMesh.font = legacyFont;
                    EditorUtility.SetDirty(textMesh);
                    result.TextMeshCount++;
                }
            }

            if (replaceTextMeshPro)
            {
                foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
                {
                    if (text.font == tmpFont)
                    {
                        continue;
                    }

                    if (recordUndo)
                    {
                        Undo.RecordObject(text, UndoName);
                    }

                    text.font = tmpFont;
                    EditorUtility.SetDirty(text);
                    result.TmpCount++;
                }
            }
        }

        private static void SaveScene(Scene scene)
        {
            bool saved = string.IsNullOrEmpty(scene.path)
                ? EditorSceneManager.SaveScene(scene)
                : EditorSceneManager.SaveScene(scene, scene.path);

            if (!saved)
            {
                throw new InvalidOperationException($"场景保存失败：{scene.name}");
            }
        }

        private static HashSet<string> FindTargetAssets(IEnumerable<string> folders)
        {
            string[] searchFolders = new List<string>(folders).ToArray();
            HashSet<string> paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", searchFolders))
            {
                paths.Add(AssetDatabase.GUIDToAssetPath(guid));
            }

            foreach (string guid in AssetDatabase.FindAssets("t:Scene", searchFolders))
            {
                paths.Add(AssetDatabase.GUIDToAssetPath(guid));
            }

            return paths;
        }

        private static bool IsSceneOrPrefab(string path)
        {
            return path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase) ||
                   path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase);
        }

        private static string BuildResultMessage(ReplaceResult result)
        {
            string message =
                $"扫描 {result.AssetsScanned} 个 Scene/Prefab，修改 {result.ModifiedAssets.Count} 个资源。\n" +
                $"UI Text：{result.UiTextCount} 个\n" +
                $"3D TextMesh：{result.TextMeshCount} 个\n" +
                $"TextMesh Pro：{result.TmpCount} 个";

            if (result.Warnings.Count > 0)
            {
                message += "\n\n警告：\n" + string.Join("\n", result.Warnings);
            }

            return message;
        }

        private sealed class ReplaceResult
        {
            public int AssetsScanned;
            public int UiTextCount;
            public int TextMeshCount;
            public int TmpCount;

            public int TotalAssignments => UiTextCount + TextMeshCount + TmpCount;

            public readonly HashSet<string> ModifiedAssets =
                new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            public readonly List<string> Warnings = new List<string>();
        }
    }
}
