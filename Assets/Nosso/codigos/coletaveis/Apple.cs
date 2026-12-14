using UnityEngine;

public class Apple : Coletavel
{
    protected override HudColeveis.OrigemContador OrigemContadorHUD =>
        HudColeveis.OrigemContador.Apple;

    protected override void OnCollected()
    {
        if (GameControler.instance != null)
            GameControler.instance.qttApple += score;
    }
}
