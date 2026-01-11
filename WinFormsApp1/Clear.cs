using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BOOSE;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Clear command that clears the drawing canvas.
    /// This command takes no parameters and removes all drawings from the canvas.
    /// </summary>
    internal class Clear : ICommand
    {
        /// <summary>
        /// The canvas instance on which the clear operation will be performed.
        /// </summary>
        private readonly ICanvas _canvas;

        /// <summary>
        /// Initializes a new instance of the Clear class with a canvas reference.
        /// </summary>
        /// <param name="canvas">The canvas to be cleared. Must not be null.</param>
        /// <exception cref="ArgumentNullException">Thrown when canvas is null.</exception>
        public Clear(ICanvas canvas)
        {
            _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>
        /// Validates that the Clear command receives no parameters.
        /// </summary>
        /// <param name="Parameters">The parameters array to validate.</param>
        /// <exception cref="CommandException">Thrown when parameters are provided to the Clear command.</exception>
        public void CheckParameters(string[] Parameters)
        {
            // Clear command takes no parameters
            if (Parameters != null && Parameters.Length > 0)
            {
                throw new CommandException("Clear command takes no parameters");
            }
        }

        /// <summary>
        /// Compiles the Clear command. No compilation is needed for this command.
        /// </summary>
        public void Compile()
        {
            // No compilation needed for Clear command
        }

        /// <summary>
        /// Executes the Clear command by clearing the canvas.
        /// </summary>
        public void Execute()
        {
            _canvas.Clear();
        }

        /// <summary>
        /// Sets up the Clear command with parameters and performs validation.
        /// </summary>
        /// <param name="Program">The stored program context (not used by Clear command).</param>
        /// <param name="Params">The parameter string to parse and validate.</param>
        /// <exception cref="CommandException">Thrown when invalid parameters are provided.</exception>
        public void Set(StoredProgram Program, string Params)
        {
            // Parse and validate parameters
            string[] parameters = string.IsNullOrWhiteSpace(Params) 
                ? System.Array.Empty<string>() 
                : Params.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            
            CheckParameters(parameters);
        }
    }
}
