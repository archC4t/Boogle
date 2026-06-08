using UnityEngine;
using UnityEngine.AI;

public interface ICharacter
{
	NavMeshAgent Agent { get; }
	Animator Anim { get; }

	Vector3 TargetPosition { get; }

	void LookAt(Vector3 target);
	void ChangeState(IState newState);

	IState IdleState { get; }
	IState MoveState { get; }
}