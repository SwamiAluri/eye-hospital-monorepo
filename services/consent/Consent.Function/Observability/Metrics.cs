using System;
using System.Diagnostics;
using System.Threading;

namespace Consent.Function.Observability
{
    public static class Metrics
    {
        private static long _grantConsentCount = 0;
        private static long _revokeConsentCount = 0;
        private static long _queryConsentCount = 0;
        private static long _checkConsentCount = 0;

        public static void IncrementGrantConsent() => Interlocked.Increment(ref _grantConsentCount);
        public static void IncrementRevokeConsent() => Interlocked.Increment(ref _revokeConsentCount);
        public static void IncrementQueryConsent() => Interlocked.Increment(ref _queryConsentCount);
        public static void IncrementCheckConsent() => Interlocked.Increment(ref _checkConsentCount);

        public static long GrantConsentCount => Interlocked.Read(ref _grantConsentCount);
        public static long RevokeConsentCount => Interlocked.Read(ref _revokeConsentCount);
        public static long QueryConsentCount => Interlocked.Read(ref _queryConsentCount);
        public static long CheckConsentCount => Interlocked.Read(ref _checkConsentCount);

        public static void LogMetrics(Action<string> log)
        {
            log($"GrantConsentCount: {GrantConsentCount}");
            log($"RevokeConsentCount: {RevokeConsentCount}");
            log($"QueryConsentCount: {QueryConsentCount}");
            log($"CheckConsentCount: {CheckConsentCount}");
        }
    }
}
