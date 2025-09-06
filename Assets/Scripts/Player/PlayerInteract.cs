using UnityEngine;

// This script has all logic detect interactables and handle our players input
//drag this to the player in unity
public class PlayerInteract: MonoBehaviour {
  
  private Camera _cam;
  [SerializeField]
  private float _interactableDist = 3f;
  [SerializeField]
  private LayerMask _mask;
  private PlayerUI _playerUI;
  private InputManager _inputMgr;
  // private PlayerInput.OnFootActions onFoot;

  void Start() {
    _cam = GetComponent<PlayerLook>().cam;
    _playerUI = GetComponent<PlayerUI>();
    // _inputMgr = GetComponent<PlayerInput>();
    _inputMgr = GetComponent<InputManager>();
  }

  void Update() {
    _playerUI.UpdateText(string.Empty);
    Ray ray = new Ray(_cam.transform.position, _cam.transform.forward);
    // Debug.DrawRay(ray.origin, ray.direction * _interactableDist);

    RaycastHit hitInfo;

    // if our raycast hits something
    if(Physics.Raycast(ray, out hitInfo, _interactableDist, _mask)) {
      if(hitInfo.collider.GetComponent<Interactable>() != null) {

        Interactable interactable = hitInfo.collider.GetComponent<Interactable>();
        // Debug.Log(hitInfo.collider.GetComponent<Interactable>().promptMsg);
        _playerUI.UpdateText(interactable.promptMsg);
        // if(_inputMgr.onFoot.Interact.triggered) {
        //   interactable.BaseInteract();
        // }

        if(_inputMgr.onFoot.Interact.triggered) {
          interactable.BaseInteract();
        }
      }
    }
  }
}