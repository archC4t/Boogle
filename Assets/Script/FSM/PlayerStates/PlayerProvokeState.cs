using UnityEngine;

public class PlayerProvokeState : IState
{
	private PlayerController pc;
	private float checkTimer;
	private TauntSkill activeSkill;

	public PlayerProvokeState(ICharacter context) => this.pc = context as PlayerController;

	public void Enter()
	{
		if (pc == null) return;

		pc.Agent.ResetPath(); 
		checkTimer = 0f;

		// 슬롯별 스킬 SO 땡겨오기
		int slotIndex = (int)pc.CurrentTauntSlot;
		activeSkill = pc.stats.equippedTaunts[slotIndex];

		if (activeSkill != null && activeSkill.tauntClip != null)
		{
			Debug.Log(activeSkill.skillName);
			
			pc.OverrideAnim["Dummy"] = activeSkill.tauntClip;
			pc.Anim.CrossFade("Taunt", 0.1f);
		}
		else
		{
			Debug.LogError(pc.CurrentTauntSlot);
			pc.ChangeState(pc.IdleState);
		}
	}

	public void Update()
	{
		if (activeSkill == null) return;

		checkTimer += Time.deltaTime;

		if (checkTimer >= 0.1f)
		{
			checkTimer = 0f;
			CalculateEnergyGain();
		}
	}

	private void CalculateEnergyGain()
	{
		Collider[] hitColliders = Physics.OverlapSphere(pc.transform.position, pc.stats.tauntMaxRadius);
		int validMonsterCount = 0;

		foreach (var col in hitColliders)
		{
			if (col.CompareTag("Monster"))
			{
				var monster = col.GetComponent<MonsterController>();
				if (monster == null) continue;

				float dist = Vector3.Distance(pc.transform.position, monster.transform.position);
				if (dist < pc.stats.tauntMinRadius) continue;

				Vector3 dirToPlayer = (pc.transform.position - monster.transform.position).normalized;
				dirToPlayer.y = 0;
				float angle = Vector3.Angle(monster.transform.forward, dirToPlayer);

				if (angle <= monster.stats.viewAngle * 0.5f)
				{
					validMonsterCount++;
				}
			}
		}

		if (validMonsterCount > 0)
		{
			float baseEnergy = 0.1f * pc.stats.energyPerSecond;

			float bonusMultiplier = 1f + ((validMonsterCount - 1) * pc.stats.multiEnemyBonus);

			pc.CurrentEnergy += baseEnergy * bonusMultiplier;

			Debug.Log($"{pc.CurrentEnergy} / {pc.stats.targetEnergy}");

			if (pc.CurrentEnergy >= pc.stats.targetEnergy)
			{
				pc.CurrentEnergy = pc.stats.targetEnergy;
				Debug.Log("cascasdasdasd");

				// 여기에 함수 연결해야됨
				pc.ChangeState(pc.IdleState);
			}
		}
	}

	public void Exit()
	{
		activeSkill = null;
	}
}