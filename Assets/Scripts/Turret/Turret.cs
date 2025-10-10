using UnityEngine;
using System.Threading.Tasks;

public class Turret : MonoBehaviour
{
    public float rotSpeed = 4.5f;
    public float fireRange = 4f;
    public float fireInterval = 2.5f;

    [SerializeField] private Transform target;
    public GameObject bulletPrefab;

    private bool _isFiring = false;
    private bool _stopFiring = false;

    void Update()
    {
        FindTarget();
        
        if (target == null) return;

        // rotation logic
        var direction = target.position - transform.position;
        direction.Normalize();
        var targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        var currentAngle = transform.eulerAngles.z;
        var newAngle = Mathf.LerpAngle(currentAngle, targetAngle, rotSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, newAngle);

        // range check
        var distance = Vector3.Distance(target.position, transform.position);

        if (distance < fireRange)
        {
            if (!_isFiring)
            {
                _isFiring = true;
                _stopFiring = false;
                _ = FireLoop(); // fire without blocking main thread
            }
        }
        else
        {
            _stopFiring = true;
        }
    }
    
    private void FindTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0)
        {
            target = null;
            return;
        }

        Transform closest = null;
        var shortestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            var distance = Mathf.Sqrt(Mathf.Pow(enemy.transform.position.x - this.transform.position.x, 2) + Mathf.Pow(enemy.transform.position.y - this.transform.position.y, 2));
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                closest = enemy.transform;
            }
        }

        // only target enemies within range
        if (closest != null && shortestDistance <= fireRange * 1.5f)
            target = closest;
        else
            target = null;
    }

    private async Task FireLoop()
    {
        while (!_stopFiring)
        {
            FireBullet();
            await Task.Delay((int)(fireInterval * 1000));
        }

        // reset flag when loop ends
        _isFiring = false;
    }

    private void FireBullet()
    {
        if (target == null) return;

        Vector2 dir = target.position - transform.position;
        GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
        bullet.GetComponent<Bullet>().SetDirection(dir);
        bullet.GetComponent<Bullet>().SetTarget(target);
    }
}
