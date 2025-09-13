using UnityEngine;

public class turretController : MonoBehaviour
{
    public GameObject aimAt;
    public GameObject currentTarget;
    public float range = 10f;
    public float leaveRange = 15f;
    public float aimAtSpeed = 100f;
    public float fireRate = 1f;
    TurretProjectileModule turretProjectileModule;

    float countDownForNextBullet = 0f;
    private void Start()
    {
        turretProjectileModule = GetComponent<TurretProjectileModule>();
    }

    void Update()
    {
        findClosestEnemy();
        rechamberBullet();

        if (currentTarget == null) return;
        aimAtEnemy();
        checkIfTargetIsVaild();
        fire();
    }

    void aimAtEnemy()
    {
        aimAt.transform.position = Vector3.Lerp(aimAt.transform.position, new Vector3(currentTarget.transform.position.x, currentTarget.transform.position.y + 1, currentTarget.transform.position.z), aimAtSpeed * Time.deltaTime);
    }

    void findClosestEnemy()
    {
        if (currentTarget != null) return;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float minDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance < minDistance && distance <= range)
            {
                minDistance = distance;
                currentTarget = enemy;
            }
        }
    }

    void checkIfTargetIsVaild()
    {
        float distanceToTarget = Vector3.Distance(transform.position, currentTarget.transform.position);
        
        if(distanceToTarget > leaveRange) currentTarget = null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere (transform.position, leaveRange);
    }

    void rechamberBullet()
    {
        if(countDownForNextBullet > 0) countDownForNextBullet -= Time.deltaTime;
    }
    
    void fire()
    {
        if(countDownForNextBullet <= 0) 
        { 
            turretProjectileModule.Fire();
            countDownForNextBullet = 1 / fireRate;
        }
    }
}
