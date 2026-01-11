using BOOSE;
using System;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE MoveTo command to move the pen to a specified position.
    /// This command takes two parameters (X and Y coordinates) and moves the pen to that location without drawing.
    /// Example user input: "moveto 100,150" or "MOVETO 200 300"
    /// </summary>
    public class AppMoveto : ICommand
    {
        /// <summary>
        /// The canvas instance on which the pen position will be updated.
        /// </summary>
        private readonly ICanvas _canvas;

        /// <summary>
        /// The stored program context used to evaluate variable expressions.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The X coordinate to move the pen to.
        /// </summary>
        private int _x;

        /// <summary>
        /// The Y coordinate to move the pen to.
        /// </summary>
        private int _y;

        /// <summary>
        /// The X coordinate parameter string (may contain variable names).
        /// </summary>
        private string _xParam;

        /// <summary>
        /// The Y coordinate parameter string (may contain variable names).
        /// </summary>
        private string _yParam;

        /// <summary>
        /// Initializes a new instance of the AppMoveto class with a canvas reference.
        /// </summary>
        /// <param name="canvas">The canvas on which the pen position will be updated. Must not be null.</param>
        /// <exception cref="ArgumentNullException">Thrown when canvas is null.</exception>
        public AppMoveto(ICanvas canvas)
        {
            _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>
        /// Validates that the MoveTo command receives exactly two parameters (X and Y coordinates).
        /// The coordinates can be literal numbers or variable names.
        /// </summary>
        /// <param name="parameters">The parameters array to validate.</param>
        /// <exception cref="CommandException">Thrown when the parameters are missing or incorrect format.</exception>
        public void CheckParameters(string[] parameters)
        {
            // Must have exactly two parameters (X and Y coordinates)
            if (parameters == null || parameters.Length != 2)
            {
                throw new CommandException("MoveTo command requires exactly two parameters: X and Y coordinates.");
            }

            // Store the parameter strings for later evaluation
            _xParam = parameters[0];
            _yParam = parameters[1];

            // Parameters are valid - actual coordinate validation happens in Execute()
            // when we have the program context and all variables are defined
        }

        /// <summary>
        /// Validates and evaluates the coordinate parameters.
        /// Handles both literal numbers and variable references.
        /// </summary>
        /// <exception cref="CommandException">Thrown when the coordinates are invalid.</exception>
        private void ValidateCoordinates()
        {
            // Try to parse X as a literal number first
            if (int.TryParse(_xParam, out _x))
            {
                // Now validate Y
                if (int.TryParse(_yParam, out _y))
                {
                    return;
                }

                // Try to evaluate Y using the helper
                if (_program != null && AppReal.TryGetRealVariable(_yParam, out double yDouble))
                {
                    _y = (int)yDouble;
                    return;
                }

                // Try EvaluateExpression as fallback
                try
                {
                    string result = _program?.EvaluateExpression(_yParam);
                    if (!string.IsNullOrEmpty(result) && int.TryParse(result, out _y))
                    {
                        return;
                    }
                    else if (string.IsNullOrEmpty(result))
                    {
                        throw new CommandException($"Variable '{_yParam}' not found or has no value.");
                    }
                }
                catch (CommandException)
                {
                    throw;
                }
                catch { }

                throw new CommandException("Y coordinate must be a valid integer or a valid variable.");
            }

            // If X is not a literal, try to evaluate using the helper
            if (_program != null && AppReal.TryGetRealVariable(_xParam, out double xDouble))
            {
                _x = (int)xDouble;
                
                // Now validate Y
                if (int.TryParse(_yParam, out _y))
                {
                    return;
                }

                // Try to evaluate Y using the helper
                if (AppReal.TryGetRealVariable(_yParam, out double yDouble2))
                {
                    _y = (int)yDouble2;
                    return;
                }

                // Try EvaluateExpression for complex expressions
                try
                {
                    string resultY = _program.EvaluateExpression(_yParam);
                    if (!string.IsNullOrEmpty(resultY) && int.TryParse(resultY, out _y))
                    {
                        return;
                    }
                }
                catch { }

                throw new CommandException("Y coordinate must be a valid integer or a valid variable.");
            }

            // Final fallback: try EvaluateExpression
            if (_program != null)
            {
                try
                {
                    string resultX = _program.EvaluateExpression(_xParam);
                    if (string.IsNullOrEmpty(resultX))
                    {
                        throw new CommandException($"Variable '{_xParam}' not found or has no value.");
                    }
                    
                    if (int.TryParse(resultX, out _x))
                    {
                        // Now validate Y
                        if (int.TryParse(_yParam, out _y))
                        {
                            return;
                        }

                        // Try to evaluate Y as an expression/variable
                        try
                        {
                            string resultY = _program.EvaluateExpression(_yParam);
                            if (!string.IsNullOrEmpty(resultY) && int.TryParse(resultY, out _y))
                            {
                                return;
                            }
                            else if (string.IsNullOrEmpty(resultY))
                            {
                                throw new CommandException($"Variable '{_yParam}' not found or has no value.");
                            }
                        }
                        catch (CommandException)
                        {
                            throw;
                        }
                        catch { }

                        throw new CommandException("Y coordinate must be a valid integer or a valid variable.");
                    }
                    else
                    {
                        throw new CommandException($"X coordinate '{_xParam}' evaluated to '{resultX}' which is not a valid integer.");
                    }
                }
                catch (CommandException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new CommandException($"Error evaluating X coordinate '{_xParam}': {ex.Message}");
                }
            }

            throw new CommandException("X and Y coordinates must be valid integers or variables (example: 100 150 or x y).");
        }

        /// <summary>
        /// Compiles the MoveTo command. No compilation is needed for simple drawing commands.
        /// </summary>
        public void Compile()
        {
            // Nothing to compile for a simple moveto command
        }

        /// <summary>
        /// Executes the MoveTo command by updating the pen position without drawing.
        /// Re-evaluates coordinates at execution time to support variable changes.
        /// </summary>
        public void Execute()
        {
            // Re-validate and evaluate coordinates in case variables have changed
            ValidateCoordinates();
            // Move the pen to the specified coordinates (no line drawn)
            _canvas.MoveTo(_x, _y);
        }

        /// <summary>
        /// Sets up the MoveTo command with parameters and performs validation.
        /// </summary>
        /// <param name="Program">The stored program context for evaluating variable expressions.</param>
        /// <param name="Params">The parameter string to parse and validate (should contain X and Y coordinates separated by space or comma).</param>
        /// <exception cref="CommandException">Thrown when invalid parameters are provided.</exception>
        public void Set(StoredProgram Program, string Params)
        {
            _program = Program;
            
            // Parse the parameter string into an array
            // Support both space-separated and comma-separated formats (e.g., "100 150" or "100,150")
            string[] parameters = string.IsNullOrWhiteSpace(Params)
                ? System.Array.Empty<string>()
                : Params.Replace(',', ' ').Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            // Validate the parameters
            CheckParameters(parameters);
        }
    }
}

