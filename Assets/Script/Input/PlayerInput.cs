using Input;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
[CreateAssetMenu(fileName = "Player Input")]
public class PlayerInput : ScriptableObject, InputActions.IGamePlayActions
{
    public event UnityAction<Vector2> onMove;

    public event UnityAction onStopMove;
    public event UnityAction onDodge;
    public event UnityAction onMeleeAttack;
    public event UnityAction onCollect;
    public event UnityAction onFunction;
    InputActions inputActions;

    private void OnEnable()
    {
        inputActions = new InputActions();
        inputActions.GamePlay.SetCallbacks(this);
    }
    public void EnableGamePlayInput()
    {
        SwitchActionMap(inputActions.GamePlay);//启用GamePlay动作表
    }
    //切换动作表
    private void SwitchActionMap(InputActionMap actionMap)
    {
        inputActions.Disable();
        actionMap.Enable();
    }
    //禁用所有动作表
    public void DisableAllInputs()
    {
        inputActions.Disable();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)//持续按下
        { 
            onMove?.Invoke(context.ReadValue<Vector2>());
        }
        if (context.canceled)//松开
        {
            onStopMove?.Invoke();
        }

        //switch (context.phase)
        //{
        //    case InputActionPhase.Started://按下的那一刻
        //        break;
        //    case InputActionPhase.Performed://持续按下
        //        break;
        //    case InputActionPhase.Canceled://松开
        //        break;
        //}
    }
    public void OnDodge(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            onDodge?.Invoke();
        }
    }

    public void OnMeleeAttack(InputAction.CallbackContext context)
    {
        if (context.started)
        { 
            onMeleeAttack?.Invoke();
        }
    }
    public void OnCollect(InputAction.CallbackContext context)
    {
        if (context.started)
        { 
            onCollect?.Invoke();
        }
    }

    public void OnFunction(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            onFunction?.Invoke();
            Debug.Log(11);
        }
    }
}
