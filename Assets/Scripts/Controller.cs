using UnityEngine;

public class Controller : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Pusher _pusher;
    [SerializeField] private Tensioner _tensioner;
    [SerializeField] private BoxSpawner _spawner;

    private void Update()
    {
        if (_inputReader.GetIsPush())
            _pusher.Push();

        if (_inputReader.GetIsSpring())
            _tensioner.SwitchSpringValue();

        if (_inputReader.GetIsSpawn())
            _spawner.SpawnBox();
    }
}
