using UnityEngine;
using UnityEngine.UI;

public class StartButtonTest : MonoBehaviour
{
    void Start()
    {
        Button btn = GetComponent<Button>();

        if (btn == null)
        {
            Debug.LogError("StartButtonTest: No Button component found");
            return;
        }

        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(OnStartPressed);
        Debug.Log("StartButtonTest: Listener added");
    }

    private void OnStartPressed()
    {
        Debug.Log("Start button pressed");

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager.Instance is null");
            return;
        }

        GameManager.Instance.TransitionToPLAYING();
    }
}