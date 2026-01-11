using BOOSE;
using System;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Circle command to draw a circle with a given radius.
    /// This command takes one parameter (the radius) and draws a circle outline at the current pen position.
    /// Example user input: "circle 50" or "CIRCLE 100"
    /// </summary>
    public class AppCircle : ICommand
    {
        /// <summary>
        /// The canvas instance on which the circle will be drawn.
        /// </summary>
        private readonly ICanvas _canvas;

        /// <summary>
        /// The stored program context used to evaluate variable expressions.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The radius of the circle, validated and stored during parameter checking.
        /// </summary>
        private double _radius;

        /// <summary>
        /// The radius parameter string (may contain variable names).
        /// </summary>
        private string _radiusParam;

        /// <summary>
        /// Initializes a new instance of the AppCircle class with a canvas reference.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw the circle. Must not be null.</param>
        /// <exception cref="ArgumentNullException">Thrown when canvas is null.</exception>
        public AppCircle(ICanvas canvas)
        {
            _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>
        /// Validates that the Circle command receives exactly one parameter (the radius).
        /// The radius can be a literal number or a variable name.
        /// </summary>
        /// <param name="parameters">The parameters array to validate.</param>
        /// <exception cref="CommandException">Thrown when the radius parameter is missing.</exception>
        public void CheckParameters(string[] parameters)
        {
            // Must have exactly one parameter (the radius)
            if (parameters == null || parameters.Length != 1)
            {
                throw new CommandException("Circle command requires exactly one parameter: the radius.");
            }

            // Store the parameter string for later evaluation
            _radiusParam = parameters[0];

            // Parameters are valid - actual radius validation happens in Execute()
            // when we have the program context and all variables are defined
        }

        /// <summary>
        /// Validates and evaluates the radius parameter.
        /// Handles both literal numbers and variable references.
        /// </summary>
        /// <exception cref="CommandException">Thrown when the radius is invalid or not positive.</exception>
        private void ValidateRadius()
        {
            // Try to parse as a literal number first
            if (double.TryParse(_radiusParam, out _radius))
            {
                if (_radius <= 0)
                {
                    throw new CommandException("Radius must be a positive number (example: 50 or 75.5).");
                }
                return;
            }

            // If not a literal, try to evaluate as an expression/variable
            if (_program != null)
            {
                try
                {
                    // First check if it's a real variable with full precision
                    if (AppReal.TryGetRealVariable(_radiusParam, out double realValue))
                    {
                        _radius = realValue;
                        if (_radius > 0)
                        {
                            return;
                        }
                        else
                        {
                            throw new CommandException($"Radius must be positive, but '{_radiusParam}' evaluated to {_radius}.");
                        }
                    }
                    
                    // Fall back to EvaluateExpression
                    string result = _program.EvaluateExpression(_radiusParam);
                    if (!string.IsNullOrEmpty(result) && double.TryParse(result, out _radius) && _radius > 0)
                    {
                        return;
                    }
                    else if (string.IsNullOrEmpty(result))
                    {
                        throw new CommandException($"Variable '{_radiusParam}' not found or has no value.");
                    }
                    else if (_radius <= 0)
                    {
                        throw new CommandException($"Radius must be positive, but '{_radiusParam}' evaluated to {_radius}.");
                    }
                }
                catch (CommandException)
                {
                    throw; // Re-throw our messages
                }
                catch (Exception ex)
                {
                    throw new CommandException($"Error evaluating radius '{_radiusParam}': {ex.Message}");
                }
            }

            throw new CommandException("Radius must be a positive number or a valid variable (example: 50 or myVar).");
        }

        /// <summary>
        /// Compiles the Circle command. No compilation is needed for simple drawing commands.
        /// </summary>
        public void Compile()
        {
            // Nothing to compile for a simple circle
        }

        /// <summary>
        /// Executes the Circle command by drawing a circle outline at the current pen position.
        /// Re-evaluates the radius at execution time to support variable changes.
        /// </summary>
        public void Execute()
        {
            // Re-validate and evaluate the radius in case variables have changed
            ValidateRadius();
            // Call canvas.Circle with the radius (converted to int) and filled=false for outline
            _canvas.Circle((int)_radius, false);
        }

        /// <summary>
        /// Sets up the Circle command with parameters and performs validation.
        /// </summary>
        /// <param name="Program">The stored program context for evaluating variable expressions.</param>
        /// <param name="Params">The parameter string to parse and validate (should contain the radius).</param>
        /// <exception cref="CommandException">Thrown when invalid parameters are provided.</exception>
        public void Set(StoredProgram Program, string Params)
        {
            _program = Program;
            
            // Parse the parameter string into an array
            string[] parameters = string.IsNullOrWhiteSpace(Params)
                ? System.Array.Empty<string>()
                : Params.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            // Validate the parameters
            CheckParameters(parameters);
        }
    }
}