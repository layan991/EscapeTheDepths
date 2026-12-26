using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance;
    public Rigidbody2D player;
    public string firstLevel = "Level_Water";

    private string currentLevel;
    private bool isLoading;

    void Awake() { Instance = this; }
    void Start() { GoTo(firstLevel); }

    public void GoTo(string level)
    {
        if (!isLoading) StartCoroutine(SwitchTo(level));
    }

    public void Retry() { GoTo(currentLevel); }

    IEnumerator SwitchTo(string level)
    {
        isLoading = true;
        player.simulated = false;   // don't fall while loading

        if (currentLevel != null)
            yield return SceneManager.UnloadSceneAsync(currentLevel);

        yield return SceneManager.LoadSceneAsync(level, LoadSceneMode.Additive);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(level));
        currentLevel = level;

        Transform spawn = GameObject.FindWithTag(Tags.SpawnPoint).transform;
        player.transform.position = spawn.position;
        player.simulated = true;
        player.linearVelocity = Vector2.zero;

        Health health = player.GetComponent<Health>();
        if (health != null) health.Refill();

        isLoading = false;
    }
}