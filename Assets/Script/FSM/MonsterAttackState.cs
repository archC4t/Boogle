using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterAttackState : IState
{
	private float timer;
	private MonsterController monster;

	public MonsterAttackState(ICharacter context) => this.monster = context as MonsterController;

	public void Enter()
	{
		if (monster == null) return;

		timer = 0f;

		monster.Agent.ResetPath();
		monster.Agent.velocity = Vector3.zero;

		monster.LookAt(monster.TargetPosition);
		monster.Anim.CrossFade("Attack", 0.1f);

		// 1. 플레이어 조준 방향 계산
		Vector3 dirToPlayer = (monster.TargetPosition - monster.transform.position).normalized;
		dirToPlayer.y = 0;
		Quaternion attackRotation = Quaternion.LookRotation(dirToPlayer);

		float forwardOffset = 2.5f;

		Vector3 spawnPos = monster.transform.position + (dirToPlayer * forwardOffset);
		spawnPos.y = 0.05f;

		GameObject spawnedArea = Object.Instantiate(monster.warningAreaPrefab, spawnPos, attackRotation);

		if (spawnedArea != null)
		{
			spawnedArea.name = "warningArea";
			spawnedArea.SetActive(true);

			WarningArea warningScript = spawnedArea.GetComponentInChildren<WarningArea>();
			if (warningScript != null)
			{
				warningScript.Setup(monster.stats.attackDuration, monster.stats.attackRadius);
			}
		}
	}

	public void Update()
	{
		timer += Time.deltaTime;

		if (timer >= monster.stats.attackDuration)
		{
			monster.ChangeState(monster.IdleState);
		}
	}

	public void Exit()
	{
		monster.Agent.ResetPath();
		monster.lastAttackTime = Time.time;
	}
}