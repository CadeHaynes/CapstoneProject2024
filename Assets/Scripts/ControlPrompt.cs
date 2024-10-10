using UnityEngine;

public class ControlPrompt : MonoBehaviour
{
    [SerializeField] private GameObject _leftControls;
    [SerializeField] private GameObject _rightControls;

    public void RemoveLeftControls()
    {
        _leftControls.SetActive(false);
    }

    public void RemoveRightControls()
    {
        _rightControls.SetActive(false);
    }
}