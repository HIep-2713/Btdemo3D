using UnityEngine;

namespace BigRookGames.Weapons
{
    public class GunfireController : MonoBehaviour
    {
        // --- Audio ---
        public AudioClip GunShotClip;
        public AudioClip ReloadClip;
        public AudioSource source;
        public AudioSource reloadSource;
        public Vector2 audioPitch = new Vector2(.9f, 1.1f);

        // --- Muzzle ---
        public GameObject muzzlePrefab;
        public GameObject muzzlePosition;

        // --- Config ---
        public bool rotate = true;
        public float rotationSpeed = .25f;

        // --- Options ---
        public GameObject scope;
        public bool scopeActive = true;
        private bool lastScopeState;

        // --- Projectile ---
        [Tooltip("The projectile gameobject to instantiate each time the weapon is fired.")]
        public GameObject projectilePrefab;
        [Tooltip("Sometimes a mesh will want to be disabled on fire. For example: when a rocket is fired, we instantiate a new rocket, and disable" +
            " the visible rocket attached to the rocket launcher")]
        public GameObject projectileToDisableOnFire;

        // --- Timing ---
        public float shotDelay = 0.5f;
        [SerializeField] private float timeLastFired;

        private void Start()
        {
            if (source != null) source.clip = GunShotClip;
            timeLastFired = 0;
            lastScopeState = scopeActive;
        }

        private void Update()
        {
            // --- Rotate weapon if enabled ---
            if (rotate)
            {
                transform.localEulerAngles = new Vector3(
                    transform.localEulerAngles.x,
                    transform.localEulerAngles.y + rotationSpeed,
                    transform.localEulerAngles.z
                );
            }

            // --- Bắn khi nhấn chuột trái ---
            // Dùng Input.GetMouseButtonDown(0) -> Bắn 1 viên mỗi lần click
            // Dùng Input.GetMouseButton(0) -> Bắn liên tục khi giữ chuột
            if (Input.GetMouseButtonDown(0) && (Time.time >= timeLastFired + shotDelay))
            {
                FireWeapon();
            }

            // --- Toggle scope ---
            if (scope && lastScopeState != scopeActive)
            {
                lastScopeState = scopeActive;
                scope.SetActive(scopeActive);
            }
        }

        public void FireWeapon()
        {
            timeLastFired = Time.time;

            // --- Muzzle flash ---
            if (muzzlePrefab && muzzlePosition)
            {
                Instantiate(muzzlePrefab, muzzlePosition.transform);
            }

            // --- Projectile ---
            if (projectilePrefab != null)
            {
                Instantiate(projectilePrefab, muzzlePosition.transform.position, muzzlePosition.transform.rotation, transform);
            }

            // --- Disable rocket mesh, etc. ---
            if (projectileToDisableOnFire != null)
            {
                projectileToDisableOnFire.SetActive(false);
                Invoke(nameof(ReEnableDisabledProjectile), 3);
            }

            // --- Play shot sound ---
            if (source != null)
            {
                if (source.transform.IsChildOf(transform))
                {
                    source.pitch = Random.Range(audioPitch.x, audioPitch.y);
                    source.PlayOneShot(GunShotClip);
                }
                else
                {
                    AudioSource newAS = Instantiate(source);
                    if (newAS != null)
                    {
                        newAS.pitch = Random.Range(audioPitch.x, audioPitch.y);
                        newAS.PlayOneShot(GunShotClip);
                        Destroy(newAS.gameObject, 4);
                    }
                }
            }
        }

        private void ReEnableDisabledProjectile()
        {
            if (reloadSource != null) reloadSource.Play();
            if (projectileToDisableOnFire != null) projectileToDisableOnFire.SetActive(true);
        }
    }
}
