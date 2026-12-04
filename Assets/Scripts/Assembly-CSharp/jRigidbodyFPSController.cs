using UnityEngine;

[AddComponentMenu("")]
[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class jRigidbodyFPSController : MonoBehaviour
{
	public float speed = 10f;

	public float gravity = 10f;

	public float maxVelocityChange = 10f;

	public bool canJump = true;

	public float jumpHeight = 2f;

	public float rotationSensitivity = 15f;

	public jMobileJoystick leftJoystick;

	public jMobileJoystick rightJoystick;

	private bool grounded;

	private bool desktopPlatform;

	private float mass;

	private Vector3 gravityVector;

	private Vector3 targetVelocity;

	private void Start()
	{
		base.rigidbody.freezeRotation = true;
		base.rigidbody.useGravity = false;
		mass = base.rigidbody.mass;
		gravityVector = new Vector3(0f, (0f - gravity) * mass, 0f);
		targetVelocity = new Vector3(0f, 0f, 0f);
		desktopPlatform = Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.Android;
	}

	private void FixedUpdate()
	{
		if (grounded)
		{
			if (desktopPlatform)
			{
				targetVelocity[0] = Input.GetAxis("Horizontal");
				targetVelocity[1] = 0f;
				targetVelocity[2] = Input.GetAxis("Vertical");
			}
			else
			{
				targetVelocity[0] = leftJoystick.position.x;
				targetVelocity[1] = 0f;
				targetVelocity[2] = leftJoystick.position.y;
			}
			targetVelocity = base.transform.TransformDirection(targetVelocity);
			targetVelocity *= speed;
			Vector3 velocity = base.rigidbody.velocity;
			Vector3 force = targetVelocity - velocity;
			force.x = Mathf.Clamp(force.x, 0f - maxVelocityChange, maxVelocityChange);
			force.z = Mathf.Clamp(force.z, 0f - maxVelocityChange, maxVelocityChange);
			force.y = 0f;
			base.rigidbody.AddForce(force, ForceMode.VelocityChange);
			if (canJump && Input.GetButton("Jump"))
			{
				base.rigidbody.velocity = new Vector3(velocity.x, Mathf.Sqrt(2f * jumpHeight * gravity), velocity.z);
			}
			if (desktopPlatform)
			{
				base.transform.Rotate(0f, Input.GetAxis("Mouse X") * rotationSensitivity, 0f);
			}
			else
			{
				base.transform.Rotate(0f, rightJoystick.position.x * rotationSensitivity, 0f);
			}
		}
		base.rigidbody.AddForce(gravityVector, ForceMode.Force);
		grounded = false;
	}

	private void OnCollisionStay()
	{
		grounded = true;
	}
}
