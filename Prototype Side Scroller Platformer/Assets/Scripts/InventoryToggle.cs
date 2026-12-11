using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    [SerializeField] private GameObject panel;

    private void Start()
    {
        panel.SetActive(false); // start closed
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            panel.SetActive(!panel.activeSelf);
            Debug.Log("I pressed. Panel is now " + (panel.activeSelf ? "open" : "closed"));
        }
    }
}