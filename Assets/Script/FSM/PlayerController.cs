using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public enum TauntSlot { Q = 0, W = 1, E = 2, R = 3 }

public class PlayerController : BaseFSM, ICharacter
{
	[Header("Settings")]
	public PlayerStats stats;

	public NavMeshAgent Agent { get; private set; }
	public Animator Anim { get; private set; }
	public AnimatorOverrideController OverrideAnim { get; private set; }

	public Vector3 TargetPosition => MouseWorldPosition;
	private Vector3 MouseWorldPosition;

	public TauntSlot CurrentTauntSlot { get; private set; }

	public IState IdleState { get; private set; }
	public IState MoveState { get; private set; }
	public IState DashState { get; private set; }
	public IState ProvokeState { get; private set; }

	public float CurrentEnergy { get; set; }

	[HideInInspector] public float lastDashTime;

	void Awake()
	{
		Agent = GetComponent<NavMeshAgent>();
		Anim = GetComponent<Animator>();

		OverrideAnim = Anim.runtimeAnimatorController as AnimatorOverrideController;
		if (OverrideAnim == null)
		{
			OverrideAnim = new AnimatorOverrideController(Anim.runtimeAnimatorController);
			Anim.runtimeAnimatorController = OverrideAnim;
		}

		Agent.speed = stats.moveSpeed;
		Agent.updateRotation = false;

		IdleState = new IdleState(this);
		MoveState = new MoveState(this);
		DashState = new PlayerDashState(this);
		ProvokeState = new PlayerProvokeState(this);

		CurrentEnergy = 0f;

		ChangeState(IdleState);
	}

	// PlayerInputSystem에서 우클릭 입력 -> 호출
	public void OnMove(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			GetMouseWorldPosition();
			ChangeState(MoveState);
		}
	}
	
	// PlayerInputSystem에서 스페이스바 입력 -> 호출
	public void OnDash(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			if (currentState == DashState || Time.time < lastDashTime + stats.dashCooldown)
				return;

			GetMouseWorldPosition();
			ChangeState(DashState);
		}
	}

	public void OnTauntQ(InputAction.CallbackContext context) => TryTaunt(context, TauntSlot.Q);
	public void OnTauntW(InputAction.CallbackContext context) => TryTaunt(context, TauntSlot.W);
	public void OnTauntE(InputAction.CallbackContext context) => TryTaunt(context, TauntSlot.E);
	public void OnTauntR(InputAction.CallbackContext context) => TryTaunt(context, TauntSlot.R);
	private void TryTaunt(InputAction.CallbackContext context, TauntSlot slot)
	{
		if (context.performed)
		{
			CurrentTauntSlot = slot;
			ChangeState(ProvokeState); // 춤추기 상태 진입
		}
	}


	// 마우스의 좌표를 구하는 함수
	private void GetMouseWorldPosition()
	{
		Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
		if(Physics.Raycast(ray, out RaycastHit hit))
		{
			MouseWorldPosition = hit.point;
		}
	}
}
