using UnityEngine;
using UnityEngine.UI;

//we have set the image type to "filled" which means that some portion of the image will not
//be shown and the amount of image to be shown is given by the .fillAmount variable
public class PlayerHealth: MonoBehaviour {
  private float _health;
  private float _lerpTimer;
  
  public float maxHealth = 100f;
  public float chipSpeed = 2f;
  public Image frontHealthBar;
  public Image backHealthBar;

  void Start() {
    _health = maxHealth;
  }

  void Update() {
    _health = Mathf.Clamp(_health, 0, 100);

    UpdateHealthUI();
  }

  public void UpdateHealthUI() {
    Debug.Log(_health);
    float fillFront = frontHealthBar.fillAmount;
    float fillBack = backHealthBar.fillAmount;
    float healthFrac = _health / maxHealth;

    // if this is true that mean we have taken damage and we should update the UI
    if(fillBack > healthFrac) {
      frontHealthBar.fillAmount = healthFrac;
      backHealthBar.color = Color.red;

      _lerpTimer += Time.deltaTime;
      float percentComplete = _lerpTimer / chipSpeed;
      backHealthBar.fillAmount = Mathf.Lerp(fillBack, healthFrac, percentComplete);
    }

    if(fillFront < healthFrac) {
      backHealthBar.fillAmount = healthFrac;
      backHealthBar.color = Color.green;

      _lerpTimer += Time.deltaTime;
      float percentComplete = _lerpTimer / chipSpeed;
      frontHealthBar.fillAmount = Mathf.Lerp(fillFront, healthFrac, percentComplete);
    }
  }

  public void TakeDamage(float damage) {
    _health -= damage;
    _lerpTimer = 0f;
  }

  public void Heal(float healAmt) {
    _health += healAmt;
    _lerpTimer = 0f;
  }
}