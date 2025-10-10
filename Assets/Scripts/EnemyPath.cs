using UnityEngine;
using UnityEngine.Serialization;

public class EnemyPath : MonoBehaviour
{
    [Header("Path")]
    public Transform start;
    public Transform end;
    public float uDepth = -4f;
    public float enterDistance = 0.3f;
    public float exitDistance = 0.3f;
    
    [Header("Timing")]
    public float timeToFinish = 15f;
    public float delayDown = 4f;
    public float delayUp = 4f;
    
    [SerializeField] private float currentTime = 0f;

    void Start()
    {
        start = GameObject.FindGameObjectWithTag("Start").transform;    
        end = GameObject.FindGameObjectWithTag("End").transform;
    }
    
    void Update()
    {
        currentTime += Time.deltaTime;
        var normalTime = currentTime/timeToFinish;

        if (normalTime >= 1f)
        {
            Destroy(gameObject);
            return;
        }
        
        var position = GetPositionAtTime(currentTime);
        this.transform.position = position;
    }

    private Vector3 GetPositionAtTime(float time)
    {
        if(!start || !end) return transform.position;
        
        var startX = start.position.x;
        var endX = end.position.x;
        var totalX = endX - startX;

        var enterX = startX + totalX * enterDistance;
        var exitX = endX - totalX * exitDistance;
        
        var totalFlatTime = delayDown + delayUp;
        var curveDuration = timeToFinish - totalFlatTime;
        
        float x, y;
        if (curveDuration <= Mathf.Epsilon)
        {
            var moveTime = time / timeToFinish;
            x = Mathf.Lerp(startX, endX, moveTime);
            y = start.position.y;
        }
        else if (time < delayDown)
        {
            var flatTime = time / delayDown;
            
            x = Mathf.Lerp(startX, enterX, flatTime);
            y = start.position.y;
        }
        else if (time < delayDown + curveDuration)
        {
            var curveTime = (time - delayDown) / curveDuration;
            var totalDistanceX = end.position.x - start.position.x;
            
            x = Mathf.Lerp(enterX, exitX, curveTime);
            y = start.position.y + uDepth * Mathf.Sin(Mathf.PI * curveTime);
        }
        else
        {
            var flatTime = (time - delayDown - curveDuration) / delayUp;
            
            x = Mathf.Lerp(exitX, endX ,flatTime);
            y = start.position.y;
        }
        return new Vector3(x, y, start.position.z);
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}
