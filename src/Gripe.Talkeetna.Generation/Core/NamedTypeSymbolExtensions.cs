// Copyright (c) 2022 DPVreony and Contributors. All rights reserved.
// DPVreony and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Gripe.Talkeetna.Generation.Core
{
    /// <summary>
    /// Extension methods for working with Named Type Symbols.
    /// </summary>
    internal static class NamedTypeSymbolExtensions
    {
        /// <summary>
        /// Gets the full name for a named type symbol.
        /// </summary>
        /// <param name="namedTypeSymbol">The named type symbol.</param>
        /// <returns>The full name.</returns>
        internal static string GetFullName(this INamedTypeSymbol namedTypeSymbol)
        {
            if (namedTypeSymbol == null)
            {
                throw new ArgumentNullException(nameof(namedTypeSymbol));
            }

            return namedTypeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        }

        /// <summary>
        /// Gets type parameter syntax nodes for a named type symbol.
        /// </summary>
        /// <param name="namedTypeSymbol">The named type symbol whose type parameters are retrieved.</param>
        /// <returns>An enumerable containing a type parameter syntax node for each type parameter.</returns>
        internal static IEnumerable<TypeParameterSyntax> GetTypeParameterSeparatedSyntaxList(this INamedTypeSymbol namedTypeSymbol)
        {
            foreach (var typeParameterSymbol in namedTypeSymbol.TypeParameters)
            {
                yield return SyntaxFactory.TypeParameter(typeParameterSymbol.Name);
            }
        }

        /// <summary>
        /// Determines whether a derived type's type parameter corresponds to a base type parameter with a not-null
        /// constraint.
        /// </summary>
        /// <param name="derivedTypeSymbol">The derived named type symbol.</param>
        /// <param name="typeParameterSymbol">The type parameter to check.</param>
        /// <returns><see langword="true"/> if the corresponding base type parameter has a not-null constraint; otherwise, <see
        /// langword="false"/>.</returns>
        internal static bool BaseClassHasNotNullConstraint(this INamedTypeSymbol derivedTypeSymbol, ITypeParameterSymbol typeParameterSymbol)
        {
            var baseType = derivedTypeSymbol.BaseType;
            if (baseType == null || !baseType.IsGenericType)
                return false;

            // Find the index of the type parameter in the derived class
            int paramIndex = derivedTypeSymbol.TypeParameters.IndexOf(typeParameterSymbol);
            if (paramIndex < 0 || paramIndex >= baseType.TypeArguments.Length)
                return false;

            // Get the corresponding type parameter symbol from the base type definition
            var baseTypeDef = baseType.OriginalDefinition;
            if (paramIndex >= baseTypeDef.TypeParameters.Length)
                return false;

            var baseTypeParam = baseTypeDef.TypeParameters[paramIndex];
            return baseTypeParam.HasNotNullConstraint;
        }

        /// <summary>
        /// Determines whether a base type parameter corresponding to the specified type parameter has the not-null
        /// constraint.
        /// </summary>
        /// <param name="derivedTypeSymbol">The derived named type to inspect.</param>
        /// <param name="typeParameterSymbol">The type parameter to locate in the derived type.</param>
        /// <returns><see langword="true"/> if a corresponding base type parameter has the not-null constraint; otherwise, <see
        /// langword="false"/>.</returns>
        internal static bool AnyBaseHasNotNullConstraint(this INamedTypeSymbol derivedTypeSymbol, ITypeParameterSymbol typeParameterSymbol)
        {
            // Find the index of the type parameter in the derived class
            int paramIndex = derivedTypeSymbol.TypeParameters.IndexOf(typeParameterSymbol);
            if (paramIndex < 0)
                return false;

            var current = derivedTypeSymbol.BaseType;
            while (current != null && current.TypeParameters.Length > paramIndex)
            {
                var baseTypeParam = current.TypeParameters[paramIndex];
                if (baseTypeParam.HasNotNullConstraint)
                {
                    return true;
                }

                current = current.BaseType;
            }

            return false;
        }

        /// <summary>
        /// Gets the Type Arguments based on the type symbol of a base class.
        /// </summary>
        /// <param name="baseClass">Base class to check.</param>
        /// <returns>Collection of Tye Arguments.</returns>
        internal static IEnumerable<TypeSyntax> GetTypeArgumentsFromTypeParameters(this INamedTypeSymbol baseClass)
        {
            foreach (var typeParameterSymbol in baseClass.TypeArguments)
            {
                // this deals with nullable hiding the type we're prefixing.
                var typeToCheckForGlobalPrefix =
                    typeParameterSymbol is INamedTypeSymbol namedTypeSymbol &&
                    typeParameterSymbol.Name.Equals("Nullable")
                        ? namedTypeSymbol.TypeArguments.First()
                        : typeParameterSymbol;

                string typeName = (typeToCheckForGlobalPrefix.TypeKind != TypeKind.TypeParameter && typeToCheckForGlobalPrefix.SpecialType == SpecialType.None ? "global::" : string.Empty)
                                  + typeParameterSymbol.ToDisplayString();

                yield return SyntaxFactory.ParseTypeName(typeName);
            }
        }
    }
}
