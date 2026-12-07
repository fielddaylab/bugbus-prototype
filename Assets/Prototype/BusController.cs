using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BusController : MonoBehaviour
{
    [SerializeField] private float m_Speed;
    [SerializeField] private float m_Handling;
    
    private Vector2 _velocity;
    private Vector2 _targetVector;
    private Vector2 _input;
    
    void Start()
    {
        
    }

    void Update()
    {
        _input.x = Input.GetAxis("Horizontal");
        _input.y = Input.GetAxis("Vertical");

        _targetVector = Vector2.ClampMagnitude(_input, 1f);

        float t = 1f - Mathf.Exp(-m_Handling * Time.deltaTime);
        _velocity = Vector3.Lerp(_velocity, _targetVector, t);

        transform.position += new Vector3(_velocity.x, _velocity.y, 0) * m_Speed * Time.deltaTime;
    }
}
