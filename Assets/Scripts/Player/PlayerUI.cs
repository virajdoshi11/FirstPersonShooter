using TMPro;
using UnityEngine;

public class PlayerUI: MonoBehaviour {

  [SerializeField]
  private TextMeshProUGUI _promptTxt;

  void Start() {
  }
  
  public void UpdateText(string promptMsg) {
    _promptTxt.text = promptMsg;
  }
}
