using UnityEngine;
using UnityEngine.Events;

public class SpeedrunButton : MonoBehaviour
{
    [SerializeField] UnityEvent action;

    private void OnMouseDown()
    {
        action.Invoke();
    }
}
