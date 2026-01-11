using BOOSE;
using System;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Rectangle command to draw a rectangle with specified dimensions.
    /// This command takes two parameters (width and height) and draws a rectangle outline at the current pen position.
    /// Example user input: "rect 100,150" or "RECT 200 300"
    /// </summary>
    public class AppRectangle : ICommand
    {
        /// <summary>
        /// The canvas instance on which the rectangle will be drawn.
        /// </summary>
        private readonly ICanvas _canvas;

        /// <summary>
        /// The stored program context used to evaluate variable expressions.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The width of the rectangle, validated and stored during parameter checking.
        /// </summary>
        private int _width;

        /// <summary>
        /// The height of the rectangle, validated and stored during parameter checking.
        /// </summary>
        private int _height;

        /// <summary>
        /// The width parameter string (may contain variable names).
        /// </summary>
        private string _widthParam;

        /// <summary>
        /// The height parameter string (may contain variable names).
        /// </summary>
        private string _heightParam;

        /// <summary>
        /// Initializes a new instance of the AppRectangle class with a canvas reference.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw the rectangle. Must not be null.</param>
        /// <exception cref="ArgumentNullException">Thrown when canvas is null.</exception>
        public AppRectangle(ICanvas canvas)
        {
            _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>
        /// Validates that the Rectangle command receives exactly two parameters (width and height).
        /// The dimensions can be literal numbers or variable names.
        /// </summary>
        /// <param name="parameters">The parameters array to validate.</param>
        /// <exception cref="CommandException">Thrown when the parameters are missing or incorrect format.</exception>
        public void CheckParameters(string[] parameters)
        {
            // Must have exactly two parameters (width and height)
            if (parameters == null || parameters.Length != 2)
            {
                throw new CommandException("Rectangle command requires exactly two parameters: width and height.");
            }

            // Store the parameter strings for later evaluation
            _widthParam = parameters[0];
            _heightParam = parameters[1];

            // Parameters are valid - actual dimension validation happens in Execute()
            // when we have the program context and all variables are defined
        }

        /// <summary>
        /// Validates and evaluates the dimension parameters.
        /// Handles both literal numbers and variable references.
        /// </summary>
        /// <exception cref="CommandException">Thrown when the dimensions are invalid or not positive.</exception>
        private void ValidateDimensions()
        {
            // Try to parse width as a literal number first
            if (int.TryParse(_widthParam, out _width))
            {
                if (_width <= 0)
                {
                    throw new CommandException("Width must be a positive integer.");
                }

                // Now validate height
                if (int.TryParse(_heightParam, out _height))
                {
                    if (_height <= 0)
                    {
                        throw new CommandException("Height must be a positive integer.");
                    }
                    return;
                }

                // Try to evaluate height - check real variables first
                if (_program != null && AppReal.TryGetRealVariable(_heightParam, out double heightDouble))
                {
                    _height = (int)heightDouble;
                    if (_height > 0)
                    {
                        return;
                    }
                }

                // Try EvaluateExpression as fallback
                try
                {
                    string result = _program?.EvaluateExpression(_heightParam);
                    if (!string.IsNullOrEmpty(result) && int.TryParse(result, out _height) && _height > 0)
                    {
                        return;
                    }
                }
                catch { }

                throw new CommandException("Height must be a positive integer or a valid variable.");
            }

            // If width is not a literal, try to evaluate - check real variables first
            if (_program != null && AppReal.TryGetRealVariable(_widthParam, out double widthDouble))
            {
                _width = (int)widthDouble;
                if (_width > 0)
                {
                    // Width evaluated successfully, now evaluate height
                    if (int.TryParse(_heightParam, out _height))
                    {
                        if (_height <= 0)
                        {
                            throw new CommandException("Height must be a positive integer.");
                        }
                        return;
                    }

                    // Try to evaluate height - check real variables first
                    if (AppReal.TryGetRealVariable(_heightParam, out double heightDouble2))
                    {
                        _height = (int)heightDouble2;
                        if (_height > 0)
                        {
                            return;
                        }
                    }

                    // Try EvaluateExpression for complex expressions
                    try
                    {
                        string resultH = _program.EvaluateExpression(_heightParam);
                        if (!string.IsNullOrEmpty(resultH) && int.TryParse(resultH, out _height) && _height > 0)
                        {
                            return;
                        }
                    }
                    catch { }

                    throw new CommandException("Height must be a positive integer or a valid variable.");
                }
            }

            // Final fallback: try EvaluateExpression for complex expressions
            if (_program != null)
            {
                try
                {
                    string resultW = _program.EvaluateExpression(_widthParam);
                    if (string.IsNullOrEmpty(resultW))
                    {
                        throw new CommandException($"Variable '{_widthParam}' not found or has no value.");
                    }
                    
                    if (int.TryParse(resultW, out _width) && _width > 0)
                    {
                        // Width evaluated successfully, now evaluate height
                        if (int.TryParse(_heightParam, out _height))
                        {
                            if (_height <= 0)
                            {
                                throw new CommandException("Height must be a positive integer.");
                            }
                            return;
                        }

                        // Try to evaluate height as an expression/variable
                        try
                        {
                            string resultH = _program.EvaluateExpression(_heightParam);
                            if (!string.IsNullOrEmpty(resultH) && int.TryParse(resultH, out _height) && _height > 0)
                            {
                                return;
                            }
                        }
                        catch { }

                        throw new CommandException("Height must be a positive integer or a valid variable.");
                    }
                    else
                    {
                        throw new CommandException($"Width '{_widthParam}' evaluated to '{resultW}' which is not a positive integer.");
                    }
                }
                catch (CommandException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new CommandException($"Error evaluating width '{_widthParam}': {ex.Message}");
                }
            }

            throw new CommandException("Width and height must be positive integers or variables (example: 100 150 or width height).");
        }

        /// <summary>
        /// Compiles the Rectangle command. No compilation is needed for simple drawing commands.
        /// </summary>
        public void Compile()
        {
            // Nothing to compile for a simple rectangle command
        }

        /// <summary>
        /// Executes the Rectangle command by drawing a rectangle outline at the current pen position.
        /// Re-evaluates dimensions at execution time to support variable changes.
        /// </summary>
        public void Execute()
        {
            // Re-validate and evaluate dimensions in case variables have changed
            ValidateDimensions();
            // Draw the rectangle with the specified dimensions at the current pen position
            // filled=false means the rectangle will be drawn as an outline
            _canvas.Rect(_width, _height, false);
        }

        /// <summary>
        /// Sets up the Rectangle command with parameters and performs validation.
        /// </summary>
        /// <param name="Program">The stored program context for evaluating variable expressions.</param>
        /// <param name="Params">The parameter string to parse and validate (should contain width and height separated by space or comma).</param>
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

