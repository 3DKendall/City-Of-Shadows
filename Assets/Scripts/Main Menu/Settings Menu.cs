using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class SettingsMenuV1 : MonoBehaviour
{
    // UI Elements
    public Dropdown resolutionDropdown;
    public Dropdown antiAliasingDropdown;
    public Slider renderScaleSlider;
    public Toggle vsyncToggle;
    public Dropdown shadowQualityDropdown;
    public Dropdown textureQualityDropdown;
    public Toggle motionBlurToggle;
    public Toggle depthOfFieldToggle;
    public Toggle rayTracingToggle;
    public Slider fovSlider;

    // Default values
    private int defaultVSync;
    private int defaultAA;
    private int defaultShadowQuality;
    private int defaultTextureQuality;
    private float defaultRenderScale;
    private bool defaultMotionBlur;
    private bool defaultDepthOfField;
    private bool defaultRayTracing;
    private float defaultFov;

    void Start()
    {
        // Save the current settings for reset purposes
        defaultVSync = QualitySettings.vSyncCount;
        defaultAA = QualitySettings.antiAliasing;
        defaultShadowQuality = QualitySettings.GetQualityLevel();
        defaultTextureQuality = QualitySettings.globalTextureMipmapLimit;
        defaultRenderScale = XRSettings.eyeTextureResolutionScale;
        defaultMotionBlur = motionBlurToggle.isOn;
        defaultDepthOfField = depthOfFieldToggle.isOn;
        defaultRayTracing = rayTracingToggle.isOn;
        defaultFov = fovSlider.value;

        // Set up UI elements based on current settings
        InitializeUI();
    }

    void InitializeUI()
    {
        // Set Resolution Dropdown
        resolutionDropdown.ClearOptions();
        List<string> resolutions = new List<string>();
        foreach (var res in Screen.resolutions)
        {
            resolutions.Add(res.ToString());
        }
        resolutionDropdown.AddOptions(resolutions);
        resolutionDropdown.value = resolutions.IndexOf(Screen.currentResolution.ToString());

        // Set Anti-Aliasing Dropdown
        antiAliasingDropdown.value = QualitySettings.antiAliasing;

        // Set Shadow Quality Dropdown
        shadowQualityDropdown.value = QualitySettings.shadowCascades;

        // Set Texture Quality Dropdown
        textureQualityDropdown.value = QualitySettings.globalTextureMipmapLimit;

        // Set Render Scale Slider
        renderScaleSlider.value = XRSettings.eyeTextureResolutionScale;

        // Set other settings like Motion Blur, Depth of Field, etc.
        motionBlurToggle.isOn = defaultMotionBlur;
        depthOfFieldToggle.isOn = defaultDepthOfField;
        rayTracingToggle.isOn = defaultRayTracing;

        // Set FOV slider
        fovSlider.value = defaultFov;
    }

    public void ApplySettings()
    {
        // Apply settings based on UI values

        // Resolution
        string resolution = resolutionDropdown.options[resolutionDropdown.value].text;
        string[] resParts = resolution.Split('x');
        int width = int.Parse(resParts[0]);
        int height = int.Parse(resParts[1]);
        Screen.SetResolution(width, height, Screen.fullScreen);

        // Anti-Aliasing
        QualitySettings.antiAliasing = antiAliasingDropdown.value;

        // Shadow Quality
        QualitySettings.SetQualityLevel(shadowQualityDropdown.value, true);

        // Texture Quality
        QualitySettings.globalTextureMipmapLimit = textureQualityDropdown.value;

        // Render Scale
        XRSettings.eyeTextureResolutionScale = renderScaleSlider.value;

        // V-Sync
        QualitySettings.vSyncCount = vsyncToggle.isOn ? 1 : 0;

        // Other Effects
        // Motion Blur
        // You can implement specific motion blur effects if using post-processing stack or other methods
        // Similar for depth of field, ray tracing, and other settings.

        // FOV
        Camera.main.fieldOfView = fovSlider.value;

        Debug.Log("Graphics settings applied.");
    }

    public void ResetSettings()
    {
        // Reset settings to default
        QualitySettings.vSyncCount = defaultVSync;
        QualitySettings.antiAliasing = defaultAA;
        QualitySettings.SetQualityLevel(defaultShadowQuality, true);
        QualitySettings.globalTextureMipmapLimit = defaultTextureQuality;
        XRSettings.eyeTextureResolutionScale = defaultRenderScale;
        motionBlurToggle.isOn = defaultMotionBlur;
        depthOfFieldToggle.isOn = defaultDepthOfField;
        rayTracingToggle.isOn = defaultRayTracing;
        fovSlider.value = defaultFov;

        // Reset Resolution
        string resolution = Screen.currentResolution.ToString();
        int resIndex = resolutionDropdown.options.FindIndex(option => option.text == resolution);
        resolutionDropdown.value = resIndex;

        Debug.Log("Graphics settings reset to default.");
    }
}