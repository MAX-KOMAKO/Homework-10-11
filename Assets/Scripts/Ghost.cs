using UnityEngine;

[RequireComponent(typeof(Mover))]
public class Ghost : MonoBehaviour
{
    private const string HORIZONTAL_AXIS = "Horizontal";
    private const string VERTICAL_AXIS = "Vertical";

    private Mover _mover;
    private Vector3 _movement;

    private void Awake()
    {
        _mover = GetComponent<Mover>();
    }

    private void Update()
    {
        float horizontal = Input.GetAxis(HORIZONTAL_AXIS);
        float vertical = Input.GetAxis(VERTICAL_AXIS);
        
        _movement = new Vector3(horizontal, 0f, vertical);

        _mover.Move(_movement);
    }
}