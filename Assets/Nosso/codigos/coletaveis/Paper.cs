public class Paper : Coletavel
{
    protected override HudColeveis.OrigemContador OrigemContadorHUD =>
        HudColeveis.OrigemContador.Paper;

    protected override void OnCollected()
    {
        if (GameControler.instance != null)
            GameControler.instance.qttPaper += score;
    }
}
