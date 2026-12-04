using System.Collections;
using UnityEngine;

public class DualSpriteAlphaAnimation : Entity
{
	public tk2dSprite Sprite1;

	public tk2dSprite Sprite2;

	public float AlphaRate;

	public float DelayAtDown;

	public float DelayAtUp;

	private long mAnimateJobId;

	private void OnEnable()
	{
		if (Sprite1.renderer.isVisible || Sprite2.renderer.isVisible)
		{
			StopJob(mAnimateJobId);
			mAnimateJobId = StartJob(Animate());
		}
	}

	private void OnDisable()
	{
		if (!Sprite1.renderer.isVisible && !Sprite2.renderer.isVisible)
		{
			StopJob(mAnimateJobId);
		}
		else
		{
			base.enabled = true;
		}
	}

	protected virtual IEnumerator Animate()
	{
		while (true)
		{
			Color c = Sprite1.color;
			Color c2 = Sprite2.color;
			while (c.a > 0f)
			{
				c.a -= AlphaRate * Time.deltaTime;
				c2.a += AlphaRate * Time.deltaTime;
				if (c.a < 0f)
				{
					c.a = 0f;
					c2.a = 1f;
				}
				Sprite1.color = c;
				Sprite2.color = c2;
				yield return null;
			}
			yield return new WaitForSeconds(DelayAtDown);
			while (c.a < 1f)
			{
				c.a += AlphaRate * Time.deltaTime;
				c2.a -= AlphaRate * Time.deltaTime;
				if (c.a > 1f)
				{
					c.a = 1f;
					c2.a = 0f;
				}
				Sprite1.color = c;
				Sprite2.color = c2;
				yield return null;
			}
			yield return new WaitForSeconds(DelayAtUp);
		}
	}

	public void StopAnimate()
	{
		StopJob(mAnimateJobId);
		Sprite1.color = new Color(Sprite1.color.r, Sprite1.color.g, Sprite1.color.b, 1f);
		Sprite2.color = new Color(Sprite1.color.r, Sprite1.color.g, Sprite1.color.b, 1f);
	}
}
