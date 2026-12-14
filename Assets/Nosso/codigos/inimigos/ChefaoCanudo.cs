using System.Collections;
using UnityEngine;

public class ChefaoCanudo : enemy
{
    public override bool PodeDroparColetaveis => false;

    [Header("Configurações de Ataque (Projéteis)")]
    public GameObject prefabProjetil;
    public Transform pontoDeDisparo;
    public float tempoEntreAtaques = 3f;
    public float velocidadeProjetil = 14f;

    [Header("Mecânica de Dash (Investida)")]
    public bool usarDash = true;
    public float velocidadeDash = 12f;
    public float duracaoDash = 0.4f;


    [Header("Mecânica de Pulo (Obstáculos)")]
    public float forcaPulo = 7f;
    public Transform obstacleCheck; // Ponto na frente do chefe para detectar o bloco
    public float obstacleCheckDistance = 0.6f;
    public LayerMask groundLayer; // Layer do Tilemap/Chão
    public Transform groundCheck; // Ponto nos pés para saber se está no chão
    public float groundCheckRadius = 0.2f;

    [Header("Identificação do Alvo")]
    public Transform targetPlayer;

    [Header("Ajustes Visuais do Chefão")]
    public Transform visualRoot;
    public bool invertVisualFacing = false;

    private bool emAcao = false;
    private bool estaNoChao = false;
    private int facingDirection = -1; // Começa olhando para a esquerda (-1)
    private Vector3 visualBaseScale;

    [Header("On Death")]

    public GameObject[] wallTilemapObject; // Referência ao objeto do Tilemap da parede

    protected override void Start()
    {
        base.Start(); // Registra no Save System e checa se já morreu

        if (visualRoot == null)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null) visualRoot = sr.transform;
        }

        if (visualRoot != null)
            visualBaseScale = visualRoot.localScale;

        if (targetPlayer == null)
        {
            if (Player.player != null)
                targetPlayer = Player.player.transform;
            else
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) targetPlayer = p.transform;
            }
        }

        StartCoroutine(RotinaDeCombate());
    }

    private void Update()
    {
        if (isDead || Time.timeScale == 0)
            return;

        ChecarChao();

        // Se não estiver fazendo ação especial, atualiza a direção do olhar e checa pulo
        if (targetPlayer != null && !emAcao)
        {
            AtualizarDirecao();
            ChecarObstaculoEPular();
        }
    }

    private void ChecarChao()
    {
        if (groundCheck != null)
        {
            estaNoChao = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }
        else
        {
            // Fallback caso não tenha configurado o groundCheck
            estaNoChao = Mathf.Abs(rig.linearVelocity.y) < 0.01f;
        }
    }


    private void Pular()
    {
        if (rig != null && estaNoChao)
        {
            rig.linearVelocity = new Vector2(rig.linearVelocity.x, forcaPulo);
        }
    }

    private void AtualizarDirecao()
    {
        int novaDirecao = targetPlayer.position.x < transform.position.x ? -1 : 1;

        if (novaDirecao != facingDirection)
        {
            facingDirection = novaDirecao;
            AplicarVisualFacing();
        }
    }

    private void AplicarVisualFacing()
    {
        if (visualRoot == null) return;

        float absX = Mathf.Abs(visualBaseScale.x);
        float sign = facingDirection < 0 ? -1f : 1f;

        if (invertVisualFacing)
            sign *= -1f;

        visualRoot.localScale = new Vector3(
            absX * sign,
            visualBaseScale.y,
            visualBaseScale.z
        );
    }

    IEnumerator RotinaDeCombate()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(tempoEntreAtaques);

            if (targetPlayer != null && !isDead && !emAcao)
            {
                if (usarDash && Random.value > 0.5f)
                {
                    yield return StartCoroutine(ExecutarDash());
                }
                else
                {
                    yield return StartCoroutine(AtirarProjetil());
                }
            }
        }
    }

    IEnumerator ExecutarDash()
{
    emAcao = true;

    // Alerta visual de preparação (amarelo)
    SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
    Color corOriginal = Color.white;
    if (sr != null)
    {
        corOriginal = sr.color;
        sr.color = Color.yellow;
    }

    if (anim != null) anim.SetTrigger("atacar");
    yield return new WaitForSeconds(0.3f); // Tempo de carregamento do ataque

    if (sr != null) sr.color = corOriginal;

    // Início do movimento de Dash
    float tempoDecorrido = 0f;
    Vector2 direcaoDash = facingDirection < 0 ? Vector2.left : Vector2.right;

    while (tempoDecorrido < duracaoDash)
    {
        // Se durante o dash ele encontrar uma parede/degrau na frente, interrompe o dash e pula
        if (ChecarParedeNaFrente())
        {
            if (rig != null) rig.linearVelocity = new Vector2(0f, rig.linearVelocity.y);
            Pular();
            break; // Sai do loop do Dash imediatamente
        }

        // Aplica a velocidade do dash mantendo a física Y (gravidade/pulo)
        if (rig != null)
        {
            rig.linearVelocity = new Vector2(direcaoDash.x * velocidadeDash, rig.linearVelocity.y);
        }

        tempoDecorrido += Time.deltaTime;
        yield return null; // Espera o próximo frame
    }

    // Para o movimento horizontal após o término ou cancelamento do dash
    if (rig != null)
    {
        rig.linearVelocity = new Vector2(0f, rig.linearVelocity.y);
    }

    emAcao = false;
}

