
using UnityEngine;
using UnityEngine.UI; // for Button

public class FlashlightToggle : MonoBehaviour
{
    [Header("Flashlight Settings")]
    public GameObject flashlightObject;     // The flashlight GameObject to enable/disable
    public KeyCode toggleKey = KeyCode.F;   // Optional keyboard shortcut

    [Header("UI Button (optional)")]
    public Button toggleButton;             // Drag your on-screen Button here

    private bool isOn = false;

    void Start()
    {
        if (flashlightObject == null)
        {
            Debug.LogWarning("Flashlight object not assigned! Please drag your flashlight GameObject here.");
            return;
        }

        // Make sure flashlight starts off
        flashlightObject.SetActive(isOn);

        // Auto-wire the UI button if one is assigned
        if (toggleButton != null)
            toggleButton.onClick.AddListener(ToggleFlashlight);
    }

    void OnDestroy()
    {
        // Clean up the listener to avoid leaks / duplicate calls
        if (toggleButton != null)
            toggleButton.onClick.RemoveListener(ToggleFlashlight);
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
            ToggleFlashlight();
    }

    // PUBLIC so the UI Button's OnClick() can call it
    public void ToggleFlashlight()
    {
        if (flashlightObject == null) return;

        isOn = !isOn;
        flashlightObject.SetActive(isOn);
    }
}