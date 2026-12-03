using System;
using System.Collections.Generic;
using System.Text;

[Serializable]
public class PlayerServiceBootstraper : Bootstraper
{
    public override void Inject(ServiceLocator serviceLocator)
    {
        var playerService = new PlayerService();
        if (serviceLocator.ServiceExist(playerService)) return;

        serviceLocator.Add(playerService);
    }
}
