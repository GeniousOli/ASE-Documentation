using BOOSE;
using System;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE End Method command to mark the end of a method block.
    /// Syntax: end method
    /// </summary>
    public class AppEndMethod : ICommand
    {
        /// <summary>
        /// The stored program context.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// Initializes a new instance of the AppEndMethod class.
        /// </summary>
        public AppEndMethod()
        {
        }

        /// <summary>
        /// Validates the End Method command parameters.
        /// </summary>
        /// <param name="parameters">The parameters array.</param>
        public void CheckParameters(string[] parameters)
        {
            // End method takes no parameters
            if (parameters != null && parameters.Length > 0)
            {
                // Allow single "method" parameter (part of "end method" syntax)
                if (parameters.Length == 1 && parameters[0].Equals("method", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                throw new CommandException("End method command does not take any parameters (use 'end method').");
            }
        }

        /// <summary>
        /// Compiles the End Method command.
        /// </summary>
        public void Compile()
        {
            // Nothing to compile
        }

        /// <summary>
        /// Executes the End Method command.
        /// </summary>
        public void Execute()
        {
            // Method execution is handled by Form1
        }

        /// <summary>
        /// Sets up the End Method command with the program context and parameters.
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="Params">The parameter string.</param>
        public void Set(StoredProgram program, string Params)
        {
            _program = program;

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

            // Parse the parameters
            string[] parameters = string.IsNullOrWhiteSpace(cleanParams)
                ? System.Array.Empty<string>()
                : cleanParams.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            // Validate parameters
            CheckParameters(parameters);
        }
    }
}