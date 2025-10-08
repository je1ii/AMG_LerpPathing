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
    
    void Update()
    {
        currentTime += Time.deltaTime;
        float normalTime = currentTime/timeToFinish;

        if (normalTime >= 1f)
        {
            Destroy(gameObject);
            return;
        }
        
        Vector3 position = GetPositionAtTime(currentTime);
        this.transform.position = position;
    }

    private Vector3 GetPositionAtTime(float time)
    {
        if(!start || !end) return transform.position;
        
        float startX = start.position.x;
        float endX = end.position.x;
        float totalX = endX - startX;

        float enterX = startX + totalX * enterDistance;
        float exitX = endX - totalX * exitDistance;
        
        float totalFlatTime = delayDown + delayUp;
        float curveDuration = timeToFinish - totalFlatTime;
        
        float x, y;
        if (curveDuration <= Mathf.Epsilon)
        {
            float flatTime = time / timeToFinish;
            x = Mathf.Lerp(startX, endX, flatTime);
            y = start.position.y;
        }
        else if (time < delayDown)
        {
            float flatTime = time / delayDown;
            
            x = Mathf.Lerp(startX, enterX, flatTime);
            y = start.position.y;
        }
        else if (time < delayDown + curveDuration)
        {
            float curveTime = (time - delayDown) / curveDuration;
            float totalDistanceX = end.position.x - start.position.x;
            
            x = Mathf.Lerp(enterX, exitX, curveTime);
            y = start.position.y + uDepth * Mathf.Sin(Mathf.PI * curveTime);
        }
        else
        {
            float flatTime = (time - delayDown - curveDuration) / delayUp;
            
            x = Mathf.Lerp(exitX, endX ,flatTime);
            y = start.position.y;
        }
        return new Vector3(x, y, start.position.z);
    }

    private void Reset()
    {
        currentTime = 0;
    }
}
