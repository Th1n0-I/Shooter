using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerMovement : MonoBehaviour {
	[Header("Settings")]
	[SerializeField] private float lookSpeed    = 1f;
	[SerializeField] private float maxLookAngle = 40f;
	
	[Header("Velocity")]
	[SerializeField] private float desiredWalkSpeed = 3f;
	[SerializeField] private float desiredSprintSpeed = 5f;
	[Header("Acceleration")]
	[SerializeField] private float acceleration = 25f;
	[SerializeField] private float deceleration = 35f;
	[Header("Lean")]
	[SerializeField] private float leanDuration = 1f;
	[SerializeField] private float leanAngle = 30f;
	[Header("Crouch")]
	[SerializeField] private float crouchDuration = 1f;
	[SerializeField] private float standHeight         = 1f;
	[SerializeField] private float crouchHeight        = 0.5f;
	[SerializeField] private float crouchSpeedModifier = 0.6f;
	[Header("ADS")]
	[SerializeField] private float adsDuration = 0.2f;
	[SerializeField] private float hipFireFov = 60f;
	[SerializeField] private float adsFov     = 40f;

	[Header("References")]
	[SerializeField] private Transform yawPivot;
	[SerializeField] private Transform  hipPivot;
	[SerializeField] private Transform  gunHipPivot;
	[SerializeField] private Transform  gunAimPivot;
	[SerializeField] private GameObject gun;

	private Rigidbody rb;
	private CapsuleCollider cd;
	
	private float   sprintInput;
	private bool    crouchInput;
	private int     leanInput;
	private Vector2 movementInput;
	private Vector2 lookInput;
	private bool    adsInput;

	private float yaw;
	private float pitch;
	private float roll;
	private float height;
	private float adsProgress;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {
		Cursor.lockState = CursorLockMode.Locked;
		rb               = GetComponent<Rigidbody>();
		cd               = GetComponent<CapsuleCollider>();
		height           = standHeight;
	}

	private void OnMove(InputValue      input) => movementInput = input.Get<Vector2>().normalized;
	private void OnSprint(InputValue    input) => sprintInput = input.Get<float>();
	private void OnLook(InputValue      input) => lookInput = input.Get<Vector2>();
	private void OnLeanLeft(InputValue  input) => leanInput = leanInput == -1 ? 0 : -1;
	private void OnLeanRight(InputValue input) => leanInput = leanInput == 1 ? 0 : 1;
	private void OnCrouch(InputValue    input) => crouchInput = !crouchInput;
	private void OnAim(InputValue      input) => adsInput = !adsInput;

	private void Update() {
		yaw   = Mathf.Repeat(yaw  + lookInput.x * lookSpeed, 360);
		pitch = Mathf.Clamp(pitch + lookInput.y * lookSpeed, -maxLookAngle, maxLookAngle);
		var inputRoll = leanInput;
		roll = Mathf.MoveTowards(roll, inputRoll, Time.deltaTime / leanDuration);

		yawPivot.localRotation              = Quaternion.Euler(0,      yaw, 0);
		hipPivot.localRotation              = Quaternion.Euler(0,      0,   -roll * leanAngle);
		Camera.main.transform.localRotation = Quaternion.Euler(-pitch, 0,   0);
		
		var targetHeight = crouchInput ? crouchHeight : standHeight;
		height                 = Mathf.MoveTowards(height, targetHeight, Time.deltaTime / crouchDuration);
		cd.height              = height;
		cd.center              = new Vector3(0, (height - standHeight) / 2, 0);
		yawPivot.localPosition = cd.center;
		
		var adsTarget = adsInput ? 1 : 0;
		adsProgress = Mathf.MoveTowards(adsProgress, adsTarget, Time.deltaTime / adsDuration);
		var fov = Mathf.Lerp(hipFireFov, adsFov, adsProgress);
		Camera.main.fieldOfView = fov;
		
		var gunPos                      = Vector3.Lerp(gunHipPivot.localPosition, gunAimPivot.localPosition, adsProgress);
		gun.transform.localPosition = gunPos;
	}

	private void FixedUpdate() {
		var currentVelocity = rb.linearVelocity;
		var velY            = rb.linearVelocity.y;
		currentVelocity.y = 0;

		var cameraForward = new Vector3(Camera.main.transform.forward.x, 0, Camera.main.transform.forward.z).normalized;
		var desiredVelocity = (movementInput.x * Camera.main.transform.right + movementInput.y * cameraForward) * (
			                      (sprintInput >= 0.5 ? desiredSprintSpeed : desiredWalkSpeed) *
			                      (crouchInput ? crouchSpeedModifier : 1f));

		var alignment = Vector3.Dot(currentVelocity, desiredVelocity);

		rb.linearVelocity = Vector3.MoveTowards(currentVelocity, desiredVelocity,
		                                        (alignment > 0 ? acceleration : deceleration) * Time.fixedDeltaTime);
		rb.linearVelocity = new Vector3(rb.linearVelocity.x, velY, rb.linearVelocity.z);
	}

	private void OnDrawGizmos() {
		if (!rb) return;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(transform.position, transform.position + rb.linearVelocity * 0.1f);
	}
}