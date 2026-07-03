using UnityEngine;

[RequireComponent(typeof(Mover))]
public class NPC : MonoBehaviour
{
    [SerializeField] private float _minX = -10f;
    [SerializeField] private float _maxX = 10f;
    [SerializeField] private float _minZ = -10f;
    [SerializeField] private float _maxZ = 10f;
    [SerializeField] private float _reachDistance = 0.5f;

    private Mover _mover;
    private Vector3 _targetPoint;

    private void Awake()
    {
        _mover = GetComponent<Mover>();
    }

    private void Start()
    {
        GenerateNewTarget();
    }

    private void Update()
    {
        Vector3 direction = (_targetPoint - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, _targetPoint);

        if (distance <= _reachDistance)
        {
            GenerateNewTarget();
            direction = (_targetPoint - transform.position).normalized;
        }

        _mover.MoveWithGravity(direction);
    }

    private void GenerateNewTarget()
    {
        float randomX = Random.Range(_minX, _maxX);
        float randomZ = Random.Range(_minZ, _maxZ);
        
        _targetPoint = new Vector3(randomX, transform.position.y, randomZ);
    }
}