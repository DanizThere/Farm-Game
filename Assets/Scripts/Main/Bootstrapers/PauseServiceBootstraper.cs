using System;
using System.Collections.Generic;
using System.Text;

[Serializable]
public class PauseServiceBootstraper : Bootstraper
{
    public override void Inject(ServiceLocator serviceLocator)
    {
        var pauseService = new PauseService();

        if (serviceLocator.ServiceExist(pauseService)) return;
        serviceLocator.Add(pauseService);
    }
}
