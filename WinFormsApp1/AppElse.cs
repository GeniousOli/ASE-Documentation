using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Else command for conditional execution.
    /// Used after an If command to execute alternative code when the condition is false.
    /// Syntax: if condition ... else ... endif
    /// Example: if x > 5 forward 100 else back 50 endif
    /// </summary>
    public class AppElse : ICommand
    {
        /// <summary>
        /// The stored program context.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// Initializes a new instance of the AppElse class.
        /// </summary>
        public AppElse()
        {
        }

        /// <summary>
        /// Validates the Else command parameters.
        /// The Else command typically takes no parameters.
        /// </summary>
        /// <param name="parameters">The parameters array.</param>
        /// <exception cref="CommandException">Thrown if parameters are invalid.</exception>
        public void CheckParameters(string[] parameters)
        {
            // Else command takes no parameters
            // Parameters array can be empty or null
            if (parameters != null && parameters.Length > 0)
            {
                throw new CommandException("Else command does not take any parameters.");
            }
        }

        /// <summary>
        /// Compiles the Else command. No compilation needed for else statements.
        /// </summary>
        public void Compile()
        {
            // Nothing to compile for else
        }

        /// <summary>
        /// Executes the Else command by updating the execution state.
        /// </summary>
        public void Execute()
        {
            // The ExecutionStateManager handles the logic for else blocks
            ExecutionStateManager.HandleElse();
        }

        /// <summary>
        /// Sets up the Else command with the program context and parameters.
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="Params">The parameter string (should be empty for Else).</param>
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
    }
}

