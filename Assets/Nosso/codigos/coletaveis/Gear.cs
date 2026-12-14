using UnityEngine;

public class Gear : Coletavel
{
    protected override HudColeveis.OrigemContador OrigemContadorHUD =>
        HudColeveis.OrigemContador.Gear;

    protected override void OnCollected()
    {
        if (GameControler.instance != null)
              GameControler.instance.qttMetal += score;
    }
}
