using UnityEngine;
using UnityEngine.Serialization;

public class EnemyPath : MonoBehaviour
{
    [Header("Path")]
    public Transform start; // start point
    public Transform end; // end point
    public float uDepth = -4f; // how deep the u shape
    public float enterDistance = 0.3f; // how far the enemy moves forward before down (in percent)
    public float exitDistance = 0.3f; // how far the enemy moves forward after up (in percent)
    
    [Header("Timing")]
    public float timeToFinish = 15f; // total time for the enemy to finish the path
    public float delayDown = 4f; // how long to move flat before going down
    public float delayUp = 4f; // how long to move flat before going up
    
    [SerializeField] private float currentTime = 0f; // tracks enemy how far it is

    void Start()
    {
        // find the start and end of the path
        start = GameObject.FindGameObjectWithTag("Start").transform;    
        end = GameObject.FindGameObjectWithTag("End").transform;
    }
    
    void Update()
    {
        currentTime += Time.deltaTime;
        var normalTime = currentTime/timeToFinish;

        // once reached the end, enemy will disappear
        if (normalTime >= 1f)
        {
            Destroy(gameObject);
            return;
        }
        
        // calculates current position and moves enemy
        var position = GetPositionAtTime(currentTime);
        this.transform.position = position;
    }

    private Vector3 GetPositionAtTime(float time)
    {
        if(!start || !end) return transform.position;
        
        // defines x positions
        var startX = start.position.x;
        var endX = end.position.x;
        var totalX = endX - startX;
        
        // finds the enterDistance and exitDistance
        var enterX = startX + totalX * enterDistance;
        var exitX = endX - totalX * exitDistance;
        
        // determines the duration of the curve
        var totalFlatTime = delayDown + delayUp;
        var curveDuration = timeToFinish - totalFlatTime;
        
        float x, y;
        if (curveDuration <= Mathf.Epsilon) // move straight if no curve
        {
            var moveTime = time / timeToFinish;
            x = Mathf.Lerp(startX, endX, moveTime);
            y = start.position.y;
        }
        else if (time < delayDown) // starts moving forward 
        {
            var flatTime = time / delayDown;
            
            x = Mathf.Lerp(startX, enterX, flatTime);
            y = start.position.y;
        }
        else if (time < delayDown + curveDuration) // after moving forward, proceed with curve
        {
            var curveTime = (time - delayDown) / curveDuration;
            var totalDistanceX = end.position.x - start.position.x;
            
            x = Mathf.Lerp(enterX, exitX, curveTime);
            y = start.position.y + uDepth * Mathf.Sin(Mathf.PI * curveTime);
        }
        else // after curve, move forward until the end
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
