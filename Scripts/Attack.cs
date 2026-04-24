using UnityEngine;
using UnityEngine.EventSystems;

public class AttackButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private SimpleInput.ButtonInput attack = new SimpleInput.ButtonInput("Attack");

    private void OnEnable()
    {
        attack.StartTracking(); // يبدأ يتابع الزر
    }

    private void OnDisable()
    {
        attack.StopTracking(); // يوقف المتابعة
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        attack.value = true; // اللاعب ضغط زر الهجوم
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        attack.value = false; // اللاعب ساب زر الهجوم
    }
}

