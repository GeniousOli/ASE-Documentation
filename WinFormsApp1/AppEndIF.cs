using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Endif command to mark the end of a conditional block.
    /// Used after an If or If/Else command to close the conditional execution block.
    /// Also handles "end while" and "end method" syntax by delegating when appropriate.
    /// Syntax: endif or end if or end while or end method
    /// Example: if x > 5 ... endif
    /// Example: while x > 5 ... end while
    /// Example: method int add int a, int b ... end method
    /// </summary>
    public class AppEndIF : ICommand
    {
        /// <summary>
        /// The stored program context.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The actual command to execute (either this or a delegated command).
        /// </summary>
        private ICommand _delegatedCommand;

        /// <summary>
        /// Initializes a new instance of the AppEndIF class.
        /// </summary>
        public AppEndIF()
        {
        }

        /// <summary>
        /// Validates the Endif command parameters.
        /// The Endif command typically takes no parameters, but may receive "if", "while", or "method" 
        /// when the syntax is "end if", "end while", or "end method" (two words).
        /// </summary>
        /// <param name="parameters">The parameters array.</param>
        /// <exception cref="CommandException">Thrown if parameters are invalid.</exception>
        public void CheckParameters(string[] parameters)
        {
            // Endif command takes no parameters normally
            // But it may receive "if", "while", or "method" when the syntax is "end if", "end while", or "end method" (two words)
            if (parameters != null && parameters.Length > 0)
            {
                // Allow single "if" parameter (part of "end if" syntax)
                if (parameters.Length == 1 && parameters[0].Equals("if", StringComparison.OrdinalIgnoreCase))
                {
                    return; // This is valid - it's the "end if" syntax
                }

                // Allow single "while" parameter (part of "end while" syntax)
                if (parameters.Length == 1 && parameters[0].Equals("while", StringComparison.OrdinalIgnoreCase))
                {
                    return; // This is valid - it's the "end while" syntax
                }

                // Allow single "method" parameter (part of "end method" syntax)
                if (parameters.Length == 1 && parameters[0].Equals("method", StringComparison.OrdinalIgnoreCase))
                {
                    return; // This is valid - it's the "end method" syntax
                }

                // Any other parameters are invalid
                throw new CommandException("Endif command does not take any parameters (use 'endif', 'end if', 'endwhile', 'end while', or 'end method').");
            }
        }

        /// <summary>
        /// Compiles the Endif command. No compilation needed for endif statements.
        /// </summary>
        public void Compile()
        {
            // Nothing to compile for endif
        }

        /// <summary>
        /// Executes the Endif command by popping the conditional context.
        /// If this was actually an "end while" or "end method" command, delegates appropriately.
        /// </summary>
        public void Execute()
        {
            // If we delegated to another command, use that instead
            if (_delegatedCommand != null)
            {
                _delegatedCommand.Execute();
            }
            else
            {
                // Pop the current conditional context from the stack
                ExecutionStateManager.PopContext();
            }
        }

        /// <summary>
        /// Sets up the Endif command with the program context and parameters.
        /// If the parameter is "while" (indicating "end while" syntax), delegates to AppEndWhile.
        /// If the parameter is "method" (indicating "end method" syntax), does nothing (AppEndMethod handles it).
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="Params">The parameter string (should be empty for Endif, or "if"/"while"/"method" for "end if"/"end while"/"end method").</param>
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

            // If this is "end while", delegate to AppEndWhile
            if (parameters.Length == 1 && parameters[0].Equals("while", StringComparison.OrdinalIgnoreCase))
            {
                _delegatedCommand = new AppEndWhile();
                _delegatedCommand.Set(program, "");
            }
            // If this is "end method", AppEndMethod will handle it instead
            // (Form1 will recognize "endmethod" or AppEndIF with "method" parameter and skip accordingly)
        }
    }
}