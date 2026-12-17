using System;

namespace GreenFactory.Domain
{
    public interface IGameLogger
    {
        void Warn(string tag, string evt, string data);
        void Error(string tag, string evt, string data, Exception error);
    }
}
