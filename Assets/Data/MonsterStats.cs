using UnityEngine;

[CreateAssetMenu(fileName = "New MonsterStats", menuName = "Stats/MonsterStats")]
public class MonsterStats : EntityStats
{
	[Header("Monster Attack")]
	[Tooltip("장판 공격 사거리")]
	[Range(1f, 10f)] public float attackRadius = 3f;
	[Tooltip("공격 쿨타임")]
	[Range(0f, 10f)] public float attackCooldown = 4f;
	[Tooltip("공격 행동 지속 시간 (공격 시 제자리에 멈춰있을 시간)")]
	[Range(0.1f, 5f)] public float attackDuration = 1.0f;

	[Header("AI & Vision Settings (시야 필드)")]
	[Tooltip("기본 시야 거리 (기본 플레이어 감지 범위)")]
	[Range(1f, 20f)] public float detectRadius = 8f;
	[Tooltip("몬스터의 시야각")]
	[Range(0f, 180f)] public float viewAngle = 90f;

	[Header("Aggro Settings (어그로 필드)")]
	[Tooltip("추적 시작 임계치 어그로 (어그로가 이 값을 넘으면 추적 시작)")]
	[Range(0f, 100f)] public float traceThreshold = 30f;
	[Tooltip("어그로 자연 감소 속도 (초당 감소량)")]
	[Range(0f, 50f)] public float aggroDecaySpeed = 5f;
}
