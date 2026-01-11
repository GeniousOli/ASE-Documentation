using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Method command to declare a method/function.
    /// Syntax: method returnType methodName param1Type param1Name, param2Type param2Name, ...
    /// Example: method int add int a, int b
    /// </summary>
    public class AppMethod : ICommand
    {
        /// <summary>
        /// The stored program context.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The method definition being created.
        /// </summary>
        private MethodDefinition _methodDefinition;

        /// <summary>
        /// Initializes a new instance of the AppMethod class.
        /// </summary>
        public AppMethod()
        {
        }

        /// <summary>
        /// Validates the Method command parameters.
        /// Format: returnType methodName paramType1 paramName1, paramType2 paramName2, ...
        /// </summary>
        /// <param name="parameters">The parameters array.</param>
        public void CheckParameters(string[] parameters)
        {
            if (parameters == null || parameters.Length < 2)
            {
                throw new CommandException("Method command requires at least: returnType methodName");
            }
        }

        /// <summary>
        /// Compiles the Method command.
        /// </summary>
        public void Compile()
        {
            // Nothing to compile for method declaration
        }

        /// <summary>
        /// Executes the Method command - registers the method definition.
        /// </summary>
        public void Execute()
        {
            if (_program != null && _methodDefinition != null)
            {
                // Method definition is registered when we parse the declaration
                // Nothing to execute here
            }
        }

        /// <summary>
        /// Gets the method definition.
        /// </summary>
        public MethodDefinition GetMethodDefinition()
        {
            return _methodDefinition;
        }

        /// <summary>
        /// Gets the method name from the method definition.
        /// </summary>
        /// <returns>The name of the method.</returns>
        public string GetMethodName()
        {
            return _methodDefinition?.MethodName ?? string.Empty;
        }

        /// <summary>
        /// Sets the start line index for this method in the program.
        /// </summary>
        /// <param name="startIndex">The line index where the method begins.</param>
        public void SetMethodStartIndex(int startIndex)
        {
            if (_methodDefinition != null)
            {
                _methodDefinition.StartLine = startIndex;
            }
        }

        /// <summary>
        /// Sets the end line index for this method in the program.
        /// </summary>
        /// <param name="endIndex">The line index where the method ends (at 'end method').</param>
        public void SetMethodEndIndex(int endIndex)
        {
            if (_methodDefinition != null)
            {
                _methodDefinition.EndLine = endIndex;
            }
        }

        /// <summary>
        /// Sets up the Method command with the program context and parameters.
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="Params">The parameter string.</param>
        public void Set(StoredProgram program, string Params)
        {
            _program = program ?? throw new ArgumentNullException(nameof(program));

            // Clean up the parameter string
            string cleanParams = Params;
            if (!string.IsNullOrEmpty(cleanParams))
            {
                if (cleanParams[0] == '\uFEFF')
                {
                    cleanParams = cleanParams.Substring(1);
                }
                cleanParams = cleanParams.Trim();
            }

            // Parse the method signature
            // Format: returnType methodName paramType1 paramName1, paramType2 paramName2, ...
            string[] parts = cleanParams.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            
            if (parts.Length < 2)
            {
                throw new CommandException("Method requires: returnType methodName [paramType paramName, ...]");
            }

            string returnType = parts[0];
            string methodName = parts[1];

            _methodDefinition = new MethodDefinition(methodName, returnType);

            // Parse parameters if any
            if (parts.Length > 2)
            {
                string paramString = string.Join(" ", parts.Skip(2));
                string[] paramPairs = paramString.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string pair in paramPairs)
                {
                    string[] paramParts = pair.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (paramParts.Length == 2)
                    {
                        string paramType = paramParts[0];
                        string paramName = paramParts[1];
                        _methodDefinition.Parameters[paramName] = paramType;
                    }
                }
            }

            // Validate parameters
            CheckParameters(parts);
        }
    }
}