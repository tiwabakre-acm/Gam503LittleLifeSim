using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private Camera camera1;
    [SerializeField] private Camera camera2;
    
    private int currentCameraIndex = 0;
    
    void Start()
    {
        if (camera1 != null && camera2 != null)
        {
            camera1.enabled = true;
            camera2.enabled = false;
        }
    }

    public void SwitchCamera()
    {
        if (camera1 == null || camera2 == null) return;
        
        currentCameraIndex = (currentCameraIndex + 1) % 2;
        
        if (currentCameraIndex == 0)
        {
            camera1.enabled = true;
            camera2.enabled = false;
        }
        else
        {
            camera1.enabled = false;
            camera2.enabled = true;
        }
    }
}
