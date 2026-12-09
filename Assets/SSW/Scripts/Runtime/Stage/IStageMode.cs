using System;
using SSW.DevTools;

namespace SSW.Stage
{
    internal interface IStageMode : IDisposable
    {
        void Begin();
        void Tick(float deltaTime);
        DebugScene CreateDebugScene();
    }
}
