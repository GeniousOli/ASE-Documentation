using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BOOSE;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Reset command that resets the canvas to its initial state.
    /// This command clears all drawings and repositions the pen to the starting position.
    /// </summary>
    internal class Reset : ICommand
    {
        /// <summary>
        /// The canvas instance on which the reset operation will be performed.
        /// </summary>
        private readonly ICanvas _canvas;

        /// <summary>
        /// Initializes a new instance of the Reset class with a canvas reference.
        /// </summary>
        /// <param name="canvas">The canvas to be reset. Must not be null.</param>
        /// <exception cref="ArgumentNullException">Thrown when canvas is null.</exception>
        public Reset(ICanvas canvas)
        {
            _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>
        /// Validates that the Reset command receives no parameters.
        /// </summary>
        /// <param name="Parameters">The parameters array to validate.</param>
        /// <exception cref="CommandException">Thrown when parameters are provided to the Reset command.</exception>
        public void CheckParameters(string[] Parameters)
        {
            // Reset command takes no parameters
            if (Parameters != null && Parameters.Length > 0)
            {
                throw new CommandException("Reset command takes no parameters");
            }
        }

        /// <summary>
        /// Compiles the Reset command. No compilation is needed for this command.
        /// </summary>
        public void Compile()
        {
            // No compilation needed for Reset command
        }

        /// <summary>
        /// Executes the Reset command by resetting the canvas and pen position.
        /// </summary>
        public void Execute()
        {
            _canvas.Reset();
        }

        /// <summary>
        /// Sets up the Reset command with parameters and performs validation.
        /// </summary>
        /// <param name="Program">The stored program context (not used by Reset command).</param>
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