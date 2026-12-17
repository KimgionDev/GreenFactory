using System;

namespace GreenFactory.Domain
{
    public sealed class NullLogger : IGameLogger
    {
        public static readonly NullLogger Instance = new NullLogger();

        public void Warn(string tag, string evt, string data) { }

        public void Error(string tag, string evt, string data, Exception error) { }
    }
}
