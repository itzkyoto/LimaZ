using UnityEngine;

public class Target : MonoBehaviour
{
    public float Speed;
    public GameObject target;
    public float radiusattack;
    public float radiusMovement;
    public bool AttackMode = false;


    public float timeToChangeMode =3;
    public float currentTime = 0;

    void Start()
    {
        
    }

    void Update()
    {
       
        ChangeMode();

    }
    public void ChangeMode()
    {
        currentTime += Time.deltaTime;
        if (currentTime > timeToChangeMode)
        {
            AttackMode = !AttackMode;  
            currentTime = 0;
        }
        if (AttackMode == false)
        {
            FollowTarget();
        }
        else
        {
            AvoidTarget();
        }

    }

    public void FollowTarget()
    {
       
        Vector3 direction = (target.transform.position - transform.position).normalized;
        if (Vector3.Distance(transform.position, target.transform.position) < radiusMovement)
        {
            if (Vector3.Distance(transform.position, target.transform.position) < radiusattack)
            {
            
                Debug.Log("ven maldito");
                if (direction == target.transform.position )
                {
                    direction = (target.transform.position + transform.position).normalized;
                }            
            }
            else
            {
                transform.position += direction * Speed * Time.deltaTime;
            }
        }
    
    
    
    }
    public void AvoidTarget()
    {
        

        Vector3 dir = (target.transform.position - transform.position ).normalized;

        if (Vector3.Distance(transform.position, target.transform.position) < radiusMovement)
        {
            transform.position += -dir * Speed * Time.deltaTime;
        }
    }



}
