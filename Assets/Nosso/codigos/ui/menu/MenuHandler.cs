using UnityEngine;

public class MenuHandler : MonoBehaviour
{
    [SerializeField]
    private MenuUIController menuUIController;

    private void Awake()
    {
        if (menuUIController == null)
            menuUIController = FindFirstObjectByType<MenuUIController>();
    }

    public void VoltarParaMenu()
    {
        menuUIController?.VoltarParaMenu();
    }

    public void VoltarParaSettings()
    {
        menuUIController?.VoltarParaSettings();
    }

    public void AbrirVolume()
    {
        menuUIController?.AbrirVolume();
    }

    public void AbrirKeyBinds()
    {
        menuUIController?.AbrirKeyBinds();
    }

    public void IniciarJogo()
    {
        menuUIController?.IniciarJogo();
    }

    public void AbrirContato()
    {
        menuUIController?.AbrirContato();
    }

    public void FecharContato()
    {
        menuUIController?.FecharContato();
    }

    public void CopiarParaAreaDeTransferencia()
    {
        menuUIController?.CopiarParaAreaDeTransferencia();
    }
}