using System;
using UnityEngine;

namespace Input
{
    public class InputSystemSingleton
    {
        private static InputSystemSingleton _instance;
        public static InputSystemSingleton Instance => _instance ??= new InputSystemSingleton();
        
        public InputSystem InputSystem;

        InputSystemSingleton()
        {
            InputSystem = new InputSystem();
            InputSystem.Enable();
        }
    }
}