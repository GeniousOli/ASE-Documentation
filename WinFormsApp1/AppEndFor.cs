using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Endfor command to mark the end of a for loop block.
    /// Used after a For command to close the loop execution block.
    /// Syntax: endfor or end for
    /// Example: for i = 1 to 10 step 1 ... endfor
    /// </summary>
    public class AppEndFor : ICommand
    {
        /// <summary>
        /// The stored program context.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// Initializes a new instance of the AppEndFor class.
        /// </summary>
        public AppEndFor()
        {
        }

        /// <summary>
        /// Validates the Endfor command parameters.
        /// The Endfor command typically takes no parameters.
        /// </summary>
        /// <param name="parameters">The parameters array.</param>
        public void CheckParameters(string[] parameters)
        {
            // Endfor command takes no parameters normally
            // But it may receive "for" when the syntax is "end for" (two words)
            if (parameters != null && parameters.Length > 0)
            {
                // Allow single "for" parameter (part of "end for" syntax)
                if (parameters.Length == 1 && parameters[0].Equals("for", StringComparison.OrdinalIgnoreCase))
                {
                    return; // This is valid - it's the "end for" syntax
                }

                // Any other parameters are invalid
                throw new CommandException("Endfor command does not take any parameters (use 'endfor' or 'end for').");
            }
        }

        /// <summary>
        /// Compiles the Endfor command.
        /// </summary>
        public void Compile()
        {
            // Nothing to compile
        }

        /// <summary>
        /// Executes the Endfor command.
        /// The actual loop control is handled by the program execution loop.
        /// </summary>
        public void Execute()
        {
            // The actual loop control is handled by Form1.ExecuteProgramWithLoops
        }

        /// <summary>
        /// Sets up the Endfor command with the program context and parameters.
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
