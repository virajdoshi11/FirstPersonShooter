using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class InputManager : MonoBehaviour
{
	private PlayerInput _playerInput; //Reference to the PlayerInput script
	public PlayerInput.OnFootActions onFoot; //refernce to the onFoot action map

	private PlayerMotor _playerMotor; //Reference to the PlayerMotor script
	private PlayerLook _playerLook; //Reference to the PlayerLook script
	private Gun _gun;

	// Awake is called before Start
	void Awake()
	{
		_playerInput = new PlayerInput();
		onFoot = _playerInput.onFoot;
		_playerMotor = GetComponent<PlayerMotor>();
		_playerLook = GetComponent<PlayerLook>();
		_gun = GetComponent<Gun>();
		onFoot.Jump.performed += ctx => _playerMotor.Jump();
		onFoot.Shoot.performed += ctx => _gun.Fire();
		// onFoot.Shoot.performed += ctx => _playerMotor.Fire();
	}

	// Update is called once per frame
	void FixedUpdate()
	{
		//tell playerMotor to move using the value from our movement action
		_playerMotor.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
	}

	void LateUpdate() {
		_playerLook.ProcessLook(onFoot.LookAround.ReadValue<Vector2>());
	}

	private void OnEnable()
	{
		onFoot.Enable();
	}

	private void OnDisable()
	{
		onFoot.Disable();
	}
}
