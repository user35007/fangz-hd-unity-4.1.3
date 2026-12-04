using UnityEngine;

public class NcTimerTool
{
	protected bool m_bEnable;

	private float m_fStartTime;

	private float m_fPauseTime;

	public static float GetEngineTime()
	{
		if (Time.time == 0f)
		{
			return 1E-06f;
		}
		return Time.time;
	}

	public float GetTime()
	{
		float engineTime = GetEngineTime();
		if (!m_bEnable && m_fPauseTime != engineTime)
		{
			m_fStartTime += GetEngineTime() - m_fPauseTime;
			m_fPauseTime = engineTime;
		}
		return GetEngineTime() - m_fStartTime;
	}

	public float GetDeltaTime()
	{
		if (m_bEnable)
		{
			return Time.deltaTime;
		}
		return 0f;
	}

	public bool IsEnable()
	{
		return m_bEnable;
	}

	public void Start()
	{
		m_bEnable = true;
		m_fStartTime = GetEngineTime() - 1E-06f;
	}

	public void Reset(float fAdjustTime)
	{
		m_fStartTime = GetEngineTime() - fAdjustTime;
	}

	public void Pause()
	{
		m_bEnable = false;
		m_fPauseTime = GetEngineTime();
	}

	public void Resume()
	{
		GetTime();
		m_bEnable = true;
	}
}
