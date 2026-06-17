using UnityEngine;

public class PlayerDashState : IState
{
	private PlayerController player;
	private float timer;
	private Vector3 dashDir;
	private float dashSpeed;

	public PlayerDashState(ICharacter context) => this.player = context as PlayerController;

	public void Enter()
	{
		if (player == null) return;

		timer = 0f;

		player.lastDashTime = Time.time;

		dashDir = (player.TargetPosition - player.Agent.transform.position).normalized;
		dashDir.y = 0;
		player.LookAt(player.TargetPosition);

		if (player.stats.dashDuration > 0)
		{
			dashSpeed = player.stats.dashDistance / player.stats.dashDuration;
		}

		player.Anim.CrossFade("Dash", 0.1f);
	}

	public void Update()
	{
		timer += Time.deltaTime;

		if (timer < player.stats.dashDuration)
		{
			player.Agent.Move(dashDir * dashSpeed * Time.deltaTime);
		}
		else
		{
			player.ChangeState(player.IdleState);
		}
	}

	public void Exit() { }
}