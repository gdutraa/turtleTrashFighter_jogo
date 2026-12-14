using UnityEngine;

public class Bottle : Coletavel
{
    protected override HudColeveis.OrigemContador OrigemContadorHUD =>
        HudColeveis.OrigemContador.Bottle;

    protected override void OnCollected()
    {
        if (GameControler.instance != null)
            GameControler.instance.qttGlass += score;
    }
}
