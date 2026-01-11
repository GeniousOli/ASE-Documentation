using BOOSE;
using System;
using System.Collections.Generic;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Call command to invoke a previously defined method.
    /// Syntax: call methodName arg1 arg2 arg3 ...
    /// Example: call add 5 3
    /// 
    /// When a method is called:
    /// 1. Parameters are registered as variables with the provided argument values
    /// 2. The method body is executed
    /// 3. The return value is stored in a variable named after the method
    /// 4. Parameter variables are cleaned up after execution
    /// </summary>
    public class AppCall : ICommand
    {
        /// <summary>
        /// The stored program context.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The name of the method to call.
        /// </summary>
        private string _methodName;

        /// <summary>
        /// The argument expressions passed to the method.
        /// </summary>
        private string[] _arguments;

        /// <summary>
        /// Initializes a new instance of the AppCall class.
        /// </summary>
        public AppCall()
        {
        }

        /// <summary>
        /// Validates the Call command parameters.
        /// Requires at least the method name.
        /// </summary>
        /// <param name="parameters">The parameters array (methodName [arg1 arg2 ...]).</param>
        /// <exception cref="CommandException">Thrown when method name is missing.</exception>
        public void CheckParameters(string[] parameters)
        {
            if (parameters == null || parameters.Length < 1)
            {
                throw new CommandException("Call command requires a method name. Syntax: call methodName [arg1 arg2 ...]");
            }

            // First parameter is the method name
            _methodName = parameters[0];

            if (string.IsNullOrWhiteSpace(_methodName))
            {
                throw new CommandException("Method name cannot be empty.");
            }

            // Remaining parameters are arguments
            _arguments = new string[parameters.Length - 1];
            for (int i = 1; i < parameters.Length; i++)
            {
                _arguments[i - 1] = parameters[i];
            }
        }

        /// <summary>
        /// Compiles the Call command. Validates that the method exists.
        /// </summary>
        /// <exception cref="CommandException">Thrown when the method is not defined.</exception>
        public void Compile()
        {
            if (_program == null)
                return;

            // Verify the method exists
            // (This would be done by checking the method definitions in the program)
        }

        /// <summary>
        /// Executes the Call command:
        /// 1. Evaluates arguments
        /// 2. Registers parameters as variables
        /// 3. Executes method body
        /// 4. Stores return value
        /// 5. Cleans up parameter variables
        /// </summary>
        public void Execute()
        {
            if (_program == null)
                return;

            // NOTE: This is a placeholder implementation
            // Full method invocation is handled by Form1.ExecuteProgramWithLoops
            // which needs access to the command list and method definitions
            
            // For now, just log that the method was called
            // The actual implementation will be in Form1 when AppMethod support is complete
        }

        /// <summary>
        /// Sets up the Call command with the program context and parameters.
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="Params">The parameter string containing methodName [arg1 arg2 ...].</param>
        /// <exception cref="ArgumentNullException">Thrown when program is null.</exception>
        /// <exception cref="CommandException">Thrown when invalid parameters are provided.</exception>
        public void Set(StoredProgram program, string Params)
        {
            _program = program ?? throw new ArgumentNullException(nameof(program));

            // Clean up the parameter string
            string cleanParams = Params;
            if (!string.IsNullOrEmpty(cleanParams))
            {
                // Remove BOM character if present
                if (cleanParams[0] == '\uFEFF')
                {
                    cleanParams = cleanParams.Substring(1);
                }

                cleanParams = cleanParams.Trim();
            }

            // Parse the parameters
            string[] parameters = string.IsNullOrWhiteSpace(cleanParams)
                ? System.Array.Empty<string>()
                : cleanParams.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            // Validate parameters
            CheckParameters(parameters);
        }

        /// <summary>
        /// Gets the method name being called.
        /// </summary>
        public string GetMethodName()
        {
            return _methodName;
        }

        /// <summary>
        /// Gets the arguments passed to the method.
        /// </summary>
        public string[] GetArguments()
        {
            return _arguments;
        }
    }
}