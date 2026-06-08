using UnityEngine;
using UnityEngine.AI;

public class MonsterController : BaseFSM, ICharacter
{
	[Header("Data Drive Setting")]
	public MonsterStats stats; // 몬스터별로 갈아끼울 스탯 파일
	public GameObject warningAreaPrefab; // 장판 프리팹

	public NavMeshAgent Agent { get; private set; }
	public Animator Anim { get; private set; }
	public Vector3 TargetPosition => playerTransform != null ? playerTransform.position : transform.position;

	public IState IdleState { get; private set; }
	public IState MoveState { get; private set; }
	public IState AttackState { get; private set; }

	private Transform playerTransform;
	[HideInInspector] public float lastAttackTime;

	void Awake()
	{
		Agent = GetComponent<NavMeshAgent>();
		Anim = GetComponent<Animator>();
		Agent.speed = stats.moveSpeed;
		Agent.updateRotation = false;

		GameObject player = GameObject.FindGameObjectWithTag("Player");
		if (player != null) playerTransform = player.transform;

		IdleState = new IdleState(this);
		MoveState = new MoveState(this);
		AttackState = new MonsterAttackState(this);

		ChangeState(IdleState);
	}

	protected override void Update()
	{
		base.Update();

		if (playerTransform == null) return;
		if (currentState == AttackState) return;

		float distance = Vector3.Distance(transform.position, playerTransform.position);
		bool canAttack = Time.time >= lastAttackTime + stats.attackCooldown;

		if (currentState == IdleState)
		{
			if (distance <= stats.detectRadius) ChangeState(MoveState);
		}
		else if (currentState == MoveState)
		{
			if (distance <= stats.attackRadius && canAttack) ChangeState(AttackState);
			else if (distance > stats.detectRadius) ChangeState(IdleState);
		}
	}
}