using UnityEngine;
using UnityEngine.UI;

public class ButtonTest : MonoBehaviour
{
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            Debug.Log("Button pressed");
            GameManager.Instance.TransitionToSCANNING();
            GameManager.Instance.TransitionToPLAYING();
        });
    }
}