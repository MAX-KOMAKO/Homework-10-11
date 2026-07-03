using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _rotationSpeed = 10f;

    private CharacterController _controller;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    public void Move(Vector3 direction)
    {
        if (direction.magnitude > 0.1f)
        {
            Vector3 motion = direction.normalized * _speed * Time.deltaTime;
            _controller.Move(motion);

            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }
    }

    public void MoveWithGravity(Vector3 direction)
    {
        if (direction.magnitude > 0.1f)
        {
            Vector3 motion = direction.normalized * _speed * Time.deltaTime;
            motion.y += Physics.gravity.y * Time.deltaTime;
            _controller.Move(motion);

            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }
    }
}