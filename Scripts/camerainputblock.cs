using UnityEngine;
using UnityEngine.EventSystems;

public class CameraInputBlocker : MonoBehaviour
{
    void Update()
    {
        // لو فيه لمسة على UI → امنع تحريك الكاميرا
        if (Input.touchCount > 0 && EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
        {
            Cinemachine.CinemachineCore.GetInputAxis = IgnoreInput;
        }
        else if (EventSystem.current.IsPointerOverGameObject())
        {
            Cinemachine.CinemachineCore.GetInputAxis = IgnoreInput;
        }
        else
        {
            Cinemachine.CinemachineCore.GetInputAxis = UnityEngine.Input.GetAxis;
        }
    }

    private float IgnoreInput(string axisName)
    {
        return 0f; // ما يتحركش
    }
}
