using UnityEngine;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using System.Collections.Generic;
using UnityEngine.UI;

public class GraphicsSettingsManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Dropdown qualityDropdown;
    public TMP_Dropdown antiAliasingDropdown;

    private Camera mainCamera;
    private HDAdditionalCameraData hdCameraData;

    void Start()
    {
        mainCamera = Camera.main;
        hdCameraData = mainCamera.GetComponent<HDAdditionalCameraData>();

        // Adding listeners to the dropdowns to handle value changes
        qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
        antiAliasingDropdown.onValueChanged.AddListener(OnAntiAliasingChanged);

        //LoadSettings();
    }

    // This method will be called when the Quality dropdown value is changed
    private void OnQualityChanged(int value)
    {
        ApplySettings();
    }

    // This method will be called when the Anti-Aliasing dropdown value is changed
    private void OnAntiAliasingChanged(int value)
    {
        ApplySettings();
    }

    public void ApplySettings()
    {
        // Quality Preset
        int qualityLevel = qualityDropdown.value;
        QualitySettings.SetQualityLevel(qualityLevel);
        PlayerPrefs.SetInt("Quality", qualityLevel);

        // Anti-Aliasing
        hdCameraData.antialiasing = (HDAdditionalCameraData.AntialiasingMode)antiAliasingDropdown.value;
        PlayerPrefs.SetInt("AntiAliasing", antiAliasingDropdown.value);

        PlayerPrefs.Save();
    }

    public void LoadSettings()
    {
        qualityDropdown.value = PlayerPrefs.GetInt("Quality", 2);
        antiAliasingDropdown.value = PlayerPrefs.GetInt("AntiAliasing", 0);

        ApplySettings();
    }
}
