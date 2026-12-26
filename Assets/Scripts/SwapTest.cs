using UnityEngine;

public class SwapTest : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L)) LevelLoader.Instance.GoTo("Level_Lava");
        if (Input.GetKeyDown(KeyCode.R)) LevelLoader.Instance.Retry();
    }
}