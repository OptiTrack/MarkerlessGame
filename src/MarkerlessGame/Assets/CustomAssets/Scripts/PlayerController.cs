using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator _anim;

    private void Awake()
    {
        _anim = gameObject.GetComponent<Animator>();
        if (_anim == null)
        {
            Debug.LogError("No animator found");
        }
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _anim.SetTrigger("LeftClick");
        } else
        {
            if (Input.GetMouseButtonDown(1))
            {
                _anim.SetTrigger("RightClick");
             }
        }
        if (Input.GetKey(KeyCode.Z))
        {
            _anim.SetBool("Block", true);
        } else
        {
            _anim.SetBool("Block", false);
        }
        if (Input.GetKey(KeyCode.Q))
        {
            _anim.SetBool("Low", true);
        } else
        {
            _anim.SetBool("Low", false);
        }
        if (Input.GetKey(KeyCode.E))
        {
            _anim.SetBool("Hook", true);
        }
        else
        {
            _anim.SetBool("Hook", false);
        }
        if (Input.GetKey(KeyCode.R))
        {
            _anim.SetBool("Upper", true);
        }
        else
        {
            _anim.SetBool("Upper", false);
        }
        if (Input.GetKey(KeyCode.T))
        {
            _anim.SetBool("Overhand", true);
        }
        else
        {
            _anim.SetBool("Overhand", false);
        }
        if (Input.GetKey(KeyCode.F))
        {
            _anim.SetBool("Haymaker", true);
        }
        else
        {
            _anim.SetBool("Haymaker", false);
        }
        if (Input.GetKey(KeyCode.X))
        {
            _anim.SetBool("Feint", true);
        }
        else
        {
            _anim.SetBool("Feint", false);
        }
        if (Input.GetKey(KeyCode.W))
        {
            _anim.SetBool("Roll", true);
        }
        else
        {
            _anim.SetBool("Roll", false);
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            _anim.SetBool("Slip", true);
        }
        else
        {
            _anim.SetBool("Slip", false);
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            _anim.SetTrigger("LeftDodge");
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            _anim.SetTrigger("RightDodge");
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            _anim.SetTrigger("Duck");
        }
        if (Input.GetKeyDown(KeyCode.Keypad1))
        {
            _anim.SetTrigger("Select1");
        }
        if (Input.GetKeyDown(KeyCode.Keypad2))
        {
            _anim.SetTrigger("Select2");
        }
        if (Input.GetKeyDown(KeyCode.Keypad3))
        {
            _anim.SetTrigger("Select3");
        }
        if (Input.GetKeyDown(KeyCode.Keypad4))
        {
            _anim.SetTrigger("Select4");
        }
        if (Input.GetKeyDown(KeyCode.Keypad5))
        {
            _anim.SetTrigger("Select5");
        }
        if (Input.GetKeyDown(KeyCode.Keypad6))
        {
            _anim.SetTrigger("Select6");
        }
        if (Input.GetKeyDown(KeyCode.Keypad7))
        {
            _anim.SetTrigger("Select7");
        }
        if (Input.GetKeyDown(KeyCode.Keypad8))
        {
            _anim.SetTrigger("Select8");
        }
        if (Input.GetKeyDown(KeyCode.Keypad9))
        {
            _anim.SetTrigger("Select9");
        }
    }
}
