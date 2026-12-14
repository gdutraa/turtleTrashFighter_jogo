using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HudColeveis : MonoBehaviour
{
    public enum OrigemContador
    {
        Bottle = 0,
        Gear = 1,
        Apple = 2,
        TotalColetados = 4,
        Paper = 5,
        Plastic = 6,
    }

    [System.Serializable]
    public class CampoTextoLixo
    {
        public string prefixo = "Lixo: ";
        public OrigemContador origem = OrigemContador.TotalColetados;
        public Text textoUI;
        public TMPro.TMP_Text textoTMP;

        [System.NonSerialized] public CanvasGroup grupoUI;
        [System.NonSerialized] public CanvasGroup grupoTMP;
        [System.NonSerialized] public Coroutine rotinaFade;
    }

    [Header("Referencias")]
    [Tooltip("Se vazio, tenta usar GameControler.instance automaticamente.")]
    public GameControler gameControler;

    [Header("Contadores de coletáveis")]
    public CampoTextoLixo lixo1 = new CampoTextoLixo
    {
        prefixo = "Garrafa: ",
        origem = OrigemContador.Bottle,
    };

    public CampoTextoLixo lixo2 = new CampoTextoLixo
    {
        prefixo = "Engrenagem: ",
        origem = OrigemContador.Gear,
    };

    public CampoTextoLixo lixo3 = new CampoTextoLixo
    {
        prefixo = "Maca: ",
        origem = OrigemContador.Apple,
    };

    public CampoTextoLixo lixo5 = new CampoTextoLixo
    {
        prefixo = "Total: ",
        origem = OrigemContador.TotalColetados,
    };

    public CampoTextoLixo lixo6 = new CampoTextoLixo
    {
        prefixo = "Papel: ",
        origem = OrigemContador.Paper,
    };

    public CampoTextoLixo lixo7 = new CampoTextoLixo
    {
        prefixo = "Plastico: ",
        origem = OrigemContador.Plastic,
    };

    [Header("Fade da coleta")]
    [Min(0f)]
    public float duracaoFade = 0.25f;
    [Min(0f)]
    public float tempoHUDColeta = 2f;

    private int[] ultimoValor = new int[] { -1, -1, -1, -1, -1, -1 };
    private readonly List<LixeiraTrigger> lixeirasProximas = new List<LixeiraTrigger>();
    private OrigemContador? origemColetaTemporaria;
    private Coroutine rotinaColeta;

    void Awake()
    {
        TentarEncontrarGameControler();
        PrepararCampo(lixo1);
        PrepararCampo(lixo2);
        PrepararCampo(lixo3);
        PrepararCampo(lixo5);
        PrepararCampo(lixo6);
        PrepararCampo(lixo7);
        AtualizarContadoresVisiveis(false);
    }

    void Start()
    {
        AtualizarHUD(true);
    }

    void Update()
    {
        AtualizarHUD();
    }

    void TentarEncontrarGameControler()
    {
        if (gameControler == null)
            gameControler = GameControler.instance;

        if (gameControler == null)
            gameControler = FindFirstObjectByType<GameControler>();
    }

    void AtualizarHUD(bool forcar = false)
    {
        if (gameControler == null)
            TentarEncontrarGameControler();

        if (gameControler == null)
            return;

        AtualizarCampo(lixo1, 0, forcar);
        AtualizarCampo(lixo2, 1, forcar);
        AtualizarCampo(lixo3, 2, forcar);
        AtualizarCampo(lixo5, 3, forcar);
        AtualizarCampo(lixo6, 4, forcar);
        AtualizarCampo(lixo7, 5, forcar);
    }

    void AtualizarCampo(CampoTextoLixo campo, int indice, bool forcar)
    {
        if (campo == null)
            return;

        int valor = LerValor(campo.origem);
        if (!forcar && valor == ultimoValor[indice])
            return;

        ultimoValor[indice] = valor;
        string textoFinal = campo.prefixo + valor;

        if (campo.textoUI != null)
            campo.textoUI.text = textoFinal;

        if (campo.textoTMP != null)
            campo.textoTMP.text = textoFinal;
    }

    public void RegistrarLixeiraProxima(LixeiraTrigger lixeira)
    {
        if (lixeira == null)
            return;

        lixeirasProximas.Remove(lixeira);
        lixeirasProximas.Add(lixeira);
        AtualizarContadoresVisiveis();
    }

    public void RemoverLixeiraProxima(LixeiraTrigger lixeira)
    {
        if (lixeira == null)
            return;

        lixeirasProximas.Remove(lixeira);
        AtualizarContadoresVisiveis();
    }

    public void MostrarContadorColetado(OrigemContador origem)
    {
        if (origem == OrigemContador.TotalColetados)
            return;

        origemColetaTemporaria = origem;
        AtualizarHUD(true);
        AtualizarContadoresVisiveis();

        if (rotinaColeta != null)
            StopCoroutine(rotinaColeta);

        rotinaColeta = StartCoroutine(LimparContadorColetado());
    }

    System.Collections.IEnumerator LimparContadorColetado()
    {
        yield return new WaitForSeconds(tempoHUDColeta);
        origemColetaTemporaria = null;
        rotinaColeta = null;
        AtualizarContadoresVisiveis();
    }

    void AtualizarContadoresVisiveis(bool animar = true)
    {
        lixeirasProximas.RemoveAll(lixeira => lixeira == null);

        if (lixeirasProximas.Count > 0)
            AtualizarHUD(true);

        OrigemContador? origemVisivel = origemColetaTemporaria;
        if (!origemVisivel.HasValue && lixeirasProximas.Count > 0)
            origemVisivel = lixeirasProximas[lixeirasProximas.Count - 1].OrigemContadorAceita;

        AtualizarVisibilidade(lixo1, CampoCorresponde(lixo1, origemVisivel), animar);
        AtualizarVisibilidade(lixo2, CampoCorresponde(lixo2, origemVisivel), animar);
        AtualizarVisibilidade(lixo3, CampoCorresponde(lixo3, origemVisivel), animar);
        AtualizarVisibilidade(lixo5, false, animar);
        AtualizarVisibilidade(lixo6, CampoCorresponde(lixo6, origemVisivel), animar);
        AtualizarVisibilidade(lixo7, CampoCorresponde(lixo7, origemVisivel), animar);
    }

    bool CampoCorresponde(CampoTextoLixo campo, OrigemContador? origem)
    {
        return campo != null && origem.HasValue && campo.origem == origem.Value;
    }

    void PrepararCampo(CampoTextoLixo campo)
    {
        if (campo == null)
            return;

        if (campo.textoUI != null)
            campo.grupoUI = ObterCanvasGroup(campo.textoUI.gameObject);

        if (campo.textoTMP != null)
            campo.grupoTMP = ObterCanvasGroup(campo.textoTMP.gameObject);

        DefinirAlpha(campo, 0f);
        DefinirAtivo(campo, false);
    }

    CanvasGroup ObterCanvasGroup(GameObject alvo)
    {
        CanvasGroup grupo = alvo.GetComponent<CanvasGroup>();
        if (grupo == null)
            grupo = alvo.AddComponent<CanvasGroup>();

        grupo.interactable = false;
        grupo.blocksRaycasts = false;
        return grupo;
    }

    void AtualizarVisibilidade(CampoTextoLixo campo, bool visivel, bool animar)
    {
        if (campo == null)
            return;

        if (campo.rotinaFade != null)
        {
            StopCoroutine(campo.rotinaFade);
            campo.rotinaFade = null;
        }

        if (visivel)
            DefinirAtivo(campo, true);

        if (!animar || duracaoFade <= 0f)
        {
            DefinirAlpha(campo, visivel ? 1f : 0f);
            if (!visivel)
                DefinirAtivo(campo, false);
            return;
        }

        campo.rotinaFade = StartCoroutine(FazerFade(campo, visivel));
    }

    System.Collections.IEnumerator FazerFade(CampoTextoLixo campo, bool visivel)
    {
        float alphaInicial = LerAlpha(campo);
        float alphaFinal = visivel ? 1f : 0f;
        float tempo = 0f;

        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;
            DefinirAlpha(campo, Mathf.Lerp(alphaInicial, alphaFinal, tempo / duracaoFade));
            yield return null;
        }

        DefinirAlpha(campo, alphaFinal);
        if (!visivel)
            DefinirAtivo(campo, false);

        campo.rotinaFade = null;
    }

    float LerAlpha(CampoTextoLixo campo)
    {
        if (campo.grupoUI != null)
            return campo.grupoUI.alpha;

        return campo.grupoTMP != null ? campo.grupoTMP.alpha : 0f;
    }

    void DefinirAlpha(CampoTextoLixo campo, float alpha)
    {
        if (campo.grupoUI != null)
            campo.grupoUI.alpha = alpha;

        if (campo.grupoTMP != null)
            campo.grupoTMP.alpha = alpha;
    }

    void DefinirAtivo(CampoTextoLixo campo, bool ativo)
    {
        if (campo.textoUI != null)
            campo.textoUI.gameObject.SetActive(ativo);

        if (campo.textoTMP != null)
            campo.textoTMP.gameObject.SetActive(ativo);
    }

    int LerValor(OrigemContador origem)
    {
        switch (origem)
        {
            case OrigemContador.Bottle:
                return Mathf.RoundToInt(gameControler.qttGlass);
            case OrigemContador.Gear:
                return Mathf.RoundToInt(gameControler.qttMetal);
            case OrigemContador.Apple:
                return Mathf.RoundToInt(gameControler.qttApple);
            case OrigemContador.Paper:
                return Mathf.RoundToInt(gameControler.qttPaper);
            case OrigemContador.Plastic:
                return Mathf.RoundToInt(gameControler.qttPlastic);
            case OrigemContador.TotalColetados:
                return gameControler.Coletados;
            default:
                return 0;
        }
    }
}
