using UnityEngine;
using System.Collections.Generic;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;
    public Dictionary<string, KeyCode> keys = new Dictionary<string, KeyCode>();

    void Awake()
    {
        if (instance == null) instance = this;
        else { Destroy(gameObject); return; }
        DontDestroyOnLoad(gameObject);

        // Default configuration (use English keys for clarity)
        keys.Add("MoveLeft", KeyCode.A);
        keys.Add("MoveRight", KeyCode.D);
        keys.Add("Jump", KeyCode.Space);
        keys.Add("Dash", KeyCode.LeftShift);
        keys.Add("Checkpoint", KeyCode.E);
        keys.Add("MeleeAttack", KeyCode.Mouse0);
        keys.Add("RangedAttack", KeyCode.Mouse1);
    }

    public bool GetKeyDown(string action)
    {
        if (string.IsNullOrEmpty(action))
            return false;

        if (!keys.TryGetValue(action, out KeyCode code))
            return false;

        return Input.GetKeyDown(code);
    }

    public bool GetKey(string action)
    {
        if (string.IsNullOrEmpty(action))
            return false;

        if (!keys.TryGetValue(action, out KeyCode code))
            return false;

        return Input.GetKey(code);
    }
}