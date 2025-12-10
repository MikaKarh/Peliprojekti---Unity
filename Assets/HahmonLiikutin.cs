using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class HahmonLiikutin : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("Liikkuminen")]
    [SerializeField] private float liikkumisVoima = 50f;
    [SerializeField] private float kaantymisVoima = 30f;
    [SerializeField] private float maksimiNopeus = 10f;
    [SerializeField] private float vaimentamisKerroin = 0.92f;

    [Header("Kamera-asetukset")]
    [SerializeField] private Transform kamera;
    [SerializeField] private float hiiriHerkkyys = 100f;
    [SerializeField] private float kameraMinKulma = -80f;
    [SerializeField] private float kameraMaxKulma = 80f;

    [Header("Animaatio-asetukset")]
    [SerializeField] private float animaatioTasoitus = 5f;

    [Header("Esineiden käsittely")]
    [SerializeField] private Vector3 kannettavaEsineOffset = new Vector3(0f, 1.5f, 0f);
    [SerializeField] private Vector3 pudotusOffset = new Vector3(0f, 0f, 2f);

    private Rigidbody rb;
    private UINautto uiManager;
    private Animator animator;

    private InputAction movementAction;
    private InputAction lookAction;
    private InputAction dropAction;

    private Vector2 liikeSyote;
    private Vector2 katseluSyote;

    private float xKierto = 0f;
    private float yKierto = 0f;

    private float nykyinenAnimaationNopeus = 0f;

    private Transform kannettavaEsine = null;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        if (rb == null)
        {
            Debug.LogError("Rigidbody puuttuu hahmosta!");
            enabled = false;
            return;
        }

        if (animator == null)
        {
            Debug.LogWarning("Animator puuttuu hahmosta!");
        }

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (inputActions != null)
        {
            var gameplayMap = inputActions.FindActionMap("Gameplay");
            if (gameplayMap != null)
            {
                movementAction = gameplayMap.FindAction("Movement");
                lookAction = gameplayMap.FindAction("Look");
                dropAction = gameplayMap.FindAction("Drop");

                if (movementAction != null)
                {
                    movementAction.performed += OnMovement;
                    movementAction.canceled += OnMovement;
                }

                if (lookAction != null)
                {
                    lookAction.performed += OnLook;
                    lookAction.canceled += OnLook;
                }

                if (dropAction != null)
                {
                    dropAction.performed += OnDrop;
                }
            }
            else
            {
                Debug.LogError("Action map error!");
            }
        }
        else
        {
            Debug.LogError("Input Actions error!");
        }
    }

    void Start()
    {
        if (kamera == null)
        {
            if (Camera.main != null)
            {
                kamera = Camera.main.transform;
            }
            else
            {
                Debug.LogError("Kamera puuttuu!");
            }
        }

        if (kamera != null)
        {
            xKierto = kamera.localEulerAngles.x;
            if (xKierto > 180f) xKierto -= 360f;
        }
        yKierto = transform.eulerAngles.y;

        GameObject managerObj = GameObject.Find("KenttaManageri");
        if (managerObj != null)
        {
            uiManager = managerObj.GetComponent<UINautto>();
            if (uiManager == null)
            {
                Debug.LogError("UINautto-komponentti puuttuu KenttaManageri-objektista!");
            }
        }
        else
        {
            Debug.LogError("KenttaManageri-objektia ei löytynyt!");
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnEnable()
    {
        inputActions?.Enable();
    }

    void OnDisable()
    {
        inputActions?.Disable();
    }

    void Update()
    {
        KameranLiike();
        Animaatiot();

        if (kannettavaEsine != null)
        {
            Vector3 tavoitePaikka = transform.TransformPoint(kannettavaEsineOffset);
            kannettavaEsine.position = tavoitePaikka;
        }
    }

    void FixedUpdate()
    {
        KasitteleHahmonLiike();
        RajoitaNopeus();
    }


    void Animaatiot()
    {
        if (animator == null) return;

        Vector3 vaakasuuntainenNopeus = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float todellinenNopeus = vaakasuuntainenNopeus.magnitude;

        float tavoiteNopeus = Mathf.Clamp01(todellinenNopeus / maksimiNopeus);

        nykyinenAnimaationNopeus = Mathf.Lerp(
            nykyinenAnimaationNopeus,
            tavoiteNopeus,
            Time.deltaTime * animaatioTasoitus
        );

        animator.SetFloat("Speed", nykyinenAnimaationNopeus);
    }

    void OnMovement(InputAction.CallbackContext context)
    {
        liikeSyote = context.ReadValue<Vector2>();
    }

    void OnLook(InputAction.CallbackContext context)
    {
        katseluSyote = context.ReadValue<Vector2>();
    }

    void OnDrop(InputAction.CallbackContext context)
    {
        if (context.performed && kannettavaEsine != null)
        {
            PudotaEsine();
        }
    }


    void KasitteleHahmonLiike()
    {
        if (Mathf.Abs(liikeSyote.y) > 0.01f)
        {
            Vector3 liikevektori = new Vector3(0f, 0f, liikeSyote.y);
            rb.AddRelativeForce(liikevektori * liikkumisVoima, ForceMode.Force);
        }

        if (Mathf.Abs(liikeSyote.x) > 0.01f)
        {
            Vector3 sivuvektori = new Vector3(liikeSyote.x, 0f, 0f);
            rb.AddRelativeForce(sivuvektori * liikkumisVoima * 0.7f, ForceMode.Force);
        }

        if (Mathf.Abs(liikeSyote.x) > 0.01f)
        {
            Vector3 kaantymisvektori = new Vector3(0f, liikeSyote.x, 0f);
            rb.AddRelativeTorque(kaantymisvektori * kaantymisVoima, ForceMode.Force);
        }

        rb.linearVelocity = rb.linearVelocity * vaimentamisKerroin;
        rb.angularVelocity = rb.angularVelocity * vaimentamisKerroin;
    }

    void RajoitaNopeus()
    {
        Vector3 vaakasuuntainenNopeus = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (vaakasuuntainenNopeus.magnitude > maksimiNopeus)
        {
            Vector3 rajoitettuNopeus = vaakasuuntainenNopeus.normalized * maksimiNopeus;
            rb.linearVelocity = new Vector3(rajoitettuNopeus.x, rb.linearVelocity.y, rajoitettuNopeus.z);
        }
    }

    void KameranLiike()
    {
        if (kamera == null) return;

        float hiiriX = katseluSyote.x * hiiriHerkkyys * Time.deltaTime;
        float hiiriY = katseluSyote.y * hiiriHerkkyys * Time.deltaTime;

        yKierto += hiiriX;
        transform.rotation = Quaternion.Euler(0f, yKierto, 0f);

        xKierto -= hiiriY;
        xKierto = Mathf.Clamp(xKierto, kameraMinKulma, kameraMaxKulma);
        kamera.localRotation = Quaternion.Euler(xKierto, 0f, 0f);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (kannettavaEsine == null)
        {
            string esineNimi = collision.gameObject.name;

            if (esineNimi == "ilmastointiteippi" ||
                esineNimi == "tyokalupakki" ||
                esineNimi == "sorkkarauta" ||
                esineNimi == "taskulamppu")
            {
                Debug.Log("Player collision: " + esineNimi);

                kannettavaEsine = collision.transform;

                Rigidbody esineRB = kannettavaEsine.GetComponent<Rigidbody>();
                if (esineRB != null)
                {
                    esineRB.isKinematic = true;
                    esineRB.useGravity = false;
                }

                Collider esineCollider = kannettavaEsine.GetComponent<Collider>();
                if (esineCollider != null)
                {
                    esineCollider.enabled = false;
                }

                if (uiManager != null)
                {
                    uiManager.AsetaUI(esineNimi, true);
                }
            }
        }
    }

    void PudotaEsine()
    {
        if (kannettavaEsine == null) return;

        Vector3 pudotusPaikka = transform.TransformPoint(pudotusOffset);
        kannettavaEsine.position = pudotusPaikka;

        Rigidbody esineRB = kannettavaEsine.GetComponent<Rigidbody>();
        if (esineRB != null)
        {
            esineRB.isKinematic = false;
            esineRB.useGravity = true;
            esineRB.linearVelocity = Vector3.zero;
            esineRB.angularVelocity = Vector3.zero; 
        }

        Collider esineCollider = kannettavaEsine.GetComponent<Collider>();
        Collider hahmonCollider = GetComponent<Collider>();

        if (esineCollider != null)
        {
            esineCollider.enabled = true;

            if (hahmonCollider != null)
            {
                Physics.IgnoreCollision(esineCollider, hahmonCollider, true);
                Invoke(nameof(EnableCollisionWithDroppedItem), 0.5f);
            }
        }

        if (uiManager != null)
        {
            uiManager.AsetaUI(null, false);
        }

        viimeisinPudotettuEsine = esineCollider;

        kannettavaEsine = null;
        Debug.Log("Esine pudotettu");
    }

    private Collider viimeisinPudotettuEsine = null;

    void EnableCollisionWithDroppedItem()
    {
        if (viimeisinPudotettuEsine != null)
        {
            Collider hahmonCollider = GetComponent<Collider>();
            if (hahmonCollider != null)
            {
                Physics.IgnoreCollision(viimeisinPudotettuEsine, hahmonCollider, false);
                viimeisinPudotettuEsine = null;
            }
        }
    }

    void OnDestroy()
    {
        if (movementAction != null)
        {
            movementAction.performed -= OnMovement;
            movementAction.canceled -= OnMovement;
        }

        if (lookAction != null)
        {
            lookAction.performed -= OnLook;
            lookAction.canceled -= OnLook;
        }

        if (dropAction != null)
        {
            dropAction.performed -= OnDrop;
        }
    }
}