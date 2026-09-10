using System.Collections;
using UnityEngine;

public class ChefaoCanudo : enemy
{
    [Header("Configurações de Ataque (Projéteis)")]
    public GameObject prefabProjetil;
    public Transform pontoDeDisparo;
    public float tempoEntreAtaques = 3f;
    [Tooltip("Aumente este valor para o tiro voar mais rápido")]
    public float velocidadeProjetil = 14f; 

    [Header("Mecânica de Dash (Investida)")]
    public bool usarDash = true;
    public float velocidadeDash = 12f;
    public float duracaoDash = 0.4f;

    [Header("Identificação do Alvo")]
    public Transform targetPlayer;

    [Header("Ajustes Visuais do Chefão")]
    public Transform visualRoot;
    public bool invertVisualFacing = false;

    private bool emAcao = false;
    private int facingDirection = -1; // Começa olhando para a esquerda (-1)
    private Vector3 visualBaseScale;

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

        // Se não estiver no meio do Dash/Ataque, continua virando pro jogador
        if (targetPlayer != null && !emAcao)
        {
            AtualizarDirecao();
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
                // Alterna de forma aleatória ou sequencial entre Dash e Tiro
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
        yield return new WaitForSeconds(0.3f); // Tempo de "carregar" o ataque

        if (sr != null) sr.color = corOriginal;

        // Executa o Dash aplicando velocidade no Rigidbody2D no eixo X
        if (rig != null)
        {
            Vector2 direcaoDash = facingDirection < 0 ? Vector2.left : Vector2.right;
            rig.linearVelocity = new Vector2(direcaoDash.x * velocidadeDash, rig.linearVelocity.y);
        }

        yield return new WaitForSeconds(duracaoDash);

        // Para o movimento horizontal após o dash
        if (rig != null)
        {
            rig.linearVelocity = new Vector2(0f, rig.linearVelocity.y);
        }

        emAcao = false;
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

    public override void Die()
    {
        if (isDead) return;

        StopAllCoroutines();
        if (rig != null) rig.linearVelocity = Vector2.zero;
        base.Die();
    }
}