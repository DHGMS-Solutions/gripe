// Copyright (c) 2022 DPVreony and Contributors. All rights reserved.
// DPVreony and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace Gripe.Talkeetna.Generation.Core
{
    /// <summary>
    /// Helper class for producing reporting diagnostic events.
    /// </summary>
    internal static class ReportDiagnosticFactory
    {
        internal static Diagnostic GetInfoDiagnostic(
            string id,
            string message)
        {
            return GetDiagnotic(
                id,
                message,
                DiagnosticSeverity.Info,
                1);
        }

        internal static Diagnostic GetErrorDiagnostic(
            string id,
            string message)
        {
            return GetDiagnotic(
                id,
                message,
                DiagnosticSeverity.Error,
                0);
        }

        internal static Diagnostic GetDiagnotic(
            string id,
            string message,
            DiagnosticSeverity severity,
            int warningLevel)
        {
            return Diagnostic.Create(
                id,
                "Vetuviem Generation",
                message,
                severity,
                severity,
                true,
                warningLevel,
                "Model Generation");
        }
    }
}
