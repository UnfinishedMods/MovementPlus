using System;
using UnityEngine;

// Token: 0x02000002 RID: 2
public class FirstPersonController : MonoBehaviour
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	private void Start()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		this._rb = base.GetComponent<Rigidbody>();
		base.GetComponent<MeshRenderer>().enabled = false;
		this._posSoundPrevious = base.transform.position;
		this.previousGroundStateWalk = true;
		this._audioSourceFalling.volume = 0f;
		this._audioSourceFalling.Play();
		this._windFunctionBase = -(this._windMaxVolume / (this._windMaxVelocity - this._windMinVelocity)) * this._windMinVelocity;
		this._currentGroundDrag = this._groundDrag;
		this._currentAirDrag = this._airDrag;
		this.ReloadSettings();
	}

	// Token: 0x06000002 RID: 2 RVA: 0x000020F4 File Offset: 0x000002F4
	private void Update()
	{
		if (!this._isPlayerFrozen)
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				this._wantToJump = true;
			}
			if (Input.GetKey(KeyCode.Space))
			{
				this._wantToFloat = true;
			}
			if (Input.GetKey(KeyCode.LeftControl))
			{
				this._wantToCrouch = true;
				this._crouchSpeedMultiplier = 0.4f;
				this._crouchRayMultiplier = 0.5f;
			}
			else
			{
				this._wantToCrouch = false;
				this._crouchSpeedMultiplier = 1f;
				this._crouchRayMultiplier = 1f;
			}
			this._directionWanted = Input.GetAxisRaw("Horizontal") * base.transform.right + Input.GetAxisRaw("Vertical") * base.transform.forward;
		}
		else
		{
			this._directionWanted = Vector3.zero;
		}
		this._directionWanted = this._directionWanted.normalized;
		if (!this._isCameraFrozen)
		{
			float num = Input.GetAxis("Mouse X") * this._mouseSensitivity;
			float num2 = Input.GetAxis("Mouse Y") * this._mouseSensitivity;
			this._xRotation -= num2;
			this._xRotation = Mathf.Clamp(this._xRotation, -90f, 90f);
			this._cameraPivot.transform.localRotation = Quaternion.Euler(this._xRotation, 0f, 0f);
			base.transform.Rotate(new Vector3(0f, num, 0f), Space.Self);
		}
		this.WalkSounds();
		this.WindSounds();
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00002276 File Offset: 0x00000476
	private void FixedUpdate()
	{
		this.MoveCharacterRigid();
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002280 File Offset: 0x00000480
	private void MoveCharacterRigid()
	{
		this._isGrounded = Physics.SphereCast(base.transform.position, 0.44f, -base.transform.up, out this._hitGroundInfo, this._sphereCastRange * this._crouchRayMultiplier, this._layerMask);
		this._isGroundedJump = Physics.SphereCast(base.transform.position, 0.44f, -base.transform.up, out this._hitGroundInfo, this._sphereCastRange * this._crouchRayMultiplier, this._layerMaskJump);
		RaycastHit raycastHit;
		Physics.Raycast(base.transform.position, -base.transform.up, out raycastHit, 0.5f);
		if (this._wantToCrouch)
		{
			base.transform.localScale = new Vector3(base.transform.localScale.x, this._crouchSize, base.transform.localScale.z);
		}
		else
		{
			base.transform.localScale = new Vector3(base.transform.localScale.x, 1f, base.transform.localScale.z);
		}
		if (this._crouchPreviousState && this._wantToCrouch)
		{
			this._rb.AddForce(-base.transform.up, ForceMode.Impulse);
		}
		if (!this._isGrounded && !this._fallAchiAchived)
		{
			this._airTimeAchievement += Time.fixedDeltaTime;
			if (this._airTimeAchievement > 30f)
			{
				GameManager.instance.GetComponent<AchievementManager>().UnlockEndlessPit();
				this._fallAchiAchived = true;
			}
		}
		this._crouchPreviousState = this._wantToCrouch;
		if (!this._isGrounded && this._previousGroundState)
		{
			this._airTime = 0f;
		}
		if (this._isGrounded)
		{
			this._airTime = 0f;
			this._airTimeAchievement = 0f;
			this._groundTime = Mathf.Clamp(this._groundTime + Time.deltaTime, 0f, 1000f);
			if (this._groundTime > 0.5f)
			{
				this._currentJumpAmount = 0;
			}
		}
		if (this._isGroundedJump)
		{
			this._rb.linearDamping = this._currentGroundDrag;
		}
		if (this._wantToJump && this._currentJumpAmount < this._maxJumpAmount)
		{
			if (this._isGroundedJump)
			{
				this._audioSourceJumping.pitch = Random.Range(0.9f, 1f);
				this._audioSourceJumping.PlayOneShot(this._soundsJumping[Random.Range(0, this._soundsJumping.Length)], 0.5f);
				if (this._isGrounded)
				{
					this._rb.AddForce(base.transform.up * this._jumpForce, ForceMode.VelocityChange);
				}
				else
				{
					this._rb.AddForce(base.transform.up * this._jumpForce * 0.5f, ForceMode.VelocityChange);
				}
			}
			else
			{
				this._rb.AddForce(base.transform.up * this._jumpForce * 0.5f, ForceMode.VelocityChange);
			}
			this._currentJumpAmount++;
		}
		if (this._wantToFloat && this._isInWater)
		{
			this._rb.AddForce(base.transform.up * 0.8f, ForceMode.VelocityChange);
		}
		if (!this._isGrounded)
		{
			this._airTime = Mathf.Clamp(this._airTime + Time.deltaTime, 0f, 1000f);
			this._groundTime = 0f;
			this._rb.linearDamping = this._currentAirDrag;
		}
		if (!this._previousGroundState && this._isGroundedJump)
		{
			this._currentJumpAmount = 0;
		}
		this._wantToJump = false;
		this._wantToFloat = false;
		if (this._isGrounded)
		{
			this._rb.AddForce(Vector3.ProjectOnPlane(this._directionWanted, raycastHit.normal).normalized * this._speed * this._crouchSpeedMultiplier * 5f, ForceMode.Acceleration);
			if (this._hitGroundInfo.collider.gameObject.layer != 7 && !this.isInGravityZone)
			{
				this._rb.AddForce(-base.transform.up * this._gravity, ForceMode.Acceleration);
			}
		}
		else
		{
			if (this._isInWater)
			{
				this._rb.AddForce(this._directionWanted * this._airSpeed * this._crouchSpeedMultiplier * 3f, ForceMode.Acceleration);
			}
			else
			{
				this._rb.AddForce(this._directionWanted * this._airSpeed * this._crouchSpeedMultiplier, ForceMode.Acceleration);
			}
			if (!this.isInGravityZone)
			{
				this._rb.AddForce(-base.transform.up * this._gravity, ForceMode.Acceleration);
			}
		}
		if (!this.isInGravityZone)
		{
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(base.transform.forward, Vector3.up), Vector3.up), this._rotationSpeed);
		}
		this.isInGravityZone = false;
		this._previousGroundState = this._isGroundedJump;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x000027DC File Offset: 0x000009DC
	private void WalkSounds()
	{
		this._isGroundedWalk = Physics.SphereCast(base.transform.position, 0.25f, -base.transform.up, out this._hitGroundInfo, this._sphereCastRange + 0.2f, this._layerMask);
		if (this._isGroundedWalk && !this.previousGroundStateWalk)
		{
			this._posSoundPrevious = base.transform.position;
			if (this._isClownWalking)
			{
				int num = Random.Range(0, this._soundsWalkingClown.Length);
				this._audioSourceWalking.PlayOneShot(this._soundsWalkingClown[num], 0.07f);
			}
			else
			{
				int num2 = Random.Range(0, this._soundsWalking.Length);
				this._audioSourceWalking.PlayOneShot(this._soundsWalking[num2]);
			}
			this._audioSourceWalking.pitch = Random.Range(0.8f, 1.2f);
			if (this._rb.linearVelocity.y < -10f)
			{
				Object.Instantiate<GameObject>(this._landingParticule, this._groundDetector.position, Quaternion.Euler(-90f, 0f, 0f));
			}
		}
		this.previousGroundStateWalk = this._isGroundedWalk;
		Vector3 vector = new Vector3(1f - base.transform.up.x, 1f - base.transform.up.y, 1f - base.transform.up.z);
		Vector3 vector2 = new Vector3(this._posSoundPrevious.x * vector.x, this._posSoundPrevious.y * vector.y, this._posSoundPrevious.z * vector.z);
		float num3 = Vector3.Distance(new Vector3(base.transform.position.x * vector.x, base.transform.position.y * vector.y, base.transform.position.z * vector.z), vector2);
		if (this._isGroundedWalk && num3 > this._distanceSteps)
		{
			this._posSoundPrevious = base.transform.position;
			if (this._isClownWalking)
			{
				int num4 = Random.Range(0, this._soundsWalkingClown.Length);
				this._audioSourceWalking.PlayOneShot(this._soundsWalkingClown[num4], 0.07f);
			}
			else
			{
				int num5 = Random.Range(0, this._soundsWalking.Length);
				this._audioSourceWalking.PlayOneShot(this._soundsWalking[num5]);
			}
			this._audioSourceWalking.pitch = Random.Range(0.8f, 1.2f);
		}
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00002A80 File Offset: 0x00000C80
	private void WindSounds()
	{
		this._volumeFalling += (this._windMaxVolume / (this._windMaxVelocity - this._windMinVelocity) * this._rb.linearVelocity.magnitude + this._windFunctionBase) * 0.05f;
		this._volumeFalling = Mathf.Clamp(this._volumeFalling, 0f, this._windMaxVolume);
		this._audioSourceFalling.volume = this._volumeFalling;
		this._audioSourceFalling.pitch = Mathf.Clamp(this._audioSourceFalling.pitch + Random.Range(-0.08f, 0.08f), 0.3f, 1.3f);
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00002B34 File Offset: 0x00000D34
	private void OnDrawGizmos()
	{
		this._isGrounded = Physics.SphereCast(base.transform.position, 0.25f, Vector3.down, out this._hitGroundInfo, this._sphereCastRange, this._layerMask);
		if (this._isGrounded)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(this._groundDetector.position - this._sphereCastRange * base.transform.up, 0.25f);
			return;
		}
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(this._groundDetector.position - this._sphereCastRange * base.transform.up, 0.25f);
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002BF0 File Offset: 0x00000DF0
	public void ToggleFreezeMovement(bool state)
	{
		this._isPlayerFrozen = state;
		if (state)
		{
			this._grapplingHook.ToggleGrapplingHook(false);
			return;
		}
		PlayerData playerData = SaveData.LoadPlayerDataFromJSON();
		this._grapplingHook.ToggleGrapplingHook(playerData.graplingHoonkEquiped);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00002C2B File Offset: 0x00000E2B
	public void ToggleFreezeCamera(bool state)
	{
		this._isCameraFrozen = state;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002C34 File Offset: 0x00000E34
	public void IsGravityAffected()
	{
		this.isInGravityZone = true;
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002C3D File Offset: 0x00000E3D
	public void SetXRotationPivot(float rotation)
	{
		this._xRotation = rotation;
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00002C46 File Offset: 0x00000E46
	public GameObject GetCameraPivot()
	{
		return this._cameraPivot;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002C4E File Offset: 0x00000E4E
	public float GetXRotationPivot()
	{
		return this._xRotation;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00002C58 File Offset: 0x00000E58
	public void ReloadSettings()
	{
		OptionData optionData = SaveData.LoadOptionsFromJSON();
		this._mouseSensitivity = optionData.mouseSensitivity;
		PlayerData playerData = SaveData.LoadPlayerDataFromJSON();
		this._maxJumpAmount = (playerData.doubleJumpEquiped ? 2 : 1);
		this._isClownWalking = playerData.clownShoesEquiped;
		this._grapplingHook.ToggleGrapplingHook(playerData.graplingHoonkEquiped);
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00002CAC File Offset: 0x00000EAC
	public void ChangeDrag(float newGroundDrag, float newAirDrag)
	{
		this._currentGroundDrag = newGroundDrag;
		this._currentAirDrag = newAirDrag;
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00002CBC File Offset: 0x00000EBC
	public void SwitchToAirDrag()
	{
		this._currentGroundDrag = this._airDrag;
		this._currentAirDrag = this._airDrag;
		base.Invoke("ResetDrag", 0.5f);
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002CE6 File Offset: 0x00000EE6
	public void ResetDrag()
	{
		this._currentGroundDrag = this._groundDrag;
		this._currentAirDrag = this._airDrag;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00002D00 File Offset: 0x00000F00
	public AudioSource GetAudioSource()
	{
		return this._audioSourceWalking;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00002D08 File Offset: 0x00000F08
	public void IsInWater(bool state)
	{
		this._isInWater = state;
	}

	// Token: 0x04000001 RID: 1
	[Header("General Settings")]
	[SerializeField]
	private GameObject _cameraPivot;

	// Token: 0x04000002 RID: 2
	[SerializeField]
	private Transform _groundDetector;

	// Token: 0x04000003 RID: 3
	[SerializeField]
	private float _speed = 10f;

	// Token: 0x04000004 RID: 4
	[SerializeField]
	private float _airSpeed = 4f;

	// Token: 0x04000005 RID: 5
	[SerializeField]
	private float _gravity = 18f;

	// Token: 0x04000006 RID: 6
	[SerializeField]
	private float _jumpForce = 10f;

	// Token: 0x04000007 RID: 7
	[SerializeField]
	private float _groundDrag = 8f;

	// Token: 0x04000008 RID: 8
	[SerializeField]
	private float _airDrag = 1f;

	// Token: 0x04000009 RID: 9
	[SerializeField]
	private float _sphereCastRange = 0.1f;

	// Token: 0x0400000A RID: 10
	[SerializeField]
	private GrapplingHook _grapplingHook;

	// Token: 0x0400000B RID: 11
	[Header("Audio Settings")]
	[SerializeField]
	private AudioSource _audioSourceWalking;

	// Token: 0x0400000C RID: 12
	[SerializeField]
	private AudioSource _audioSourceFalling;

	// Token: 0x0400000D RID: 13
	[SerializeField]
	private AudioClip[] _soundsWalking;

	// Token: 0x0400000E RID: 14
	[SerializeField]
	private AudioClip[] _soundsWalkingClown;

	// Token: 0x0400000F RID: 15
	[SerializeField]
	private float _distanceSteps = 2f;

	// Token: 0x04000010 RID: 16
	[SerializeField]
	private AudioClip[] _soundsJumping;

	// Token: 0x04000011 RID: 17
	[SerializeField]
	private AudioSource _audioSourceJumping;

	// Token: 0x04000012 RID: 18
	private float _windMaxVolume = 0.5f;

	// Token: 0x04000013 RID: 19
	[SerializeField]
	private float _windMinVelocity = 10f;

	// Token: 0x04000014 RID: 20
	[SerializeField]
	private float _windMaxVelocity = 30f;

	// Token: 0x04000015 RID: 21
	private float _windFunctionBase;

	// Token: 0x04000016 RID: 22
	private float _volumeFalling;

	// Token: 0x04000017 RID: 23
	[Header("Particule Effects")]
	[SerializeField]
	private GameObject _landingParticule;

	// Token: 0x04000018 RID: 24
	[HideInInspector]
	public bool isInGravityZone;

	// Token: 0x04000019 RID: 25
	private Vector3 _posSoundPrevious;

	// Token: 0x0400001A RID: 26
	private bool _isPlayerFrozen;

	// Token: 0x0400001B RID: 27
	private bool _isCameraFrozen;

	// Token: 0x0400001C RID: 28
	private bool previousGroundStateWalk;

	// Token: 0x0400001D RID: 29
	private Vector3 _directionWanted = Vector3.zero;

	// Token: 0x0400001E RID: 30
	private float _rotationSpeed = 0.05f;

	// Token: 0x0400001F RID: 31
	private float _xRotation;

	// Token: 0x04000020 RID: 32
	private bool _wantToJump;

	// Token: 0x04000021 RID: 33
	private Rigidbody _rb;

	// Token: 0x04000022 RID: 34
	private RaycastHit _hitGroundInfo;

	// Token: 0x04000023 RID: 35
	private bool _isGrounded;

	// Token: 0x04000024 RID: 36
	private bool _isGroundedJump;

	// Token: 0x04000025 RID: 37
	private bool _isGroundedWalk;

	// Token: 0x04000026 RID: 38
	private bool _previousGroundState;

	// Token: 0x04000027 RID: 39
	private float _airTime;

	// Token: 0x04000028 RID: 40
	private float _groundTime;

	// Token: 0x04000029 RID: 41
	private int _maxJumpAmount = 1;

	// Token: 0x0400002A RID: 42
	private int _currentJumpAmount;

	// Token: 0x0400002B RID: 43
	private int _layerMask = 129;

	// Token: 0x0400002C RID: 44
	private int _layerMaskJump = 641;

	// Token: 0x0400002D RID: 45
	private float _mouseSensitivity = 1f;

	// Token: 0x0400002E RID: 46
	private float _currentGroundDrag = 1f;

	// Token: 0x0400002F RID: 47
	private float _currentAirDrag = 1f;

	// Token: 0x04000030 RID: 48
	private bool _isInWater;

	// Token: 0x04000031 RID: 49
	private bool _wantToFloat;

	// Token: 0x04000032 RID: 50
	private bool _wantToCrouch;

	// Token: 0x04000033 RID: 51
	private float _crouchSpeedMultiplier = 0.5f;

	// Token: 0x04000034 RID: 52
	private float _crouchRayMultiplier = 0.5f;

	// Token: 0x04000035 RID: 53
	private float _crouchSize = 0.7f;

	// Token: 0x04000036 RID: 54
	private bool _crouchPreviousState;

	// Token: 0x04000037 RID: 55
	private bool _isClownWalking;

	// Token: 0x04000038 RID: 56
	private float _airTimeAchievement;

	// Token: 0x04000039 RID: 57
	private bool _fallAchiAchived;
}
