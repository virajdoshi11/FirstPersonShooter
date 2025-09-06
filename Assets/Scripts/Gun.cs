using UnityEngine;

public class Gun: MonoBehaviour {
  private BoxCollider _gunCollider;

  [SerializeField]
  private GameObject _bulletPrefab;
  [SerializeField]
  private GameObject _bulletStartLoc;
  [SerializeField]
  private float _bulletSpeed = 600f;

  void Start() {
    _gunCollider = GetComponent<BoxCollider>();
    _bulletPrefab.GetComponent<Rigidbody>().useGravity = false;
    // _bulletPrefab = GetComponent<SphereCollider>();
  }

  void Update() {

  }

  public void Fire() {
    GameObject bullet = Instantiate(_bulletPrefab, _bulletStartLoc.transform.position, transform.rotation);
    // replace _bulletStartLoc.transform.forward with transform.forward to get weird behaviour
    // where gun will only fire in the straight direction even if you are looking up or down
    // bullet.GetComponent<Rigidbody>().AddForce(_bulletStartLoc.transform.forward * _bulletSpeed);
    bullet.GetComponent<Rigidbody>().linearVelocity = _bulletStartLoc.transform.forward * _bulletSpeed * Time.deltaTime;
    Destroy(bullet, 1);
  }
}