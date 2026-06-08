using UnityEngine;

public class WarningArea : MonoBehaviour
{
	private MeshRenderer meshRenderer;
	private Material quadMaterial;

	private float timer;
	private float duration;
	private float maxRadius;

	private readonly int progressID = Shader.PropertyToID("_Progress");

	void Awake()
	{
		meshRenderer = GetComponent<MeshRenderer>();

		if (meshRenderer != null)
			quadMaterial = meshRenderer.material;
	}

	public void Setup(float duration, float radius)
	{
		this.duration = duration;
		this.maxRadius = radius;

		transform.localScale = new Vector3(3f, maxRadius, 1f);

		if (quadMaterial != null)
		{
			quadMaterial.SetFloat(progressID, 0f);
		}
	}

	void Update()
	{
		timer += Time.deltaTime;

		float progress = Mathf.Clamp01(timer / duration);

		if (quadMaterial != null)
		{
			quadMaterial.SetFloat(progressID, progress);
		}

		if (timer >= duration)
		{
			Explode();
		}
	}

	private void Explode()
	{
		// 여기서 범위 내 플레이어 피격/데미지 처리 연산 추가

		if (transform.parent != null)
		{
			Destroy(transform.parent.gameObject);
		}
		else
		{
			Destroy(gameObject);
		}
	}
}