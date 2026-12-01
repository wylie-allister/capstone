using UnityEngine;

enum MoveAxis
{
    X,
    Y,
    Z
}

public class MovingWall : MonoBehaviour
{
    private Vector3 _startPosition;

    [SerializeField] 
    private MoveAxis axis;

    [SerializeField] 
    private float moveSpeed;

    [SerializeField] 
    private float distance = 3.0f;

    private bool moveToggle = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        switch (axis)
        {
            case MoveAxis.X:
                Move(Vector3.right);
                break;
            case MoveAxis.Y:
                Move(Vector3.up);
                break;
            case MoveAxis.Z:
                Move(Vector3.forward);
                break;
        }
        
        
    }

    private void Move(Vector3 dir)
    {
        float offset = Mathf.Sin(Time.time * moveSpeed) * distance;
        
        transform.position = _startPosition + (dir * offset);
    }
}
