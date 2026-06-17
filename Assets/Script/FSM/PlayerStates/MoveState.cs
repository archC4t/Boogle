using UnityEngine;

public class MoveState : IState
{
	private ICharacter context;

	public MoveState(ICharacter context) => this.context = context;

	public void Enter()
	{
		//Debug.Log(context.Agent.transform.gameObject.name);
		context.LookAt(context.TargetPosition); // 즉시 회전
		context.Agent.SetDestination(context.TargetPosition); 
		context.Anim.CrossFade("Move", 0.1f);
	}

	public void Update()
	{
		context.Agent.SetDestination(context.TargetPosition);

		// 다음 꺾이는 지점 바라보기
		if (context.Agent.path.corners.Length >= 2)
		{
			Vector3 targetDir = (context.Agent.path.corners[1] - context.Agent.transform.position).normalized;
			targetDir.y = 0;

			if (targetDir != Vector3.zero)
			{
				context.Agent.transform.rotation = Quaternion.Slerp(
					context.Agent.transform.rotation,
					Quaternion.LookRotation(targetDir),
					Time.deltaTime * 10f);
			}
		}

		// 목적지 도착 체크
		if (!context.Agent.pathPending && context.Agent.remainingDistance <= context.Agent.stoppingDistance)
		{
			//context.ChangeState(context.IdleState);
			if (context is PlayerController)
			{
				context.ChangeState(context.IdleState);
			}
		}
	}


	public void Exit() {  }
}
