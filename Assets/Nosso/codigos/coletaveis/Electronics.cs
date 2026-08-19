using UnityEngine;

public class Electronics : Coletavel
{
    protected override void OnCollected()
    {
        if (GameControler.instance != null)
            GameControler.instance.qttElectronics += score;
    }
}
