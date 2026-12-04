using System.Collections;
using UnityEngine;

public class EnemyNavAgent : Entity
{
	private NavMeshAgent mNavMeshAgent;

	private Transform mTarget;

	private Transform mTransform;

	private float mStartTime;

	private new void Start()
	{
		mStartTime = Time.time;
		mNavMeshAgent = GetComponent<NavMeshAgent>();
		mNavMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
		mNavMeshAgent.speed = Random.Range(0.7f, 1.5f);
		mTarget = GameObject.FindGameObjectWithTag("Player").transform;
		mTransform = GetComponent<Rigidbody>().transform;
		StartJob(Navigate());
	}

	private IEnumerator Navigate()
	{
		while (true)
		{
			mNavMeshAgent.SetDestination(mTarget.position);
			yield return new WaitForSeconds(Random.Range(0.7f, 1.5f));
		}
	}
}
