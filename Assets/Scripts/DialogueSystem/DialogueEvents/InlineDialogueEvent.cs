using System;
using System.Collections.Generic;
using System.Text;

public class InlineDialogueEvent : DialogueEvent
{
    public Action OnInvoke = delegate { };
    public override void Invoke()
    {
        OnInvoke?.Invoke();
    }
}
