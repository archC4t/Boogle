using UnityEngine;

public abstract class EntityStats : ScriptableObject
{
	[Header("Common Stats")]
	[Tooltip("최대 체력")]
	[Range(1f, 500f)] public float maxHp = 100f;

	[Tooltip("이동 속도")]
	[Range(1f, 20f)] public float moveSpeed = 5f;
}
