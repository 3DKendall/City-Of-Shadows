using UnityEngine;

public class VRUIUpdated : MonoBehaviour
{
    public GameObject statsCanvas; // Assign your stats canvas in the inspector
    public float rotationThreshold = 10f; // Threshold to account for slight deviations

    void Start()
    {
        if (statsCanvas != null)
        {
            statsCanvas.SetActive(false);
        }
    }

    void Update()
    {
        if (transform != null)
        {
            Vector3 rotationEulerAngles = transform.localEulerAngles; // Use localEulerAngles to get the relative rotation

            // Check if the left hand rotation matches any of the desired angles
            bool isLookingAtWatch = Mathf.Abs(rotationEulerAngles.x - 5.2f) < rotationThreshold ||
                                    Mathf.Abs(rotationEulerAngles.x - 97f) < rotationThreshold ||
                                    Mathf.Abs(rotationEulerAngles.x + 139f) < rotationThreshold;

            if (isLookingAtWatch)
            {
                statsCanvas.SetActive(true);
                // Adjust the canvas rotation to ensure it faces the player
                statsCanvas.transform.localRotation = Quaternion.Euler(new Vector3(0, 180, 0)); // Flip the canvas
            }
            else
            {
                statsCanvas.SetActive(false);
            }
        }

    }
}