using UnityEngine;

[CreateAssetMenu(fileName = "New PlayerStats", menuName = "Stats/PlayerStats")]
public class PlayerStats : EntityStats
{
	[Header("Dash System")]
	[Tooltip("구르기 이동 거리")]
	public float dashDistance;
	[Tooltip("구르기 쿨타임")]
	public float dashCooldown;
	[Tooltip("구르기 지속시간")]
	public float dashDuration;

	[Header("Taunt System Settings (도발 필드)")]
	[Tooltip("도발 유효 최소 거리")]
	[Range(0f, 5f)] public float tauntMinRadius = 1.5f;
	[Tooltip("도발 유효 최대 거리")]
	[Range(1f, 20f)] public float tauntMaxRadius = 6f;
	[Tooltip("도발 인정 시야각 조건 (적이 플레이어를 인지하는 각도 범위)")]
	[Range(0f, 180f)] public float tauntViewAngle = 60f;
	[Tooltip("도발 판정 주기 (몇 초마다 주변 적을 레이캐스트 검사할 것인가)")]
	[Range(0.01f, 0.5f)] public float tauntCheckInterval = 0.1f;

	[Header("Energy System Settings (에너지 필드)")]
	[Tooltip("클리어 목표 에너지")]
	[Range(10f, 500f)] public float targetEnergy = 100f;
	[Tooltip("적 1마리당 초당 기본 에너지 획득량")]
	[Range(1f, 50f)] public float energyPerSecond = 10f;
	[Tooltip("동시 감지 적 보너스 계수 (최종에너지 = 기본 * (1 + 적수 * 보정값))")]
	[Range(0f, 2f)] public float multiEnemyBonus = 0.5f;

	[Header("Equipped Taunt Skills")]
	[Tooltip("Q, W, E, R 슬롯에 들어갈 도발 애니메이션 정보들")]
	public TauntSkill[] equippedTaunts = new TauntSkill[4];
}
