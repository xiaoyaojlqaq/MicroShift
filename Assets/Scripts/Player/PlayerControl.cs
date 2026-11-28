using DG.Tweening;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using System.Collections;
using System;
using Cinemachine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerControl : MonoBehaviour
{
    [HideInInspector]public Transform Birthplace;

    [SerializeField, Min(0f)] private float runSpeed = 10f;
    [SerializeField, Min(0f)] private float jumpForce = 5f;
    [SerializeField, Min(0f)] private float strengthJumpForce = 10f;
    [SerializeField]private float currJumpForce;

    [SerializeField, Range(0.01f, 2f)] private float bodyShapeShiftScale = 0.5f;
    [SerializeField, Range(0.01f, 2f)] private float bodyShapeNumShiftScale = 0.5f;
    float currBodyShapeNumShiftScale;
    public Transform canvas;

    [Header("Shape Shift")]
    public int maxShapeShiftTime;
    float currShapeShiftTime;
    public Image shapeShiftTimeBar;
    public Image shapeShiftTimeImage;

    [FormerlySerializedAs("collider2D")]
    [SerializeField, Tooltip("Collider used for ground checks (usually the foot collider).")]
    private Collider2D groundCollider;
    [SerializeField] private ParticleSystem moveEffect;
    [SerializeField] private ParticleSystem jumpEffect;

    [HideInInspector]public Rigidbody2D body;
    Animator animator;
    private InputManager inputManager;
    private Vector3 initialScale;
    [SerializeField]private float facingDirection;
    private int groundLayers;
    private Vector2 pendingMovement;



    public bool isInGround;
    private bool isBodyShifted;
    bool isChangingBody;
    private bool jumpRequested;
    private bool inputsBound;
    private bool isStrengthJump;
    public static bool canMove;

    //time space shift
    [SerializeField]private Vector2 originPos;
    [SerializeField]private int originScene;

    [SerializeField]private Vector2 shiftPos;
    [SerializeField]public int shiftScene;

    bool isInOriginScene;

    [HideInInspector]public bool isEnterDialogue;

    public GameObject DialogueImage;
    [HideInInspector]public LocalizeStringEvent stringEvent;

    public bool canTimeSpaceShift;

    public static Action<bool> deathAction;
    public CinemachineVirtualCamera virtualCamera;
    public GameObject ShiftTipCanvas;
    public GameObject ReturnTipCanvas;
    [HideInInspector] public static bool isAcceptTask;
    [HideInInspector] public static bool isFinshTask;

    public GameObject interActionTipCanvas;
    public static Action<bool> interAction;
    public static bool isDead;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        initialScale = transform.localScale;
        isInOriginScene = true;
        facingDirection = Mathf.Sign(initialScale.x);
        if (Mathf.Approximately(facingDirection, 0f))
        {
            facingDirection = 1f;
        }

        if (groundCollider == null)
        {
            groundCollider = GetComponentInChildren<CapsuleCollider2D>();
        }

        if (groundCollider == null)
        {
            groundCollider = GetComponentInChildren<Collider2D>();
        }

        if (moveEffect == null)
        {
            moveEffect = GetComponentInChildren<ParticleSystem>();
        }

        groundLayers = LayerMask.GetMask("Ground");
    }

    private void Start()
    {
        shiftScene = 0;
        virtualCamera.m_Lens.OrthographicSize = 4.1f;
        deathAction = Dead;
        canTimeSpaceShift = false;
        canMove = true;
        currJumpForce = jumpForce;
        currShapeShiftTime = maxShapeShiftTime;
        stringEvent = GetComponent<LocalizeStringEvent>();
        BindInput();
        if (inputManager == null)
        {
            Debug.LogError("InputManager instance was not found in the scene.", this);
            enabled = false;
        }
        interAction = (bool isbool) =>
        {
            interActionTipCanvas.SetActive(isbool);
        };
    }
