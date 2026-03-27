using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum InputTypeMove
{
    Right,
    Left,
    Up,
    Dash
}
public enum InputTypeSkill
{
    Skill_A,
    Skill_B,
    Nomal_Attack
}

public class InputController : MonoBehaviour
{
    public static InputController instance;



    private PlayerMovement movement;


    private void Awake()
    {

        if(instance && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void Start()
    {
        CharacterController.instance.ChangedCharacter += ChangedCharacter;
        //joystick.OnExitJoystick += OnExitJoystick;
    }

    void Update()
    {
        //CheckJoystickMove();
        if(Input.GetKeyDown(KeyCode.LeftArrow))
        {
            movement?.ChangeDirect(-1);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            movement?.ChangeDirect(1);
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            movement?.JumpF();
        }

        if (Input.GetKeyUp(KeyCode.LeftArrow))
        {
            movement?.ReleaseDirection(-1);
        }

        if (Input.GetKeyUp(KeyCode.RightArrow))
        {
            movement?.ReleaseDirection(1);
        }
    }


    private void ChangedCharacter(Character character)
    {
        movement = character?.GetComponent<PlayerMovement>();
    }


    public void OnMoveInput(InputTypeMove ip_move)
    {
        switch(ip_move)
        {
            case InputTypeMove.Left:
                {
                    movement?.ChangeDirect(-1);
                    break;
                }
            case InputTypeMove.Right:
                {
                    movement?.ChangeDirect(1);
                    break;
                }
            case InputTypeMove.Up:
                {
                    movement?.JumpF();
                    break;
                }
            case InputTypeMove.Dash:
                {
                    break;
                }

            default:
                {
                    break;

                }
        }
    }
    public void OnExitMoveInput(InputTypeMove ip_move)
    {
        switch (ip_move)
        {
            case InputTypeMove.Left:
                {
                    movement?.ReleaseDirection(-1);
                    break;
                }
            case InputTypeMove.Right:
                {
                    movement?.ReleaseDirection(1);
                    break;
                }
            case InputTypeMove.Up:
                {
                    break;
                }
            case InputTypeMove.Dash:
                {
                    break;
                }

            default:
                {
                    break;

                }
        }
    }
    public void OnSkillInput(InputTypeSkill ip_skill)
    {
        switch (ip_skill)
        {
            case InputTypeSkill.Skill_A:
                {
                    SkillController.instance.UseSkillA();
                    break;
                }
            case InputTypeSkill.Skill_B:
                {
                    SkillController.instance.UseSkillB();
                    break;
                }
            case InputTypeSkill.Nomal_Attack:
                {
                    SkillController.instance.UseAttackNomal();
                    break;
                }
            default:
                {
                    break;
                }
        }
    }

    public void OnExitSkillInput(InputTypeSkill ip_skill)
    {
        switch (ip_skill)
        {
            case InputTypeSkill.Skill_A:
                {
                    break;
                }
            case InputTypeSkill.Skill_B:
                {
                    break;
                }
            case InputTypeSkill.Nomal_Attack:
                {
                    break;
                }
            default:
                {
                    break;
                }
        }
    }

    #region Old Code
    //private void CheckJoystickMove()
    //{
    //    Vector2 input = new Vector2(joystick.Horizontal, joystick.Vertical);
    //    movement?.SetInputF(input);
    //}

    //private void OnExitJoystick()
    //{
    //    movement?.OnExitJoystick();
    //}

    #endregion
}