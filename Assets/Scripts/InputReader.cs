using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const KeyCode PushKey = KeyCode.Space;
    private const KeyCode SpringKey = KeyCode.V;
    private const KeyCode SpawnKey = KeyCode.S;

    private bool _isPush;
    private bool _isSpring;
    private bool _isSpawn;

    private void Update()
    {
        if (Input.GetKeyDown(PushKey))
            _isPush = true;

        if (Input.GetKeyDown(SpringKey))
            _isSpring = true;

        if (Input.GetKeyDown(SpawnKey))
            _isSpawn = true;
    }

    public bool GetIsPush() => GetBoolAsTrigger(ref _isPush);
    public bool GetIsSpring() => GetBoolAsTrigger(ref _isSpring);
    public bool GetIsSpawn() => GetBoolAsTrigger(ref _isSpawn);

    private bool GetBoolAsTrigger(ref bool value)
    {
        bool localValue = value;
        value = false;
        return localValue;
    }
}
