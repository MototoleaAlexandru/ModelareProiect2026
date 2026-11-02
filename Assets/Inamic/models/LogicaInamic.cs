using UnityEngine;

public class LogicaInamic : MonoBehaviour
{
    private enum State { Idle, Chase, Attack }

    [Header("Setari Viata Inamic")]
    public int viataMaxima = 50;
    public int viataCurenta;
    private bool esteMort = false;

    [Header("Referinte")]
    public Transform player;
    public Animator animator;

    // Variabila care memoreaza scriptul jucatorului
    private PlayerController playerController;

    [Header("Detectie")]
    public float viewDistance = 10f;
    [Range(0f, 360f)]
    public float viewAngle = 120f;
    public float loseSightDistance = 15f;
    public bool needLineOfSight = true;
    public LayerMask obstacleMask;
    public float eyeHeight = 1.6f;

    [Header("Miscare")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 8f;
    public float attackRange = 2.5f; // Am marit putin raza sa nu dea in gol din cauza coliziunilor

    [Header("Atac")]
    public float attackCooldown = 1.5f;
    public float hitDelay = 0.4f;
    public int damage = 10;

    private State state = State.Idle;
    private float nextAttackTime;
    private string currentAnim = "";

    void Start()
    {
        // Initializam viata
        viataCurenta = viataMaxima;

        // 1. Gasim jucatorul daca nu a fost pus manual in Inspector
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        // 2. Cautam scriptul indiferent cum a fost gasit jucatorul
        if (player != null)
        {
            playerController = player.GetComponent<PlayerController>();
        }

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        PlayAnimation("Idle");
    }

    void Update()
    {
        // Daca inamicul e mort sau nu exista jucator, oprim logica
        if (esteMort || player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        switch (state)
        {
            case State.Idle:
                if (CanSeePlayer(distance))
                    state = State.Chase;
                else
                    PlayAnimation("Idle");
                break;

            case State.Chase:
                if (distance > loseSightDistance)
                {
                    state = State.Idle;
                    break;
                }

                if (distance <= attackRange)
                {
                    state = State.Attack;
                    break;
                }

                RotateTowardsPlayer();
                transform.position += transform.forward * moveSpeed * Time.deltaTime;
                PlayAnimation("Walk");
                break;

            case State.Attack:
                if (distance > attackRange + 0.3f)
                {
                    state = State.Chase;
                    break;
                }

                RotateTowardsPlayer();

                if (Time.time >= nextAttackTime)
                {
                    nextAttackTime = Time.time + attackCooldown;
                    animator.Play("Attack", 0, 0f);
                    currentAnim = "Attack";
                    Invoke(nameof(DealDamage), hitDelay);
                }
                else if (Time.time > nextAttackTime - attackCooldown + 1f)
                {
                    PlayAnimation("Idle");
                }
                break;
        }
    }

    bool CanSeePlayer(float distance)
    {
        if (distance > viewDistance) return false;

        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, dirToPlayer);
        if (angle > viewAngle * 0.5f) return false;

        if (needLineOfSight)
        {
            Vector3 eyes = transform.position + Vector3.up * eyeHeight;
            Vector3 target = player.position + Vector3.up * 1f;
            if (Physics.Linecast(eyes, target, obstacleMask))
                return false;
        }

        return true;
    }

    void RotateTowardsPlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return;

        Quaternion targetRot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }

    void PlayAnimation(string animName)
    {
        if (animator == null || currentAnim == animName) return;
        animator.CrossFade(animName, 0.15f);
        currentAnim = animName;
    }

    // --- FUNCTIA CARE DA DAMAGE JUCATORULUI ---
    void DealDamage()
    {
        if (player == null || esteMort) return;

        if (Vector3.Distance(transform.position, player.position) <= attackRange + 0.5f)
        {
            if (playerController != null)
            {
                playerController.IaDamage(damage);
            }
        }
    }

    // --- FUNCTIA PRIN CARE INAMICUL PRIMESTE DAMAGE DE LA CUTIT ---
    public void IaDamage(int damagePrimit)
    {
        if (esteMort) return;

        viataCurenta -= damagePrimit;
        Debug.Log("Inamicul a primit " + damagePrimit + " damage. Viata ramasa: " + viataCurenta + " / " + viataMaxima);

        if (viataCurenta <= 0)
        {
            Moare();
        }
    }

    void Moare()
    {
        esteMort = true;
        Debug.Log("Inamicul a ajuns la 0 viata si este distrus.");

        this.enabled = false;
        Destroy(gameObject, 0.1f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Vector3 left = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle * 0.5f, 0) * transform.forward;
        Gizmos.color = Color.cyan;

        Gizmos.DrawRay(transform.position, left * viewDistance);
        Gizmos.DrawRay(transform.position, right * viewDistance);
    }
}