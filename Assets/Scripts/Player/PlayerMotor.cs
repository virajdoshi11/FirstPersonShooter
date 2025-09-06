using UnityEngine;

public class PlayerMotor : MonoBehaviour
{
	private CharacterController _controller;

	private Vector3 _playerVelocity;
	private bool _isGrounded;

	public float speed = 5f;
	public float gravity = -9.81f;
	public float jumpHeight = 1.2f;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {
		_controller = GetComponent<CharacterController>();
	}

	// Update is called once per frame
	void Update() {
		_isGrounded = _controller.isGrounded;
		// Debug.Log("Is Grounded: " + _isGrounded);
		// Debug.Log(_controller.transform.position.y);
	}

	//receive the input from the InputManager.cs and move the player (apply them to our character controller)
	public void ProcessMove(Vector2 input) {
		Vector3 moveDirection = new Vector3(input.x, 0, input.y);
		_controller.Move(speed * Time.deltaTime * transform.TransformDirection(moveDirection));
		_playerVelocity.y += gravity * Time.deltaTime;

		if(_isGrounded && _playerVelocity.y < 0) {
			_playerVelocity.y = -2f;
		}
		_controller.Move(_playerVelocity * Time.deltaTime);
	}

	public void Jump() {
		if(_isGrounded) {
			_playerVelocity.y = Mathf.Sqrt(jumpHeight * -1.2f * gravity);
		}
	}
}