// Método auxiliar reutilizável para detectar blocos/paredes
private bool ChecarParedeNaFrente()
{
    if (obstacleCheck == null) return false;

    Vector2 direcaoOlhar = facingDirection < 0 ? Vector2.left : Vector2.right;
    RaycastHit2D hit = Physics2D.Raycast(obstacleCheck.position, direcaoOlhar, obstacleCheckDistance, groundLayer);

    if (hit.collider != null && !hit.collider.isTrigger)
    {
        if (hit.transform != transform && !hit.transform.IsChildOf(transform))
        {
            return true;
        }
    }

    return false;
}

private void ChecarObstaculoEPular()
{
    if (!estaNoChao) return;

    if (ChecarParedeNaFrente())
    {
        Pular();
    }
}
    IEnumerator AtirarProjetil()
    {
        emAcao = true;

        if (anim != null) anim.SetTrigger("atacar");

        yield return new WaitForSeconds(0.2f);

        if (prefabProjetil != null && pontoDeDisparo != null)
        {
            GameObject projObj = Instantiate(prefabProjetil, pontoDeDisparo.position, Quaternion.identity);

            Projectile projScript = projObj.GetComponent<Projectile>();
            if (projScript != null)
            {
                projScript.owner = transform;
            }

            Rigidbody2D projRig = projObj.GetComponent<Rigidbody2D>();
            if (projRig != null)
            {
                Vector2 direcao = (targetPlayer.position - pontoDeDisparo.position).normalized;
                projRig.linearVelocity = direcao * velocidadeProjetil;
            }
        }

        emAcao = false;
    }

    // --- Dano Corpo a Corpo (Melee / Contato) ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (Time.timeScale == 0 || isDead)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Damageable dmg = collision.gameObject.GetComponent<Damageable>();
            if (dmg != null)
            {
                dmg.TakeDamage(1, transform.position);
            }
            else if (GameControler.instance != null)
            {
                GameControler.instance.health--;
            }

            StartCoroutine(PlayPlayerHitAnimation());
        }
    }

    IEnumerator PlayPlayerHitAnimation()
    {
        if (Player.player != null)
        {
            Player.player.anim.SetBool("hitp", true);
            yield return new WaitForSeconds(0.5f);
            Player.player.anim.SetBool("hitp", false);
        }
    }

    public override void Die()
    {
        if (isDead) return;
        wallDeactivate();
        StopAllCoroutines();
        if (rig != null) rig.linearVelocity = Vector2.zero;
        base.Die();
    }

    // Desenha as linhas no editor da Unity para ajudar a ajustar a altura e distância do pulo
    private void OnDrawGizmosSelected()
    {
        if (obstacleCheck != null)
        {
            Gizmos.color = Color.magenta;
            Vector3 dir = facingDirection < 0 ? Vector3.left : Vector3.right;
            Gizmos.DrawRay(obstacleCheck.position, dir * obstacleCheckDistance);
        }

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
    public void wallDeactivate()
    {
        
        if (wallTilemapObject != null && wallTilemapObject.Length > 0)
        {
            foreach (GameObject wall in wallTilemapObject)
            {
                if (wall != null)
                {
                    wall.SetActive(false);
                }
            }
        }
        else
        {
            Debug.LogWarning("Nenhuma parede encontrada para desativar.");
        }
    }
}