using System.Collections;
using System.Collections.Generic;
using UnityEngine;


    [RequireComponent(typeof(PlayerInput))]

    public class Player : MonoBehaviour
    {
        [field:Header("References")]
        [field:SerializeField]public PlayerSO Data {  get; private set; }

        [field:Header("Collions")]
        [field:SerializeField] public PlayerCapsuleColliderUtility ColliderUtility { get; private set; }
        [field: SerializeField] public PlayerLayerData LayerData { get; private set; }

        [field:Header("Cameras")]
        [field:SerializeField] public PlayerCameraUtility CameraUtility { get; private set; }

        [field: Header("Aminations")]
        [field: SerializeField] public PlayerAnimationData AnimationData { get; private set; }

        public Rigidbody Rigidbody { get; private set; }

        public Animator Animator { get; private set; }

        public PlayerInput Input { get; private set; }
        public Transform MainCameraTransform { get; private set; }

        private PlayerMovemStateMachine movementStateMachine;

        public GameInputManager gameInputManager;

        [Header("武器物体（编辑器默认取消勾选失活）")]
        public GameObject weapon;

        [Header("角色手腕父节点")]
        public Transform wrist;

        [Header("角色脚步声")] 
        public AudioSource footStepAudioSource;
 
        private void Awake()
        {
            Rigidbody = GetComponent<Rigidbody>();
            Animator = GetComponentInChildren<Animator>();
            Input = GetComponent<PlayerInput>();

            ColliderUtility.Initialize(gameObject);
            ColliderUtility.CalculateCapsuleColliderDimensions();
            CameraUtility.Initialize();
            AnimationData.Initialize();

            MainCameraTransform = Camera.main.transform;

            movementStateMachine = new PlayerMovemStateMachine(this);

            gameInputManager = GameInputManager.MainInstance;
          
    }

        private void OnValidate()
        {
            ColliderUtility.Initialize(gameObject);
            ColliderUtility.CalculateCapsuleColliderDimensions();
        }


        private void Start()
        {
            movementStateMachine.ChangeState(movementStateMachine.IdlingState);
           
        }

        private void OnTriggerEnter(Collider collider)
        {
            movementStateMachine.OnTriggerEnter(collider);
        }

        private void OnTriggerExit(Collider collider)
        {
            movementStateMachine.OnTriggerExit(collider);
        }

        private void Update()
        {
            
            movementStateMachine.HandleInput();
           
            
            movementStateMachine.Update();
          
        }

        private void FixedUpdate()
        {         
            movementStateMachine.physicsUpdate();
        }

        public void OnMovementStateAnimationEnterEvent()
        {
            movementStateMachine.OnAnimationEnterEvent();
        }

        public void OnMovementStateAnimationExitEvent()
        {
            movementStateMachine.OnAnimationExitEvent();
        }

        public void OnMovementStateAnimationTranistionEvent()
        {
            movementStateMachine.OnAnimationTransitionEvent();
        }

       

}
