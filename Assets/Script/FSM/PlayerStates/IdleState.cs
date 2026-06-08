using UnityEngine;

public class IdleState : IState
{
	private ICharacter context;

	public IdleState(ICharacter context) => this.context = context;

	public void Enter()
	{
		context.Agent.ResetPath();
		context.Anim.CrossFade("Idle", 0.2f);
	}

	public void Update() { }
	public void Exit() { }
}