using UnityEngine;

public class BossTrigger : MonoBehaviour
{
    public GameObject wallTilemapObject;
    public GameObject bossPrefab;
    public Damageable player;
    public GameControler gameControler;

    private Damageable bossDamageable;
    private bool hasTriggered;
    private bool jogadorNaEntrada;
    private bool barreiraLiberada;
    private bool erroConfiguracaoDropsReportado;

    private void Awake()
    {
        if (gameControler == null)
            gameControler = GameControler.instance;

        if (gameControler == null)
            gameControler = FindFirstObjectByType<GameControler>();

        if (bossPrefab != null)
        {
            bossDamageable = bossPrefab.GetComponent<Damageable>();
            bossPrefab.SetActive(false);
        }

        if (wallTilemapObject != null)
            wallTilemapObject.SetActive(true);
    }

    private void Start()
    {
        if (gameControler == null)
            Debug.LogError("BossTrigger precisa de um GameControler para verificar os coletáveis da fase.", this);

        if (wallTilemapObject == null)
            Debug.LogError("BossTrigger precisa de uma barreira fixa atribuída em wallTilemapObject.", this);

        if (bossPrefab == null)
            Debug.LogError("BossTrigger precisa de um bossPrefab atribuído.", this);
    }

    private void Update()
    {
        AtualizarBarreira();
        reativate();
        deactivateWallIfBossDead();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        jogadorNaEntrada = true;

        if (player == null)
        {
            player = other.GetComponent<Damageable>();
        }

        TentarIniciarBoss();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            jogadorNaEntrada = false;
    }

    private void AtualizarBarreira()
    {
        if (gameControler == null)
            gameControler = GameControler.instance;

        if (gameControler == null || !gameControler.PlanoDropsInicializado)
            return;

        if (!gameControler.DropsConfigurados)
        {
            if (!erroConfiguracaoDropsReportado)
            {
                Debug.LogError("Configure os seis prefabs de coletáveis e pelo menos um inimigo na lista de drops do GameControler.", this);
                erroConfiguracaoDropsReportado = true;
            }

            return;
        }

        if (!barreiraLiberada && gameControler.Restantes <= 0)
        {
            barreiraLiberada = true;
            if (wallTilemapObject != null)
                wallTilemapObject.SetActive(false);
        }

        if (barreiraLiberada && jogadorNaEntrada)
            TentarIniciarBoss();
    }

    private void TentarIniciarBoss()
    {
        if (!barreiraLiberada || hasTriggered)
            return;

        if (bossPrefab != null)
            bossPrefab.SetActive(true);

        hasTriggered = true;
    }

    public void reativate()
    {
        if (hasTriggered && bossDamageable != null && bossDamageable.currentHealth > 0 &&
            player != null && player.currentHealth <= 0)
        {
            hasTriggered = false;
        }
    }

    public void deactivateWallIfBossDead()
    {
        if (hasTriggered && bossDamageable != null && bossDamageable.currentHealth <= 0)
        {
            if (wallTilemapObject != null)
            {
                wallTilemapObject.SetActive(false);
            }
        }
    }
}
