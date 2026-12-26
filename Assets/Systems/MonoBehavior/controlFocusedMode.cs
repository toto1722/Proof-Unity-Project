using UnityEngine;

public class controlFocusedMode : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        toggleFocusedMode(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void toggleFocusedMode(bool toggle)
    {
        if (toggle)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
