public class Plastic : Coletavel
{
    protected override HudColeveis.OrigemContador OrigemContadorHUD =>
        HudColeveis.OrigemContador.Plastic;

    protected override void OnCollected()
    {
        if (GameControler.instance != null)
            GameControler.instance.qttPlastic += score;
    }
}
