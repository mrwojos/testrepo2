using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTA7
{
    internal static class InputManager
    {
        static KeyboardState keyboardState;
        static MouseState mouseState;

        /// <summary>
        /// Måte köras varje bild!
        /// </summary>
        public static void UpdateStates()
        {
            keyboardState = Keyboard.GetState();
            mouseState = Mouse.GetState();
        }

        public static KeyboardState KeyboardState
        {
            get { return keyboardState; }
        }

        public static MouseState MouseState
        {
            get { return mouseState; }
        }
    }
}
