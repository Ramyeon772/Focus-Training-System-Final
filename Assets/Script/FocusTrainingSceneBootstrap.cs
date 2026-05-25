using UnityEngine;
using UnityEngine.SceneManagement;

public static class FocusTrainingSceneBootstrap
{
    private const string BootstrapName = "RuntimeMiniGameBootstrap";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Bootstrap(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Bootstrap(scene);
    }

    private static void Bootstrap(Scene scene)
    {
        if (GameObject.Find(BootstrapName) != null)
        {
            return;
        }

        GameObject runner = new GameObject(BootstrapName);

        switch (scene.name)
        {
            case "InGameScene1":
                runner.AddComponent<SelectiveAttentionGame>();
                break;
            case "InGameScene2":
                runner.AddComponent<SustainedAttentionGame>();
                break;
            case "InGameScene3":
                runner.AddComponent<SequenceMemoryGame>();
                break;
            case "RankingScene":
                runner.AddComponent<FocusTrainingRecordView>();
                break;
            default:
                Object.Destroy(runner);
                break;
        }
    }
}
