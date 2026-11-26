using UnityEngine;
using UnityEngine.Events;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Anexe ao objeto raiz Caju, junto ao Rigidbody2D e BoxCollider2D.
// Preserva as dez ações originais e acrescenta baladeira, parede e superpoder.
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class CajuController2D : MonoBehaviour
{
    [Header("Referências (encontradas automaticamente)")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    [Header("Movimento")]
    [Min(0)] public float walkSpeed = 3.5f;
    [Min(0)] public float runSpeed = 6f;
    [Min(0)] public float crouchSpeed = 1.4f;
    [Min(1)] public float acceleration = 45f;
    [Min(1)] public float deceleration = 55f;
    [Min(0.1f)] public float gravityScale = 3f;
    [Header("Pulo")]
    [Min(0.1f)] public float jumpSpeed = 9f;
    public bool allowDoubleJump = true;
    [Range(.5f, 1.2f)] public float doubleJumpMultiplier = 1f;
    public UnityEvent onAirJump = new UnityEvent();
    bool airJumpUsed;
    public bool CanDoubleJump => allowDoubleJump && !airJumpUsed && !grounded;
    public void ResetAirActions() { airJumpUsed = false; airDashUsed = false; }
    [Range(0, 0.3f)] public float coyoteTime = 0.12f;
    [Range(0, 0.3f)] public float jumpBuffer = 0.12f;
    [Range(0.1f, 1)] public float jumpReleaseMultiplier = 0.5f;
    [Header("Dash")]
    [Min(0)] public float dashSpeed = 12f;
    [Min(0.02f)] public float dashDuration = 0.18f;
    [Min(0)] public float dashCooldown = 0.45f;
    public bool allowAirDash = true;
    [Header("Deslizar")]
    [Min(0)] public float slideSpeed = 7f;
    [Min(0.02f)] public float slideDuration = 0.45f;
    [Min(0)] public float slideCooldown = 0.3f;
    [Header("Abaixar / chão / teto")]
    [Tooltip("Layers sólidas: inclua a layer da plataforma. Everything funciona inicialmente.")]
    public LayerMask solidLayers = ~0;
    [Min(0.01f)] public float groundCheckDistance = 0.06f;
    [Range(0.3f, 0.9f)] public float crouchHeightMultiplier = 0.55f;
    [Header("Ataque / dano / celebração")]
    [Min(0)] public float attackCooldown = 0.15f;
    [Range(0, 1)] public float attackImpactFraction = 0.35f;
    [Min(0.1f)] public float hurtDuration = 0.6f;
    [Min(0)] public float damageInvulnerability = 0.8f;
    [Min(0)] public float hurtHorizontalImpulse = 4f;
    [Min(0)] public float hurtVerticalImpulse = 3f;
    [Tooltip("H permite visualizar dano. Desative quando ligar aos ataques dos inimigos.")]
    public bool enableDamageTestKey = true;
    [Header("Baladeira (K)")]
    [Min(1)] public int maxStones=12;
    [Min(0)] public int stones=12;
    public UnityEvent onEmptyShot = new UnityEvent();
    public int ReloadStones(int amount) { int before=stones; stones=Mathf.Clamp(stones+Mathf.Max(0,amount),0,maxStones); return stones-before; }
    public void CelebrateFinish() {
        powerPending=false;EndPower();ClearRequests();specialAction=-1;
        if(body){body.gravityScale=0;BodyVelocity=Vector2.zero;}
        SetCrouched(false);SetAnimation(Celebrate,true);
        enabled=false;
    }
    public float CelebrationDuration => clipLengths[Celebrate]>0?clipLengths[Celebrate]:2;
    public Transform projectileOrigin;
    public Sprite projectileSprite;
    [Tooltip("Pode ficar vazio: cria uma pedra simples automaticamente.")]
    public CajuProjectile2D projectilePrefab;
    public Vector2 projectileOffset = new Vector2(0.65f, 0.85f);
    [Min(0.1f)] public float projectileSpeed = 12f;
    [Min(0.1f)] public float projectileLifetime = 2f;
    [Min(0.01f)] public float projectileRadius = 0.05f;
    [Min(1)] public int projectileDamage = 1;
    public LayerMask projectileCollisionLayers = ~0;
    [Range(0, 1)] public float rangedReleaseFraction = 0.5f;
    [Min(0)] public float rangedCooldown = 0.3f;
    [Header("Parede / muro")]
    public bool allowWallSlide = true;
    public bool requireInputTowardWall = true;
    public bool allowWallJump = true;
    [Min(0.01f)] public float wallCheckDistance = 0.08f;
    [Min(0.1f)] public float wallSlideSpeed = 2f;
    [Min(0.1f)] public float wallJumpHorizontalSpeed = 6f;
    [Min(0.1f)] public float wallJumpVerticalSpeed = 9f;
    [Range(0.05f, 0.5f)] public float wallJumpControlLock = 0.18f;
    [Header("Superpoder (U)")]
    [Tooltip("-1: ilimitado; 0 ou mais: cargas coletadas na fase.")]
    public int superpowerCharges=-1;
    [Min(0.1f)] public float superpowerDuration = 8f;
    [Min(0)] public float superpowerCooldown = 12f;
    [Min(1)] public float superpowerMoveMultiplier = 1.35f;
    [Min(1)] public float superpowerJumpMultiplier = 1.15f;
    [Min(1)] public int superpowerDamageMultiplier = 2;
    public bool superpowerInvulnerability = false;
    [Header("Novos eventos")]
    public UnityEvent onRangedShot = new UnityEvent();
    public UnityEvent onWallJump = new UnityEvent();
    public UnityEvent onSuperpowerStarted = new UnityEvent();
    public UnityEvent onSuperpowerEnded = new UnityEvent();
    public UnityEvent onPowerPulse = new UnityEvent();
    public float powerPulseCooldown=1.2f;
    float nextPowerPulse;
    bool dead;
    Vector3 deathVisualPosition,deathVisualScale;
    Quaternion deathVisualRotation;
    public bool IsDead => dead;
    public float DeathDuration=1.4f;
    public void Morrer()
    {
        if(dead) return;
        dead=true;powerPending=false;EndPower();ClearRequests();
        if(spriteRenderer){deathVisualPosition=spriteRenderer.transform.localPosition;deathVisualScale=spriteRenderer.transform.localScale;deathVisualRotation=spriteRenderer.transform.localRotation;}
        if(body) BodyVelocity=Vector2.zero;
        if(animator){animator.speed=1;animator.SetInteger(ActionParameter,13);animator.Play("morte",0,0);}
    }
    public void Reviver(){dead=false;ResetAirActions();specialAction=-1;currentAnimation=-1;if(spriteRenderer){spriteRenderer.transform.localPosition=deathVisualPosition;spriteRenderer.transform.localScale=deathVisualScale;spriteRenderer.transform.localRotation=deathVisualRotation;}if(animator){animator.speed=1;animator.SetInteger(ActionParameter,Idle);animator.Play("parado",0,0);}}
    [Header("Eventos para ligar ao restante do jogo")]
    public UnityEvent onJump = new UnityEvent();
    public UnityEvent onDash = new UnityEvent();
    [Tooltip("Disparado no momento do golpe. Conecte aqui sua hitbox, projétil ou combate.")]
    public UnityEvent onAttackImpact = new UnityEvent();
    public UnityEvent onDamage = new UnityEvent();
    [Header("Estado (somente leitura durante Play)")]
    [SerializeField] bool grounded;
    [SerializeField] bool crouched;

    const int Idle = 0, Walk = 1, Run = 2, Jump = 3, Dash = 4,
        Crouch = 5, Attack = 6, Hurt = 7, Celebrate = 8, Slide = 9,
        Ranged = 10, WallSlide = 11, Power = 12;
    static readonly string[] States = {
        "parado", "andando", "correndo", "pulando", "dash", "abaixando",
        "atacando", "dano", "celebrando", "deslizando",
        "baladeira", "parede_deslizando", "superpoder"
    };
    static readonly int ActionParameter = Animator.StringToHash("Acao");
    readonly RaycastHit2D[] groundHits = new RaycastHit2D[16];
    readonly Collider2D[] ceilingHits = new Collider2D[16];
    readonly float[] clipLengths = new float[13];
    readonly bool[] availableStates = new bool[13];
    readonly RaycastHit2D[] wallHits = new RaycastHit2D[16];
    bool rangedRequested, powerRequested, rangedShotSent, touchingWall, wallSliding, powerPending;
    int wallSide;
    float nextRanged, nextPower, powerUntil, wallJumpControlUntil;
    Rigidbody2D body;
    BoxCollider2D bodyCollider;
    Vector2 standingSize, standingOffset;
    float originalGravity, lastGroundTime = float.NegativeInfinity;
    float jumpRequestedAt = float.NegativeInfinity;
    float actionUntil, actionStartedAt, actionDuration, nextDash, nextSlide, nextAttack, invulnerableUntil;
    float dashVerticalVelocity;
    int facing = 1, currentAnimation = -1, specialAction = -1;
    bool airDashUsed, attackImpactSent, ready, animationReady;
    bool jumpReleased, dashRequested, slideRequested, attackRequested, celebrateRequested, hurtRequested;
    float horizontal;
    bool runHeld, crouchHeld;

    // Compila somente a API disponível na versão do editor.
    Vector2 BodyVelocity
    {
        get
        {
#if UNITY_6000_0_OR_NEWER
            return body.velocity;
#else
            return body.velocity;
#endif
        }
        set
        {
#if UNITY_6000_0_OR_NEWER
            body.velocity = value;
#else
            body.velocity = value;
#endif
        }
    }

    public bool IsGrounded => grounded;
    public bool IsCrouched => crouched;
    public bool IsWallSliding => wallSliding;
    public bool IsSuperpowerActive => Time.time < powerUntil;
    public float SuperpowerTimeRemaining => Mathf.Max(0, powerUntil - Time.time);
    public float SuperpowerCooldownRemaining => Mathf.Max(0, nextPower - Time.time);
    float MoveMultiplier => IsSuperpowerActive ? superpowerMoveMultiplier : 1f;
    float JumpMultiplier => IsSuperpowerActive ? superpowerJumpMultiplier : 1f;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<BoxCollider2D>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        standingSize = bodyCollider.size;
        standingOffset = bodyCollider.offset;
        originalGravity = body.gravityScale;
        body.bodyType = RigidbodyType2D.Dynamic;
        body.constraints |= RigidbodyConstraints2D.FreezeRotation;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
#if UNITY_6000_0_OR_NEWER
        body.drag = 0f;
#else
        body.drag = 0f;
#endif
        bodyCollider.isTrigger = false;
        facing = spriteRenderer != null && spriteRenderer.flipX ? -1 : 1;
        // Os scripts auxiliares CajuProjectile2D e CajuDamageReceiver2D ficam na mesma pasta Runtime.
        foreach (var component in GetComponentsInChildren<MonoBehaviour>(true))
            if (component != null && (component.GetType().Name == "CajuAnimationPreview" ||
                component.GetType().Name == "CharacterAnimationPreview")) component.enabled = false;
        for (int i = 0; i < clipLengths.Length; i++) clipLengths[i] = 0.75f;
        animationReady = animator != null && animator.runtimeAnimatorController != null;
        if (animationReady)
        {
            animator.applyRootMotion = false;
            animator.Rebind();
            animator.Update(0f);
            bool foundParameter = false;
            foreach (var p in animator.parameters)
                if (p.nameHash == ActionParameter && p.type == AnimatorControllerParameterType.Int)
                    foundParameter = true;
            animationReady = foundParameter;
            foreach (var clip in animator.runtimeAnimatorController.animationClips)
                for (int i = 0; i < States.Length; i++)
                    if (clip.name == States[i]) clipLengths[i] = Mathf.Max(0.02f, clip.length);
            for (int i = 0; i < States.Length; i++)
            {
                availableStates[i] = animator.HasState(0, Animator.StringToHash("Base Layer." + States[i])) ||
                    animator.HasState(0, Animator.StringToHash(States[i]));
                // Missing NEW states never disable the ten existing animations.
                if (i < 10 && !availableStates[i]) animationReady = false;
            }
            if (!availableStates[Ranged] || !availableStates[WallSlide] || !availableStates[Power])
                Debug.LogWarning("Caju: use Tools > Caju Unity 6 > Adicionar novas ações ao Caju para instalar os três estados novos.", this);
            animator.applyRootMotion = false;
        }
        if (!animationReady) Debug.LogWarning("Caju: movimento ativo, mas o Animator precisa dos dez estados do pacote e do parâmetro Int Acao.", this);
        ready = true;
    }

    void OnEnable() { if (ready) body.gravityScale = gravityScale; }
    void OnDisable()
    {
        if (!ready) return;
        body.gravityScale = originalGravity;
        BodyVelocity = new Vector2(0, BodyVelocity.y);
        if (animator != null) animator.speed = 1f;
        // Não expande a colisão dentro de um teto ao desativar o componente.
        if (crouched && CanStand()) SetCrouched(false);
        powerPending = false;
        wallSliding = false;
        EndPower();
        specialAction = -1;
        currentAnimation = -1;
        ClearRequests();
        jumpRequestedAt = float.NegativeInfinity;
    }

    void Update()
    {
        if(dead||Angico.PixelWorld.JourneyInterface.Blocked) return;
        ReadKeyboard();
    }

    void FixedUpdate()
    {
        if(dead) return;
        if (powerUntil > 0 && Time.time >= powerUntil) EndPower();
        if(powerRequested && IsSuperpowerActive && Time.time>=nextPowerPulse){powerRequested=false;nextPowerPulse=Time.time+powerPulseCooldown;onPowerPulse.Invoke();}
        grounded = CheckGround();
        touchingWall = !grounded && CheckWall(out wallSide);
        wallSliding = false;
        if (grounded)
        {
            lastGroundTime = Time.time;
            airDashUsed = false;
            airJumpUsed = false;
        }
        if (hurtRequested && enableDamageTestKey) ReceberDano();
        hurtRequested = false;
        if (specialAction == Slide && !grounded) EndSpecialAction();
        if (specialAction >= 0 && Time.time >= actionUntil) EndSpecialAction();
        if (specialAction >= 0)
        {
            UpdateSpecialAction();
            ClearRequests();
            return;
        }
        if (horizontal != 0 && Time.time >= wallJumpControlUntil) SetFacing(horizontal < 0 ? -1 : 1);
        bool mustCrouch = grounded && crouchHeld;
        if (crouched && !mustCrouch && !CanStand()) mustCrouch = true;
        SetCrouched(mustCrouch);

        bool wallJump = allowWallJump && touchingWall && !grounded &&
            Time.time >= wallJumpControlUntil;
        bool groundJump = grounded || Time.time - lastGroundTime <= coyoteTime;
        bool airJump = !groundJump && !wallJump && allowDoubleJump && !airJumpUsed;
        bool mayJump = groundJump || wallJump || airJump;
        if (Time.time - jumpRequestedAt <= jumpBuffer && mayJump && (!crouched || CanStand()))
        {
            SetCrouched(false);
            float upwardSpeed = jumpSpeed * JumpMultiplier;
            if (airJump) { upwardSpeed *= doubleJumpMultiplier; airJumpUsed = true; }
            if (wallJump)
            {
                SetFacing(-wallSide);
                upwardSpeed = wallJumpVerticalSpeed * JumpMultiplier;
                BodyVelocity = new Vector2(-wallSide * wallJumpHorizontalSpeed * MoveMultiplier, upwardSpeed);
                wallJumpControlUntil = Time.time + wallJumpControlLock;
                touchingWall = false;
                onWallJump.Invoke();
                airJumpUsed = false;
            }
            else BodyVelocity = new Vector2(BodyVelocity.x, upwardSpeed);
            jumpRequestedAt = float.NegativeInfinity;
            lastGroundTime = float.NegativeInfinity;
            grounded = false;
            SetAnimation(Jump, true);
            float flightTime = 2f * upwardSpeed / Mathf.Max(0.1f, Mathf.Abs(Physics2D.gravity.y) * gravityScale);
            if (animationReady) animator.speed = clipLengths[Jump] / flightTime;
            onJump.Invoke();
            if (airJump) onAirJump.Invoke();
        }
        if (jumpReleased && BodyVelocity.y > 0)
            BodyVelocity = new Vector2(BodyVelocity.x, BodyVelocity.y * jumpReleaseMultiplier);
        jumpReleased = false;

        if (dashRequested && Time.time >= nextDash && (grounded || (allowAirDash && !airDashUsed)) && (!crouched || CanStand()))
        {
            SetCrouched(false);
            dashVerticalVelocity = BodyVelocity.y;
            if (!grounded) airDashUsed = true;
            nextDash = Time.time + dashDuration + dashCooldown;
            StartSpecialAction(Dash, dashDuration);
            body.gravityScale = 0;
            BodyVelocity = new Vector2(facing * dashSpeed * MoveMultiplier, 0);
            onDash.Invoke();
        }
        else if (slideRequested && grounded && Time.time >= nextSlide)
        {
            SetCrouched(true);
            nextSlide = Time.time + slideDuration + slideCooldown;
            StartSpecialAction(Slide, slideDuration);
        }
        else if (attackRequested && Time.time >= nextAttack && (!crouched || CanStand()))
        {
            SetCrouched(false);
            float duration = clipLengths[Attack];
            nextAttack = Time.time + duration + attackCooldown;
            StartSpecialAction(Attack, duration);
            attackImpactSent = false;
        }
        else if (rangedRequested && stones <= 0 && Time.time >= nextRanged)
        { nextRanged=Time.time+.6f;onEmptyShot.Invoke(); }
        else if (rangedRequested && stones > 0 && Time.time >= nextRanged && (!crouched || CanStand()))
        {
            SetCrouched(false);
            nextRanged = Time.time + clipLengths[Ranged] + rangedCooldown;
            rangedShotSent = false;
            StartSpecialAction(Ranged, clipLengths[Ranged]);
        }
        else if (powerRequested && superpowerCharges != 0 && grounded && !crouched && !IsSuperpowerActive && Time.time >= nextPower)
        {
            powerPending = true;
            StartSpecialAction(Power, clipLengths[Power]);
        }
        else if (celebrateRequested && grounded && !crouched)
            StartSpecialAction(Celebrate, clipLengths[Celebrate]);
        ClearRequests();
        if (specialAction >= 0) { UpdateSpecialAction(); return; }

        body.gravityScale = gravityScale;
        float speed = (crouched ? crouchSpeed : runHeld ? runSpeed : walkSpeed) * MoveMultiplier;
        float target = horizontal * speed;
        float rate = Mathf.Abs(target) > 0.01f ? acceleration : deceleration;
        if (Time.time >= wallJumpControlUntil)
            BodyVelocity = new Vector2(Mathf.MoveTowards(BodyVelocity.x, target, rate * Time.fixedDeltaTime), BodyVelocity.y);
        wallSliding = allowWallSlide && touchingWall && !grounded && BodyVelocity.y <= 0 &&
            Time.time >= wallJumpControlUntil && (!requireInputTowardWall || horizontal * wallSide > 0);
        if (wallSliding)
        {
            SetFacing(wallSide);
            body.gravityScale = 0;
            BodyVelocity = new Vector2(wallSide * Mathf.Min(walkSpeed, 0.5f), -wallSlideSpeed);
            SetAnimation(WallSlide);
        }
        else if (!grounded) SetAnimation(Jump);
        else if (crouched) SetAnimation(Crouch);
        else if (Mathf.Abs(BodyVelocity.x) > 0.1f) SetAnimation(runHeld ? Run : Walk);
        else SetAnimation(Idle);
    }

    void StartSpecialAction(int action, float duration)
    {
        specialAction = action;
        body.gravityScale = action == Dash ? 0 : gravityScale;
        actionStartedAt = Time.time;
        actionDuration = Mathf.Max(0.02f, duration);
        actionUntil = Time.time + actionDuration;
        SetAnimation(action, true);
        if (animationReady) animator.speed = clipLengths[action] / actionDuration;
    }

    void UpdateSpecialAction()
    {
        Vector2 velocity = BodyVelocity;
        if (specialAction == Dash) velocity = new Vector2(facing * dashSpeed * MoveMultiplier, 0);
        else if (specialAction == Slide) velocity.x = facing * slideSpeed * MoveMultiplier;
        else if (specialAction == Attack || specialAction == Celebrate || specialAction == Ranged || specialAction == Power) velocity.x = 0;
        // No dano, mantém o impulso, amortecendo apenas X; a gravidade continua ativa.
        else if (specialAction == Hurt) velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * 0.2f * Time.fixedDeltaTime);
        BodyVelocity = velocity;
        if (specialAction == Attack && !attackImpactSent && Time.time - actionStartedAt >= actionDuration * attackImpactFraction)
        {
            attackImpactSent = true;
            onAttackImpact.Invoke();
        }
        if (specialAction == Ranged && !rangedShotSent &&
            Time.time - actionStartedAt >= actionDuration * rangedReleaseFraction)
        {
            rangedShotSent = true;
            SpawnProjectile();
        }
    }

    void EndSpecialAction()
    {
        if (specialAction == Dash)
        {
            body.gravityScale = gravityScale;
            BodyVelocity = new Vector2(0, grounded ? 0 : dashVerticalVelocity);
        }
        if (specialAction == Power && powerPending)
        {
            powerPending = false;
            powerUntil = Time.time + superpowerDuration;
            if(superpowerCharges>0) superpowerCharges--;
            nextPower = powerUntil + superpowerCooldown;
            onSuperpowerStarted.Invoke();
            nextPowerPulse=Time.time+powerPulseCooldown;
            onPowerPulse.Invoke();
        }
        specialAction = -1;
        body.gravityScale = gravityScale;
        if (animationReady) animator.speed = 1f;
        currentAnimation = -1;
    }

    void SetAnimation(int action, bool restart = false)
    {
        if (!animationReady) return;
        if (!availableStates[action]) action = action == WallSlide ? Jump : Idle;
        if (currentAnimation == action && !restart) return;
        currentAnimation = action;
        animator.speed = 1f;
        animator.SetInteger(ActionParameter, action);
        animator.Play(States[action], 0, 0f);
    }

    void SetFacing(int direction)
    {
        facing = direction;
        if (spriteRenderer != null) spriteRenderer.flipX = facing < 0;
        // Não inverte transform.localScale: mantém a colisão estável.
    }

    ContactFilter2D SolidFilter()
    {
        var filter = new ContactFilter2D();
        filter.SetLayerMask(solidLayers);
        filter.useTriggers = false;
        return filter;
    }

    bool CheckGround()
    {
        int count = bodyCollider.Cast(Vector2.down, SolidFilter(), groundHits, groundCheckDistance);
        for (int i = 0; i < count; i++)
            if (groundHits[i].collider != null && groundHits[i].rigidbody != body && groundHits[i].normal.y >= 0.65f &&
                !BelowOneWaySurface(groundHits[i].collider) &&
                BodyVelocity.y-(groundHits[i].rigidbody?groundHits[i].rigidbody.velocity.y:0)<=.10f) return true;
        return false;
    }

    bool CanStand()
    {
        if (!crouched) return true;
        Vector3 scale = transform.lossyScale;
        float width = standingSize.x * Mathf.Abs(scale.x) * 0.9f;
        float fullHeight = standingSize.y * Mathf.Abs(scale.y);
        float shortHeight = fullHeight * crouchHeightMultiplier;
        Vector2 center = transform.TransformPoint(standingOffset);
        float bottom = center.y - fullHeight * 0.5f;
        float extra = fullHeight - shortHeight;
        Vector2 topArea = new Vector2(center.x, bottom + shortHeight + extra * 0.5f + 0.01f);
        int count = Physics2D.OverlapBox(topArea, new Vector2(width, Mathf.Max(0.01f, extra - 0.02f)), 0, SolidFilter(), ceilingHits);
        for (int i = 0; i < count; i++)
            if (ceilingHits[i] != null && ceilingHits[i].attachedRigidbody != body) return false;
        return true;
    }
    bool BelowOneWaySurface(Collider2D collider)
    {
        var effector = collider.GetComponent<PlatformEffector2D>();
        return effector && effector.enabled && effector.useOneWay &&
            bodyCollider.bounds.min.y < collider.bounds.max.y - .06f;
    }

    public void SetStandingColliderShape(Vector2 size, Vector2 offset)
    {
        standingSize=size;standingOffset=offset;crouched=false;
        if(bodyCollider){bodyCollider.size=size;bodyCollider.offset=offset;}
    }

    void SetCrouched(bool value)
    {
        if (crouched == value) return;
        crouched = value;
        Vector2 size = standingSize;
        Vector2 offset = standingOffset;
        if (value)
        {
            size.y *= crouchHeightMultiplier;
            offset.y -= (standingSize.y - size.y) * 0.5f;
        }
        bodyCollider.size = size;
        bodyCollider.offset = offset;
    }

    bool CheckWall(out int side)
    {
        side = 0;
        int desired = horizontal < 0 ? -1 : horizontal > 0 ? 1 : facing;
        if (FindWall(desired)) { side = desired; return true; }
        return false;
    }

    bool FindWall(int direction)
    {
        int count = bodyCollider.Cast(new Vector2(direction, 0), SolidFilter(), wallHits, wallCheckDistance);
        for (int i = 0; i < count; i++)
            if (wallHits[i].collider != null && wallHits[i].rigidbody != body &&
                !wallHits[i].collider.GetComponent<PlatformEffector2D>() &&
                Mathf.Abs(wallHits[i].normal.x) >= 0.85f && Mathf.Abs(wallHits[i].normal.y) < 0.35f)
                return true;
        return false;
    }

    void SpawnProjectile()
    {
        if(stones<=0) return;
        Vector3 localOrigin = projectileOrigin != null ? transform.InverseTransformPoint(projectileOrigin.position) :
            new Vector3(projectileOffset.x, projectileOffset.y, 0);
        localOrigin.x = Mathf.Abs(localOrigin.x) * facing;
        Vector3 origin = transform.TransformPoint(localOrigin);
        Vector2 center = bodyCollider.bounds.center;
        Vector2 delta = (Vector2)origin - center;
        if (delta.sqrMagnitude > 0.0001f)
        {
            int count = Physics2D.Raycast(center, delta.normalized, SolidFilter(), wallHits, delta.magnitude);
            for (int i = 0; i < count; i++)
                if (wallHits[i].collider != null && wallHits[i].rigidbody != body)
                {
                    origin = wallHits[i].point - delta.normalized * projectileRadius;
                    break;
                }
        }
        CajuProjectile2D stone;
        if (projectilePrefab != null) stone = Instantiate(projectilePrefab, origin, Quaternion.identity);
        else
        {
            var go = new GameObject("PedraBaladeira");
            go.transform.position = origin;
            stone = go.AddComponent<CajuProjectile2D>();
        }
        stone.Launch(body, new Vector2(facing, 0), projectileSpeed, projectileLifetime,
            projectileRadius, projectileDamage * (IsSuperpowerActive ? superpowerDamageMultiplier : 1),
            projectileCollisionLayers, projectileSprite, spriteRenderer != null ? spriteRenderer.sortingLayerID : 0,
            spriteRenderer != null ? spriteRenderer.sortingOrder + 1 : 1);
        stones=Mathf.Clamp(stones-1,0,maxStones);
        onRangedShot.Invoke();
    }

    void EndPower()
    {
        if (powerUntil <= 0) return;
        powerUntil = 0;
        onSuperpowerEnded.Invoke();
    }

    public void Pular() { jumpRequestedAt = Time.time; }
    public void FazerDash() { dashRequested = true; }
    public void Deslizar() { slideRequested = true; }
    public void Atacar() { attackRequested = true; }
    public void Celebrar() { celebrateRequested = true; }
    public void DispararBaladeira() { rangedRequested = true; }
    public void AtivarSuperpoder() { powerRequested = true; }
    public void ReceberDano() { ReceberDano(new Vector2(-facing * hurtHorizontalImpulse, hurtVerticalImpulse)); }
    public void ReceberDano(Vector2 impulso)
    {
        if (!isActiveAndEnabled || !ready || Time.time < invulnerableUntil || (IsSuperpowerActive && superpowerInvulnerability)) return;
        invulnerableUntil = Time.time + damageInvulnerability;
        powerPending = false;
        EndSpecialAction();
        body.gravityScale = gravityScale;
        StartSpecialAction(Hurt, hurtDuration);
        BodyVelocity = impulso;
        onDamage.Invoke();
    }

    void ClearRequests()
    {
        dashRequested = slideRequested = attackRequested = celebrateRequested = jumpReleased = false;
        rangedRequested = powerRequested = false;
    }

    float inputSuppressedUntil;public void SuppressInput(float seconds){inputSuppressedUntil=Time.unscaledTime+seconds;ClearRequests();}
    void ReadKeyboard()
    {
        horizontal = 0; runHeld = crouchHeld = false;if(Time.unscaledTime<inputSuppressedUntil)return;
#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        if (keyboard != null) {
        bool left = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
        bool right = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;
        horizontal = (right ? 1 : 0) - (left ? 1 : 0);
        runHeld = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
        crouchHeld = keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed;
        if (keyboard.spaceKey.wasPressedThisFrame) Pular();
        jumpReleased |= keyboard.spaceKey.wasReleasedThisFrame;
        dashRequested |= keyboard.qKey.wasPressedThisFrame;
        slideRequested |= keyboard.eKey.wasPressedThisFrame;
        attackRequested |= keyboard.jKey.wasPressedThisFrame;
        celebrateRequested |= keyboard.vKey.wasPressedThisFrame;
        hurtRequested |= keyboard.hKey.wasPressedThisFrame;
        rangedRequested |= keyboard.kKey.wasPressedThisFrame;
        powerRequested |= keyboard.uKey.wasPressedThisFrame;
        }
        var mouse=Mouse.current;
        if(Angico.PixelWorld.JourneyMouse.Allowed&&mouse!=null){rangedRequested|=mouse.leftButton.wasPressedThisFrame;attackRequested|=mouse.rightButton.wasPressedThisFrame;}
        var pad=Anjico.Caatinga.CaatingaControls.Pad;
        if(pad!=null){float axis=pad.leftStick.ReadValue().x;float digital=pad.dpad.ReadValue().x;if(Mathf.Abs(digital)>.1f)axis=digital;if(Mathf.Abs(axis)>.18f)horizontal=axis;runHeld|=pad.leftShoulder.isPressed;crouchHeld|=pad.leftStick.ReadValue().y<-.6f||pad.dpad.down.isPressed;if(pad.buttonSouth.wasPressedThisFrame)Pular();jumpReleased|=pad.buttonSouth.wasReleasedThisFrame;dashRequested|=pad.rightShoulder.wasPressedThisFrame;attackRequested|=pad.buttonWest.wasPressedThisFrame;rangedRequested|=pad.rightTrigger.wasPressedThisFrame;powerRequested|=pad.buttonNorth.wasPressedThisFrame;slideRequested|=crouchHeld&&pad.buttonEast.wasPressedThisFrame;}
#else
        bool left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        bool right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
        horizontal = (right ? 1 : 0) - (left ? 1 : 0);
        runHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        crouchHeld = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        if (Input.GetKeyDown(KeyCode.Space)) Pular();
        jumpReleased |= Input.GetKeyUp(KeyCode.Space);
        dashRequested |= Input.GetKeyDown(KeyCode.Q);
        slideRequested |= Input.GetKeyDown(KeyCode.E);
        attackRequested |= Input.GetKeyDown(KeyCode.J);
        celebrateRequested |= Input.GetKeyDown(KeyCode.V);
        hurtRequested |= Input.GetKeyDown(KeyCode.H);
        rangedRequested |= Input.GetKeyDown(KeyCode.K);
        if(Angico.PixelWorld.JourneyMouse.Allowed){rangedRequested|=Input.GetMouseButtonDown(0);attackRequested|=Input.GetMouseButtonDown(1);}
        powerRequested |= Input.GetKeyDown(KeyCode.U);
#endif
    }
}


