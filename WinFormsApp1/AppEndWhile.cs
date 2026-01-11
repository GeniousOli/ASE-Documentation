using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Endwhile command to mark the end of a loop block.
    /// Used after a While command to close the loop execution block.
    /// Syntax: endwhile or end while
    /// Example: while x > 5 ... endwhile
    /// </summary>
    public class AppEndWhile : ICommand
    {
        /// <summary>
        /// The stored program context.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The index of this endwhile statement in the program.
        /// </summary>
        private int _endWhileIndex = -1;

        /// <summary>
        /// The index of the matching while statement.
        /// </summary>
        private int _whileIndex = -1;

        /// <summary>
        /// Initializes a new instance of the AppEndWhile class.
        /// </summary>
        public AppEndWhile()
        {
        }

        /// <summary>
        /// Validates the Endwhile command parameters.
        /// The Endwhile command typically takes no parameters, but may receive "while" when the syntax is "end while".
        /// </summary>
        /// <param name="parameters">The parameters array.</param>
        /// <exception cref="CommandException">Thrown if parameters are invalid.</exception>
        public void CheckParameters(string[] parameters)
        {
            // Endwhile command takes no parameters normally
            // But it may receive "while" when the syntax is "end while" (two words)
            if (parameters != null && parameters.Length > 0)
            {
                // Allow single "while" parameter (part of "end while" syntax)
                if (parameters.Length == 1 && parameters[0].Equals("while", StringComparison.OrdinalIgnoreCase))
                {
                    return; // This is valid - it's the "end while" syntax
                }
                
                // Any other parameters are invalid
                throw new CommandException("Endwhile command does not take any parameters (use 'endwhile' or 'end while').");
            }
        }

        /// <summary>
        /// Compiles the Endwhile command to find matching while.
        /// </summary>
        public void Compile()
        {
            // Will be set by the caller
        }

        /// <summary>
        /// Executes the Endwhile command by jumping back to the while statement
        /// to re-evaluate the condition, or continuing past if the condition is false.
        /// </summary>
        public void Execute()
        {
            // The actual loop control is handled by the program execution loop
            // This just marks the end of the loop
        }

        /// <summary>
        /// Sets the endwhile index.
        /// </summary>
        public void SetEndWhileIndex(int index)
        {
            _endWhileIndex = index;
        }

        /// <summary>
        /// Sets the while index.
        /// </summary>
        public void SetWhileIndex(int index)
        {
            _whileIndex = index;
        }

        /// <summary>
        /// Gets the while index.
        /// </summary>
        public int GetWhileIndex()
        {
            return _whileIndex;
        }

        /// <summary>
        /// Gets the endwhile index.
        /// </summary>
        public int GetEndWhileIndex()
        {
            return _endWhileIndex;
        }

        /// <summary>
        /// Sets up the Endwhile command with the program context and parameters.
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="Params">The parameter string (should be empty for Endwhile).</param>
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
