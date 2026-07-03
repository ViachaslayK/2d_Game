using UnityEngine;

public class MoveEnemy : MonoBehaviour
{
    [SerializeField] private float speed;

    public Transform[] positions;
    private int _randomPos;
    private float _waitTime;
    private float _startWaitTime;

    void Start()
    {
        _waitTime = _startWaitTime;
        _randomPos = Random.Range(0, positions.Length);
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, positions[_randomPos].position, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, positions[_randomPos].position) < 0.2f)
        {
            if (_waitTime <= 0)
            {
                _waitTime = _startWaitTime;
                _randomPos = Random.Range(0, positions.Length);
            }
            else
            {
                _waitTime -= Time.deltaTime;
            }
        }
    }
}
