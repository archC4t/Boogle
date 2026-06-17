using UnityEngine;

//상태 인터페이스
public interface IState
{
	void Enter();
	void Update();
	void Exit();
}

public abstract class BaseFSM : MonoBehaviour
{
	protected IState currentState;

	protected virtual void Update()
	{
		currentState?.Update();
	}

	//상태 변화 함수
	public void ChangeState(IState newState)
	{
		currentState?.Exit();
		currentState = newState;
		currentState?.Enter();
	}

	public void LookAt(Vector3 target)
	{
		Vector3 direction = (target - transform.position).normalized;
		direction.y = 0;
		if(direction != Vector3.zero)
		{
			transform.rotation = Quaternion.LookRotation(direction);
		}
	}
}