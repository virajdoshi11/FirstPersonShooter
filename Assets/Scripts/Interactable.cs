using UnityEditor;
using UnityEngine;

//always add anhy interactable object to the interactable layer 

public abstract class Interactable: MonoBehaviour {

  // add or remove an InteractionEvent component to this gameObject
  public bool useEvents;
  // message that is displayed to the player when looking at an interactable
  public string promptMsg;

  // This function will be called from our player
  public void BaseInteract() {
    if(useEvents) {
      gameObject.GetComponent<InteractionEvent>().OnInteract.Invoke();
    }
    Interact();
  }

  protected virtual void Interact() {

  }
}