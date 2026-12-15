using RPGM.Core;
using RPGM.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RPGM.UI
{
    /// Sends user input to the correct control systems.
    public class InputController : MonoBehaviour
    {
        public float stepSize = 0.1f;
        GameModel model = Schedule.GetModel<GameModel>();

        public enum State
        {
            CharacterControl,
            DialogControl,
            Pause
        }

        public State state;

        public void ChangeState(State state) => this.state = state;

        void Update()
        {
            switch (state)
            {
                case State.CharacterControl:
                    CharacterControl();
                    break;
                case State.DialogControl:
                    DialogControl();
                    break;
            }
        }

        void DialogControl()
        {
            if (model.dialog == null) return;

            if (Input.GetKeyDown(KeyCode.LeftArrow))
                model.dialog.FocusButton(-1);
            else if (Input.GetKeyDown(KeyCode.RightArrow))
                model.dialog.FocusButton(+1);
            if (Input.GetKeyDown(KeyCode.Space))
                model.dialog.SelectActiveButton();
        }

        void CharacterControl()
        {
            if (Keyboard.current.upArrowKey.isPressed || Keyboard.current[Key.W].isPressed)
                model.player.nextMoveCommand = Vector3.up * stepSize;
            else if (Keyboard.current.downArrowKey.isPressed || Keyboard.current[Key.S].isPressed)
                model.player.nextMoveCommand = Vector3.down * stepSize;
            else if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current[Key.A].isPressed)
                model.player.nextMoveCommand = Vector3.left * stepSize;
            else if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current[Key.D].isPressed)
                model.player.nextMoveCommand = Vector3.right * stepSize;
            else
                model.player.nextMoveCommand = Vector3.zero;
        }

    }
}