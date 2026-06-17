using UnityEngine;

[CreateAssetMenu(fileName = "New TauntSkill", menuName = "Scriptable Objects/Taunt Skill")]
public class TauntSkill : ScriptableObject
{
	public string skillName;		// 도발 스킬 이름
	public AnimationClip tauntClip; // 재생할 애니메이션 파일
}