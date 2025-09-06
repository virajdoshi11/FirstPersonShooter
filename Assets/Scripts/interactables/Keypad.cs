using UnityEngine;

public class Keypad : Interactable
{
    [SerializeField]
    private GameObject _door;
    private bool _isDoorOpen = false;

    void Start() {

    }

    void Update() {

    }

    //here we will design our interaction using code
    //change colors, play animation, destroy any object, etc
    protected override void Interact() {
        base.Interact();
        // Debug.Log("Interacted with: " + gameObject.name);

        _isDoorOpen = !_isDoorOpen;
        _door.GetComponent<Animator>().SetBool("IsOpen", _isDoorOpen);
        Debug.Log(_isDoorOpen);
    }
}
