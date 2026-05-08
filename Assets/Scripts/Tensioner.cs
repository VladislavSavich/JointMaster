using UnityEngine;

public class Tensioner : MonoBehaviour
{
    [SerializeField] private SpringJoint _spring;

    private float _maxSpringValue = 40f;
    private float _minSpringValue = 4f;

    public void SwitchSpringValue()
    {
        _spring.spring = _spring.spring == _maxSpringValue ? _minSpringValue : _maxSpringValue;
    }
}