/*
    private void OnEnable()
    {
        BindInput();
    }
*/
    private void BindInput()
    {
        if (inputsBound)
        {
            return;
        }

        inputManager = InputManager.Instance;
        if (inputManager == null)
        {
            return;
        }

        inputManager.MovePerformed += Move;
        inputManager.MoveCanceled += MoveEnd;
        inputManager.BodyShapeShiftPerformed += BodyShapeShiftPerformed;
        inputManager.BodyShapeShiftCanceled += BodyShapeShiftCanceled;
        //inputManager.BodyShapeShiftPerformed += BodyShapeShiftPerformed;
        inputManager.Time_spaceShiftPerformed += Time_spaceShift;
        inputManager.JumpPerformed += JumpPerformed;
        inputManager.JumpCanceled += JumpCanleled;
        inputManager.JumpStarted += JumpStarted;
        inputsBound = true;
    }
    private void Update()
    {
        canTimeSpaceShift = (isAcceptTask && !(TimeSpaceShiftShaderControl.instance.playable.state == UnityEngine.Playables.PlayState.Playing) && !WorldTime.isDaytime && shiftScene != 0 && NPCControl.IsSleep) || (isFinshTask);
        if (canTimeSpaceShift && isAcceptTask) ShiftTipCanvas.SetActive(true);
        else if (isFinshTask) ReturnTipCanvas.SetActive(true);
        else{ ShiftTipCanvas.SetActive(false); ReturnTipCanvas.SetActive(false); }

        if (Birthplace == null)
        {
            Birthplace = GameObject.Find("Birthplace").transform;
            transform.position = Birthplace.position;
        }
        ShapeShiftTimeReStore();
        BodyShapeShiftUpdated();
    }

    private void FixedUpdate()
    {
        if (canMove)
        {
            body.velocity = new Vector2(pendingMovement.x * runSpeed * currBodyShapeNumShiftScale, body.velocity.y);
            animator.SetFloat("speed", Mathf.Abs(pendingMovement.x));
        }
        else
        {
            animator.SetFloat("speed", 0);
            body.velocity = new Vector2(0, body.velocity.y);
            StopMoveEffect();
        }

        if (jumpRequested && isInGround)
        {
            animator.SetTrigger("JumpTrigger");
            jumpRequested = false;
            body.AddForce(Vector2.up * currJumpForce * currBodyShapeNumShiftScale, ForceMode2D.Impulse);
            AudioManager.instance.PlayAudio(AudioClipType.PlayerJump);

        }
        else if (isStrengthJump && isInGround)
        {
            isStrengthJump = false;
            body.AddForce(Vector2.up * currJumpForce * currBodyShapeNumShiftScale, ForceMode2D.Impulse);
            AudioManager.instance.PlayAudio(AudioClipType.PlayerJump);

        }
        else
        {
            jumpRequested = false;
            isStrengthJump = false;
        }
    }

    private void LateUpdate()
    {
        canvas.position = transform.position;
    }
    /*
    private void OnDisable()
    {
        if (inputsBound && inputManager != null)
        {
            inputManager.MovePerformed -= Move;
            inputManager.MoveCanceled -= MoveEnd;
            inputManager.BodyShapeShiftStarted -= BodyShapeShift;
        }

        inputsBound = false;
        pendingMovement = Vector2.zero;
        jumpRequested = false;
        StopMoveEffect();
    }
    */
    private void Move(InputAction.CallbackContext context)
    {
        if (Time.timeScale == 0) return;
        Vector2 movement = context.ReadValue<Vector2>();
        if (Mathf.Abs(movement.x) > 0.01f)
        {
            if (isInGround) PlayMoveEffect();
            else StopMoveEffect();
            facingDirection = Mathf.Sign(movement.x);
            ApplyScale();
        }

        pendingMovement = movement;
        if (!canMove) return;
        if (isInGround)
        {
            AudioManager.instance.PlayAudio(AudioClipType.PlayerRun);
        }
    }

    private void MoveEnd(InputAction.CallbackContext context)
    {
        pendingMovement = Vector2.zero;
        StopMoveEffect();
        AudioManager.instance.PlayAudio(AudioClipType.PlayerNone);
    }

    private void JumpStarted(InputAction.CallbackContext context)
    {
        //if (context.interaction is TapInteraction)
        //{
        //    currJumpForce = jumpForce;
        //    jumpRequested = true;
        //}
        //if(context.duration < 0.5)
        //{
        //    Debug.Log("started");
        //    jumpRequested = true;
        //}
    }
    private void JumpPerformed(InputAction.CallbackContext context)
    {
        if (context.interaction is TapInteraction)
        {
            //Debug.Log("JumpPerformed");
            //currJumpForce = jumpForce;
            //if (context.duration < 0.5)
            //{
            //    Debug.Log("0.5");
            //    jumpRequested = true;
            //}
            //else if (context.duration < 5 && context.duration >= 0.5)
            //{
            //    currJumpForce += (float)context.duration * 3;
            //    currJumpForce = Mathf.Clamp(currJumpForce, jumpForce, strengthJumpForce);
            //    isStrengthJump = true;
            //    jumpEffect.Stop();
            //}


            Debug.Log("JumpPerformed");
            currJumpForce = jumpForce;
            jumpRequested = true;
        }
        if (context.interaction is HoldInteraction)
        {
            currJumpForce = jumpForce;
            currJumpForce += (float)context.duration * 1.5f;
            currJumpForce = Mathf.Clamp(currJumpForce, jumpForce, strengthJumpForce);
            isStrengthJump = true;
            jumpEffect.Stop();
            animator.SetTrigger("StrengthJump2");
            canMove = true;
        }
    }

    void JumpCanleled(InputAction.CallbackContext context)
    {
        if (context.interaction is HoldInteraction)
        {
            if (context.duration <= 3.5 && context.duration >= 0.3)
            {
                currJumpForce = jumpForce;
                currJumpForce += (float)context.duration * 1.5f;
                currJumpForce = Mathf.Clamp(currJumpForce, jumpForce, strengthJumpForce);
                isStrengthJump = true;
                jumpEffect.Stop();
                animator.SetTrigger("StrengthJump2");
                canMove = true;
            }
        }
        if (context.interaction is TapInteraction)
        {
            animator.SetTrigger("StrengthJump");
            jumpEffect.Play();
            canMove = false;
        }

    }


    private void BodyShapeShiftPerformed(InputAction.CallbackContext context)
    {
        shapeShiftTimeBar.gameObject.SetActive(true);
        isBodyShifted = true;
        isChangingBody = true;
        ApplyScale();
    }
    private void BodyShapeShiftCanceled(InputAction.CallbackContext context)
    {
        isBodyShifted = false;
        isChangingBody = true;
        ApplyScale();
    }
    private void BodyShapeShiftUpdated()
    {
        if (isBodyShifted && currShapeShiftTime > 0)
        {
            currShapeShiftTime -= Time.deltaTime;
            currShapeShiftTime = Mathf.Clamp(currShapeShiftTime, 0, maxShapeShiftTime);
        }
        if (currShapeShiftTime <= 0)
        {
            isBodyShifted = false;
            ApplyScale();
        }
    }

    void ShapeShiftTimeReStore()
    {
        if (!isBodyShifted && currShapeShiftTime < maxShapeShiftTime)
        {
            currShapeShiftTime += Time.deltaTime;
            currShapeShiftTime = Mathf.Clamp(currShapeShiftTime, 0, maxShapeShiftTime);
        }
        else if(!isBodyShifted && currShapeShiftTime >= maxShapeShiftTime)
        {
            shapeShiftTimeBar.gameObject.SetActive(false);
        }
        shapeShiftTimeImage.fillAmount = currShapeShiftTime / maxShapeShiftTime;
    }

    private void ApplyScale()
    {
        currBodyShapeNumShiftScale = isBodyShifted ? bodyShapeNumShiftScale : 1f;
        float shapeScale = isBodyShifted ? bodyShapeShiftScale : 1f;
        if (!isChangingBody)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(initialScale.x) * facingDirection * shapeScale,
                initialScale.z * shapeScale,
                initialScale.z);
        }
        else
        {
            transform.localScale= new Vector3(
                Mathf.Abs(transform.localScale.x) * facingDirection,
                transform.localScale.y,
                initialScale.z);
            transform.DOScale(new Vector3(Mathf.Abs(initialScale.x) * facingDirection * shapeScale,
                initialScale.z * shapeScale,
                initialScale.z), 0.2f).OnComplete(() =>
                {
                    isChangingBody = false;
                });
            
        }
    }

    private void PlayMoveEffect()
    {
        if (moveEffect != null)
        {
            moveEffect.Play();
        }
    }

    private void StopMoveEffect()
    {
        if (moveEffect != null)
        {
            moveEffect.Stop();
        }
    }

    public void Time_spaceShift(InputAction.CallbackContext ctx) 
    {

        if (!canTimeSpaceShift) return;
        TimeSpaceShiftShaderControl.instance.PlayAnima();
        StartCoroutine(Time_spaceShiftDelay());
        isAcceptTask = false;
        isFinshTask = false;
    }
    
    public void Time_spaceShift(int shiftScene, Vector2 shiftPosition)
    {
        if (isInOriginScene)
        {
            isAcceptTask = false;
            //originPos = new Vector2(transform.position.x, transform.position.y);
            originScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(shiftScene);
            //transform.position = shiftPosition;
            virtualCamera.m_Lens.OrthographicSize = 7f;
        }
        else
        {
            isAcceptTask = false;
            isFinshTask = false;
            //shiftPos = new Vector2(transform.position.x, transform.position.y);
            this.shiftScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(originScene);
            //transform.position = originPos;
            virtualCamera.m_Lens.OrthographicSize = 4.1f;
        }
        isInOriginScene = !isInOriginScene;
    }

    IEnumerator Time_spaceShiftDelay()
    {
        yield return new WaitForSeconds(3);
        Time_spaceShift(shiftScene, shiftPos);

    }
    void Dead(bool isDead)
    {

        if (isDead)
        {
            animator.SetBool("isDead", true);
        }
        else
        {
            animator.SetBool("isDead", false);
            canMove = true;
            transform.position = Birthplace.position;
        }
    }
    private void OnValidate()
    {
        // Keep a zero or negative shape scale from making the player disappear in play mode.
        if (bodyShapeShiftScale <= 0f)
        {
            bodyShapeShiftScale = 0.01f;
        }
    }
}
