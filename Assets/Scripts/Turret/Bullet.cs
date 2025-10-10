using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 15f;
    public float deathRange = 0.5f;

    private Transform _enemy;
    private Vector2 _direction;

    void Update()
    {
        this.transform.position += (Vector3)_direction * speed * Time.deltaTime;
        if (_enemy != null)
        {
            var distance = Mathf.Sqrt(Mathf.Pow(_enemy.position.x - this.transform.position.x, 2) + Mathf.Pow(_enemy.position.y - this.transform.position.y, 2));
            if (distance < deathRange)
            {
                EnemyHealthBar health = _enemy.GetComponentInChildren<EnemyHealthBar>();
                if (health != null)
                {
                    health.TakeDamage();
                }
                Destroy(gameObject);
            }
        }
    }
    
    public void SetDirection(Vector2 dir)
    {
        _direction = dir.normalized;
    }
    
    public void SetTarget(Transform e)
    {
        _enemy = e;
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject); 
    }
}
