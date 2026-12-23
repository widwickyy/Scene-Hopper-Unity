using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SceneSwitcher
{
    /// <summary>
    /// Loads scenes from game scripts. Pass a constant from the generated SceneNames class,
    /// or any scene name or path that is in Build Settings.
    /// </summary>
    public static class SceneLoader
    {
        /// <summary>
        /// Replace all loaded scenes with this scene.
        /// </summary>
        public static void Load(string scene)
        {
            if (CanLoad(scene)) SceneManager.LoadScene(scene);
        }
        
        /// <summary>
        /// Replace all loaded scenes with this scene, loading in the background.
        /// </summary>
        /// <param name="scene">Scene name or path.</param>
        /// <param name="onProgress">Called every frame with 0 to 1 until the new scene activates.</param>
        /// <param name="onComplete">Called after the new scene activates. Objects of the old scene are already destroyed.</param>
        /// <returns>The load operation, or null if the scene cannot be loaded.</returns>
        public static AsyncOperation LoadAsync(string scene, Action<float> onProgress = null, Action onComplete = null)
        {
            if (!CanLoad(scene)) return null;
            
            var operation = SceneManager.LoadSceneAsync(scene);
            if (operation == null) return null;
            
            if (onComplete != null) operation.completed += _ => onComplete();
            if (onProgress != null) ReportProgress(operation, onProgress);
            return operation;
        }
        
        /// <summary>
        /// Load this scene alongside the scenes that are already loaded.
        /// </summary>
        public static void LoadAdditive(string scene)
        {
            if (CanLoad(scene)) SceneManager.LoadScene(scene, LoadSceneMode.Additive);
        }
        
        /// <summary>
        /// Unload a loaded scene.
        /// </summary>
        /// <returns>The unload operation, or null if the scene cannot be unloaded.</returns>
        public static AsyncOperation Unload(string scene)
        {
            var loaded = !string.IsNullOrEmpty(scene) && scene.EndsWith(".unity", StringComparison.OrdinalIgnoreCase)
                ? SceneManager.GetSceneByPath(scene)
                : SceneManager.GetSceneByName(scene);
            
            if (!loaded.isLoaded)
            {
                Debug.LogError($"[Scene Switcher] Cannot unload '{scene}': the scene is not loaded");
                return null;
            }
            
            return SceneManager.UnloadSceneAsync(loaded);
        }
        
        /// <summary>
        /// Load the active scene again.
        /// </summary>
        public static void Reload() => Load(SceneManager.GetActiveScene().path);
        
        /// <summary>
        /// Load the scene after the active one in Build Settings.
        /// </summary>
        public static void LoadNext() => LoadByOffset(1);
        
        /// <summary>
        /// Load the scene before the active one in Build Settings.
        /// </summary>
        public static void LoadPrevious() => LoadByOffset(-1);
        
        private static void LoadByOffset(int offset)
        {
            var active = SceneManager.GetActiveScene();
            var index = active.buildIndex + offset;
            
            // buildIndex is negative or past the end when the active scene is not in Build Settings
            if (active.buildIndex < 0 || active.buildIndex >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogWarning($"[Scene Switcher] Active scene '{active.name}' is not in Build Settings");
                return;
            }
            
            // The editor adds an entry without a path when Play Mode starts through playModeStartScene
            if (index < 0 || index >= SceneManager.sceneCountInBuildSettings ||
                string.IsNullOrEmpty(SceneUtility.GetScenePathByBuildIndex(index)))
            {
                Debug.LogWarning($"[Scene Switcher] No scene {(offset > 0 ? "after" : "before")} '{active.name}' in Build Settings");
                return;
            }
            
            SceneManager.LoadScene(index);
        }
        
        private static bool CanLoad(string scene)
        {
            if (!string.IsNullOrEmpty(scene) &&
                (SceneUtility.GetBuildIndexByScenePath(scene) >= 0 || Application.CanStreamedLevelBeLoaded(scene)))
            {
                return true;
            }
            
            Debug.LogError($"[Scene Switcher] Cannot load '{scene}': add the scene to Build Settings and enable it");
            return false;
        }
        
        private static async void ReportProgress(AsyncOperation operation, Action<float> onProgress)
        {
            // No call after isDone: UI from the old scene is destroyed by then
            while (!operation.isDone && Application.isPlaying)
            {
                // Unity stops at 0.9 until the scene activates
                onProgress(Mathf.Clamp01(operation.progress / 0.9f));
                await Task.Yield();
            }
        }
    }
}
