using UnityEngine;

public class Introskip : MonoBehaviour
{
    void Update()
    {
        if (GameManager.Instance.controls.FindAction("Interact").WasPressedThisFrame())
        {
            GameManager.Instance.LoadGameScene("LevelsMenu0");
        }
    }
}
