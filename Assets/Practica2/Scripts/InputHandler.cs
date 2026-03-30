using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class InputHandler : MonoBehaviour
{
    public Vector2 input { get; private set; }

    public float turn { get; private set; }

    public bool action { get; private set; }

    public bool jump { get; private set; }

    public bool injured { get; private set; }

    public void OnMove(InputAction.CallbackContext context)
    {
        //Vector2 of the axis X and Y from the keyboard
        input = context.ReadValue<Vector2>();
    }

    public void OnAction(InputAction.CallbackContext context)
    {   
        //True when action is being performed
        action = context.performed;
    }

    public void OnTurn(InputAction.CallbackContext context){
        //X value from the mouse
        turn = context.ReadValue<Vector2>().x;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        //True when jump is being performed
        jump = context.performed;
    }

    public void OnInjured(InputAction.CallbackContext context)
    {
        //True when inured is pressed
        injured = !injured;
    }
}