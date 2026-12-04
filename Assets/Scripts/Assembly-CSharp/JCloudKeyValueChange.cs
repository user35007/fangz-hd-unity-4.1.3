public class JCloudKeyValueChange
{
	public string Key { get; set; }

	public JCloudDataValueType OldValueType { get; set; }

	public object OldValue { get; set; }

	public JCloudDataValueType NewValueType { get; set; }

	public object NewValue { get; set; }
}
