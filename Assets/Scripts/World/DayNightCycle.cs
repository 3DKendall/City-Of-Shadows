using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Day-Night Cycle Settings")]
    public float dayLength = 600f; // Length of a full day in seconds
    [Range(0, 1)]
    public float timeOfDay; // The current time of day (0 = 6:00 AM, 1 = 6:00 AM next day)
    public float sunSpeed = 1f; // Speed at which the sun moves across the sky

    [Header("Lighting Settings")]
    public Light directionalLight; // Reference to the directional light (sun)
    public AnimationCurve intensityCurve; // Animation curve for controlling light intensity through the day

    [Header("Constant Sun Color")]
    public Color dayColor = Color.white; // Set the daylight color (e.g., white for neutral daylight)

    private void Start()
    {
        timeOfDay = 0.2510141f;

        // Ensure the directional light is assigned
        if (directionalLight == null)
        {
            directionalLight = GameObject.Find("Directional Light").GetComponent<Light>();
            if (directionalLight == null)
            {
                Debug.LogError("Directional Light not found! Please assign a Directional Light in the Inspector.");
            }
        }
    }

    private void Update()
    {
        // Update time of day based on day length and sun speed
        timeOfDay += (Time.deltaTime / dayLength) * sunSpeed;

        // Reset timeOfDay to loop the cycle after 1 (24-hour cycle)
        if (timeOfDay > 1)
        {
            timeOfDay = 0;
        }

        // Calculate the sun's rotation based on the time of day
        float sunRotation = timeOfDay * 360f;

        // Make sure the sun stays in the right rotation (no weird values)
        directionalLight.transform.rotation = Quaternion.Euler(sunRotation - 90f, 170f, 0);

        // Adjust light intensity based on the time of day using the intensity curve
        float lightIntensity = intensityCurve.Evaluate(timeOfDay);
        directionalLight.intensity = Mathf.Max(lightIntensity, 0.1f); // Prevent intensity from going to 0

        // Set the sun color to the constant daytime color (no change throughout the cycle)
        directionalLight.color = dayColor;
    }
}
