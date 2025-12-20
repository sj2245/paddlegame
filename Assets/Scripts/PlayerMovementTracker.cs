using UnityEngine;

public class PlayerMovementTracker : MonoBehaviour
{
	[SerializeField, Min(3)]
	int bins = 9;

	[SerializeField]
	float arenaExtentsX = 10f;

	[SerializeField, Range(0.001f, 1f)]
	float ewma = 0.05f;

	int[] counts;
	float avgX, avgAbsVX;
	float lastX;

	public float AverageX => avgX;
	public float AverageAbsVelocityX => avgAbsVX;

	void Awake ()
	{
		counts = new int[bins];
		lastX = transform.localPosition.x;
		avgX = lastX;
	}

	void Update ()
	{
		float x = transform.localPosition.x;
		float vx = (x - lastX) / Mathf.Max(Time.deltaTime, 0.0001f);
		lastX = x;

		avgX = Mathf.Lerp(avgX, x, ewma);
		avgAbsVX = Mathf.Lerp(avgAbsVX, Mathf.Abs(vx), ewma);

		float t = Mathf.InverseLerp(-arenaExtentsX, arenaExtentsX, x);
		int i = Mathf.Clamp(Mathf.FloorToInt(t * bins), 0, bins - 1);
		counts[i]++;
	}

	public float WeakSideSign ()
	{
		int mid = bins / 2;
		int left = 0, right = 0;

		for (int i = 0; i < mid; i++) left += counts[i];
		for (int i = mid + 1; i < bins; i++) right += counts[i];

		if (left > right) return +1f;
		if (right > left) return -1f;

		return avgX >= 0f ? -1f : +1f;
	}
}
