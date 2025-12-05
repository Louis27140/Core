using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Louis.Core.Tools
{
    public interface ITriggerTool
    {
        void OnTriggerValue(float value);
        void OnTriggerPressed();
        void OnTriggerReleased();
    }
}
