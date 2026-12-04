using System.Collections;
using UnityEngine;

public class SpriteAlphaStutter : SpriteAlphaAnimation
{
	protected override IEnumerator Animate()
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
				if (Random.Range(0, 4) < 2)
				{
					break;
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
				if (Random.Range(0, 4) < 2)
				{
					break;
				}
				Sprite.color = c;
				yield return null;
			}
			yield return new WaitForSeconds(DelayAtDown);
		}
	}
}
