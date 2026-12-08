using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectTPS.Test
{
    public class BootstrapSceneLoader : MonoBehaviour
    {
        [SerializeField] private int bootstrapSceneBuildIndex = 0;

        private void Start()
        {
            if (bootstrapSceneBuildIndex < 0 ||
                bootstrapSceneBuildIndex >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogError($"[BootstrapSceneLoader] Build index {bootstrapSceneBuildIndex} is not in the Build Profile scene list.", this);
                return;
            }

            if (SceneManager.GetSceneByBuildIndex(bootstrapSceneBuildIndex).isLoaded)
                return;

            SceneManager.LoadSceneAsync(bootstrapSceneBuildIndex, LoadSceneMode.Additive);
        }
    }
}
