using System.Collections;
using UnityEngine;

public class SpriteAlphaAnimation : Entity
{
	public tk2dSprite Sprite;

	public float AlphaUpRate;

	public float AlphaDownRate;

	public float DelayAtDown;

	public float DelayAtUp;

	private long mAnimateJobId;

	private void OnEnable()
	{
		if (Sprite.renderer.isVisible)
		{
			StopJob(mAnimateJobId);
			mAnimateJobId = StartJob(Animate());
		}
	}

	private void OnDisable()
	{
		if (!Sprite.renderer.isVisible)
		{
			StopJob(mAnimateJobId);
		}
	}

	protected virtual IEnumerator Animate()
	{
		while (true)
		{
			Color c = Sprite.color;
			while (c.a > 0f)
			{
				c.a -= AlphaDownRate * Time.deltaTime;
				if (c.a < 0f)
				{
					c.a = 0f;
				}
				Sprite.color = c;
				yield return null;
			}
			yield return new WaitForSeconds(DelayAtDown);
			while (c.a < 1f)
			{
				c.a += AlphaUpRate * Time.deltaTime;
				if (c.a > 1f)
				{
					c.a = 1f;
				}
				Sprite.color = c;
				yield return null;
			}
			yield return new WaitForSeconds(DelayAtUp);
		}
	}

	public void StopAnimate()
	{
		StopJob(mAnimateJobId);
		Sprite.color = new Color(Sprite.color.r, Sprite.color.g, Sprite.color.b, 1f);
	}
}
