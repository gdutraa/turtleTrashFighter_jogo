using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuSavesController   : MenuUIController  
{
    [Header("Slots")]
    [SerializeField]
    private Button[] slotButtons;

    [SerializeField]
    private TMP_Text[] slotTexts;

    [Header("Botoes")]
    [SerializeField]
    private Button loadButton;

    [SerializeField]
    private Button deleteButton;

    private int selectedSlot = -1;

    private void OnEnable()
    {
        if (loadButton != null)
            loadButton.onClick.AddListener(CarregarSave);
        if (deleteButton != null)
            deleteButton.onClick.AddListener(DeletarSave);

        if (slotButtons != null)
        {
            for (int i = 0; i < slotButtons.Length; i++)
            {
                int index = i;
                if (slotButtons[i] != null)
                    slotButtons[i].onClick.AddListener(() => SelecionarSlot(index));
            }
        }

        // Reseta a seleção ao abrir a tela
        selectedSlot = -1;
        AtualizarBotoes();

        var service = RemoteSaveService.getInstance();
        if (service != null)
            StartCoroutine(service.CarregarTodosSlots(OnSavesCarregados));
        else
            AtualizarSlots();
    }

    private void OnDisable()
    {
        if (loadButton != null)
            loadButton.onClick.RemoveAllListeners();
        if (deleteButton != null)
            deleteButton.onClick.RemoveAllListeners();

        if (slotButtons != null)
        {
            for (int i = 0; i < slotButtons.Length; i++)
                if (slotButtons[i] != null)
                    slotButtons[i].onClick.RemoveAllListeners();
        }
    }

    private void OnSavesCarregados()
    {
        AtualizarSlots();
    }

    // Busca o slot no cache em memória (preenchido por RemoteSaveService.CarregarTodosSlots)
    private RemoteSaveService.SaveSlotInfo GetSlotInfo(int index)
    {
        var cache = RemoteSaveService.SlotsCache;
        if (cache == null)
            return null;
        return cache.Find(s => s.slotIndex == index);
    }

    private void AtualizarSlots()
    {
        if (slotButtons == null || slotTexts == null)
            return;

        int count = Mathf.Min(slotButtons.Length, slotTexts.Length);
        for (int i = 0; i < count; i++)
        {
            var slot = GetSlotInfo(i);

            // Destaca visualmente se este slot for o selecionado atual
            string sufixoSelecao = (i == selectedSlot)
                ? "\n<color=yellow><b>[ SELECIONADO ]</b></color>"
                : "\nClique para selecionar";

            if (slot != null && slot.hasData)
            {
                if (slotTexts[i] != null)
                {
                    slotTexts[i].text =
                        "SLOT "
                        + (i + 1)
                        + "\n\n"
                        + "Personagem: "
                        + slot.selectedCharacter
                        + "\n"
                        + "Dificuldade: "
                        + slot.difficulty
                        + "\n"
                        + "Progresso: "
                        + slot.completionPercent.ToString("F1")
                        + "%"
                        + sufixoSelecao;
                }
            }
            else
            {
                if (slotTexts[i] != null)
                    slotTexts[i].text = "SLOT " + (i + 1) + "\n\nNOVO JOGO";
            }
        }
    }

    private void SelecionarSlot(int index)
    {
        Debug.Log("Clique no slot: " + index);

        var slot = GetSlotInfo(index);

        if (slot == null)
        {
            Debug.LogError("Slot não existe no cache");
            return;
        }

        Debug.Log("Slot encontrado: " + slot.slotIndex + " hasData=" + slot.hasData);

        selectedSlot = index;

        if (slot.hasData)
        {
            if (CurrentSaveSession.instance != null)
            {
                CurrentSaveSession.instance.SetSlot(index);
            }
            PlayDefaultButtonClickSound();
            AtualizarSlots();
            AtualizarBotoes();
            return;
        }
        PlayDefaultButtonClickSound();

        Debug.Log("Slot vazio, criando novo jogo");

        MenuNewGameFlowController flow = FindFirstObjectByType<MenuNewGameFlowController>();

        if (flow != null)
            flow.SetSelectedSlot(index);
        else
            Debug.LogError("MenuNewGameFlowController não encontrado na cena");

        MenuUIController menu = FindFirstObjectByType<MenuUIController>();

        if (menu != null)
            menu.ShowNewGameOptions();
    }

    private void CarregarSave()
    {
        PlayDefaultButtonClickSound();
        if (selectedSlot < 0)
            return;

        var slot = GetSlotInfo(selectedSlot);
        if (slot == null || !slot.hasData)
            return;

        Debug.Log($"Carregando Slot {selectedSlot + 1}...");

        var service = RemoteSaveService.getInstance();
        if (service != null)
        {
            // Backend usa slotIndex 1-based
            service.LoadGame(selectedSlot + 1);
        }
    }

    private void DeletarSave()
    {

        PlayDefaultButtonClickSound();
        if (selectedSlot < 0)
            return;

        var service = RemoteSaveService.getInstance();
        if (service == null)
            return;

        int slotParaApagar = selectedSlot + 1; // backend é 1-based

        StartCoroutine(
            service.DeleteSlotRoutine(
                slotParaApagar,
                () =>
                {
                    selectedSlot = -1;
                    StartCoroutine(
                        service.CarregarTodosSlots(() =>
                        {
                            AtualizarSlots();
                            AtualizarBotoes();
                        })
                    );
                }
            )
        );
    }

    private void AtualizarBotoes()
    {
        bool temSaveSelecionado = false;

        if (selectedSlot >= 0)
        {
            var slot = GetSlotInfo(selectedSlot);
            temSaveSelecionado = slot != null && slot.hasData;
        }

        // Ativa/Desativa os botões na UI dependendo se há um save válido selecionado
        if (loadButton != null)
            loadButton.interactable = temSaveSelecionado;
        if (deleteButton != null)
            deleteButton.interactable = temSaveSelecionado;
    }
}
