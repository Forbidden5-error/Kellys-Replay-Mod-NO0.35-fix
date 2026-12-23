using System;

namespace ReplayMod.Core;

public static class ReplayRecordedDamageScope
{
    [ThreadStatic] private static int depth;
    public static bool IsActive => depth > 0;
    public static IDisposable Enter() { depth++; return new ExitScope(); }
    private sealed class ExitScope : IDisposable
    {
        private bool disposed;
        public void Dispose()
        {
            if(!disposed){ disposed=true; depth--; }
        }
    }
}
