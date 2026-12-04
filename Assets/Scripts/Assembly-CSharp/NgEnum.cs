public class NgEnum
{
	public enum AXIS
	{
		X = 0,
		Y = 1,
		Z = 2
	}

	public enum TRANSFORM
	{
		POSITION = 0,
		ROTATION = 1,
		SCALE = 2
	}

	public static string[] m_TextureSizeStrings = new string[8] { "32", "64", "128", "256", "512", "1024", "2048", "4096" };

	public static int[] m_TextureSizeIntters = new int[8] { 32, 64, 128, 256, 512, 1024, 2048, 4096 };
}
