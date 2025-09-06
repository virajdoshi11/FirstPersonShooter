using UnityEditor;

//click on keypad object and try checking & unchecking the useEvents checkbox

//the true here means also apply it to any children the component might have
[CustomEditor(typeof(Interactable), true)]
public class InteractableEditor : Editor {

  // this function gets called everytime unity updates the editor interface
  public override void OnInspectorGUI() {
    //target is the currently selected gameObject that we are inspecting
    //we have to typecast target to Interactable since it is of type Object
    Interactable interactable = (Interactable)target;

    if (target.GetType() == typeof(EventOnlyInteractable)) {
      //we have to manuially create our promptMsg field since we dont have the
      //base.OnInspectorGUI() function called here
      interactable.promptMsg = EditorGUILayout.TextField("Prompt Message", interactable.promptMsg);

      //since we know this is only going to be an event only interactable we dont need to
      //displayy the useEvents bollean
      EditorGUILayout.HelpBox("EventOnlyInteractable can ONLY use UnityEvents", MessageType.Info);

      if(interactable.GetComponent<InteractionEvent>() == null) {
        interactable.useEvents = true;
        interactable.gameObject.AddComponent<InteractionEvent>();
      }
    }
    else {
      // this willdraw our interactable component how it appears without any modifications
      base.OnInspectorGUI();

      //if our interactable is using events
      if (interactable.useEvents) {
        if (interactable.GetComponent<InteractionEvent>() == null) {
          //add an interaction event component
          interactable.gameObject.AddComponent<InteractionEvent>();
        }
      }
      else {
        //if we are not using events then remove the component
        if (interactable.GetComponent<InteractionEvent>() != null)
        {
          DestroyImmediate(interactable.GetComponent<InteractionEvent>());
        }
      }
    }
  }
}