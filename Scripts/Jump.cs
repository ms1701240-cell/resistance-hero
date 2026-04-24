using UnityEngine;
using UnityEngine.EventSystems;

public class JumpButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private SimpleInput.ButtonInput jump = new SimpleInput.ButtonInput("Jump");

    private void OnEnable()
    {
        jump.StartTracking(); // يبدأ يتابع الزر
    }

    private void OnDisable()
    {
        jump.StopTracking(); // يوقف المتابعة
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        jump.value = true; // اللاعب ضغط الزر
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        jump.value = false; // اللاعب ساب الزر
    }
}


