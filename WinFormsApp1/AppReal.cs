using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BOOSE;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Real command to declare real (floating-point) variables.
    /// Adds custom restrictions to limit the total number of variables to no more than 100.
    /// Throws a RestrictionException if the limit is exceeded.
    /// </summary>
    public class AppReal : ICommand
    {
        /// <summary>
        /// A static variable to track the number of declared real variables.
        /// </summary>
        private static int variablenum = 0;

        /// <summary>
        /// A static dictionary to store real variable values with full precision.
        /// This works around the limitation of Evaluation.Value being an int.
        /// </summary>
        private static Dictionary<string, double> _realVariables = new Dictionary<string, double>();

        /// <summary>
        /// The stored program context where variables will be registered.
        /// </summary>
        private StoredProgram _program;

        /// <summary>
        /// The variable name to be declared or assigned.
        /// </summary>
        private string _variableName;

        /// <summary>
        /// The initial value expression for the variable (can be a literal number or an expression).
        /// </summary>
        private string _initialValue;

        /// <summary>
        /// Indicates whether this is an assignment operation (has = operator in params).
        /// </summary>
        private bool _isAssignment;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppReal"/> class.
        /// </summary>
        public AppReal()
        {
            // Constructor body can be empty as initialization happens in Set method
        }

        /// <summary>
        /// Sets the variable name explicitly. Used for assignments where the variable name
        /// is the command type and not included in the parameters.
        /// </summary>
        /// <param name="variableName">The name of the variable being assigned.</param>
        public void SetVariableName(string variableName)
        {
            _variableName = variableName;
        }

        /// <summary>
        /// Validates that a real variable name is provided and checks restrictions.
        /// Also handles optional initialization values (e.g., "radius" or "width = 2.5*radius").
        /// For assignments to existing variables, validation happens in Execute() method.
        /// </summary>
        /// <param name="parameters">The parameters array containing the variable name and optional value.</param>
        /// <exception cref="CommandException">Thrown when no variable name is provided or format is invalid.</exception>
        public void CheckParameters(string[] parameters)
        {
            // Must have at least one parameter (variable name) unless it was already set via SetVariableName
            if (string.IsNullOrEmpty(_variableName))
            {
                if (parameters == null || parameters.Length < 1)
                {
                    throw new CommandException("Real command requires at least one parameter: the variable name.");
                }

                // Validate that the variable name is not empty
                if (string.IsNullOrWhiteSpace(parameters[0]))
                {
                    throw new CommandException("Variable name cannot be empty.");
                }

                _variableName = parameters[0];

                // Check if there's an initialization value
                if (parameters.Length > 1)
                {
                    // Join remaining parameters as the initial value expression (supports expressions like "2.5*radius")
                    _initialValue = string.Join(" ", parameters.Skip(1));
                }
                else
                {
                    _initialValue = "0.0";
                }
            }
            else
            {
                // Variable name was already set via SetVariableName (this is an assignment)
                // All parameters should be part of the value expression
                if (parameters != null && parameters.Length > 0)
                {
                    _initialValue = string.Join(" ", parameters);
                }
                else
                {
                    _initialValue = "0.0";
                }
            }

            // Note: For assignments (where variable already exists), we don't check restrictions
            // Restrictions are only enforced for new variable declarations in Execute()
            // Variable existence validation also happens in Execute() for assignments
        }

        /// <summary>
        /// Evaluates an expression that may contain variables and arithmetic operators.
        /// Supports operators: +, -, *, /, % with standard precedence.
        /// </summary>
        /// <param name="expression">The expression to evaluate (e.g., "2.5*radius", "10.5 + x", "height - 5.2").</param>
        /// <returns>The double result of the expression.</returns>
        /// <exception cref="CommandException">Thrown when the expression cannot be evaluated.</exception>
        private double EvaluateArithmeticExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                return 0.0;

            try
            {
                // Use DataTable.Compute for simple expression evaluation
                // This supports +, -, *, /, % and parentheses
                var dataTable = new System.Data.DataTable();
                
                // Replace variable names with their values
                string evaluableExpression = expression;
                
                // Find all potential variable names and replace them
                var words = System.Text.RegularExpressions.Regex.Matches(expression, @"[a-zA-Z_]\w*");
                foreach (System.Text.RegularExpressions.Match match in words)
                {
                    string varName = match.Value;
                    // Check if this is a variable in the program
                    if (_program != null && _program.VariableExists(varName))
                    {
                        string varValue = null;
                        double varDoubleValue = 0.0;
                        
                        // 1. First check if it's a real variable in our dictionary
                        if (_realVariables.ContainsKey(varName))
                        {
                            varDoubleValue = _realVariables[varName];
                            evaluableExpression = evaluableExpression.Replace(varName, varDoubleValue.ToString());
                            continue;
                        }
                        
                        // 2. Try EvaluateExpression (preserves expressions and full precision)
                        try
                        {
                            varValue = _program.EvaluateExpression(varName);
                            if (!string.IsNullOrEmpty(varValue) && double.TryParse(varValue, out varDoubleValue))
                            {
                                evaluableExpression = evaluableExpression.Replace(varName, varDoubleValue.ToString());
                                continue;
                            }
                        }
                        catch { }
                        
                        // 3. Fall back to GetVarValue
                        varValue = _program.GetVarValue(varName);
                        if (!string.IsNullOrEmpty(varValue) && double.TryParse(varValue, out varDoubleValue))
                        {
                            evaluableExpression = evaluableExpression.Replace(varName, varDoubleValue.ToString());
                        }
                    }
                }
                
                // Now evaluate the expression with variable values replaced
                var result = dataTable.Compute(evaluableExpression, null);
                
                if (result != null && double.TryParse(result.ToString(), out double doubleResult))
                {
                    return doubleResult;
                }
            }
            catch (Exception ex)
            {
                throw new CommandException($"Cannot evaluate expression '{expression}': {ex.Message}");
            }

            throw new CommandException($"Cannot evaluate expression '{expression}' as a real number.");
        }

        /// <summary>
        /// Restricts the number of real variables to be no more than 100.
        /// Throws a <see cref="RestrictionException"/> if the count would exceed 100.
        /// </summary>
        /// <exception cref="RestrictionException">Thrown when the variable count exceeds 100.</exception>
        private void Restrictions()
        {
            if (variablenum >= 100)
            {
                throw new RestrictionException("Error, Variables more than 100.");
            }
        }

        /// <summary>
        /// Compiles the Real command. No compilation is needed for variable declaration.
        /// </summary>
        public void Compile()
        {
            // Nothing to compile for a simple variable declaration
        }

        /// <summary>
        /// Executes the Real command by registering the variable in the stored program or updating it if it already exists.
        /// If an initial value was provided, it will be evaluated and assigned.
        /// This supports both declarations (real radius) and assignments (radius = 50.5).
        /// </summary>
        public void Execute()
        {
            if (_program == null)
                return;

            // Evaluate the value to be assigned
            double valueToAssign = 0.0;
            if (!string.IsNullOrEmpty(_initialValue) && _initialValue != "0.0")
            {
                // Try to parse as a literal real number first
                if (double.TryParse(_initialValue, out double literalValue))
                {
                    valueToAssign = literalValue;
                }
                else
                {
                    // Try to evaluate as an arithmetic expression with variables
                    try
                    {
                        valueToAssign = EvaluateArithmeticExpression(_initialValue);
                    }
                    catch (Exception ex)
                    {
                        throw new CommandException($"Error evaluating initial value '{_initialValue}': {ex.Message}");
                    }
                }
            }

            // Check if this is a declaration or an assignment
            if (_program.VariableExists(_variableName))
            {
                // Variable already exists
                if (_isAssignment)
                {
                    // This is an explicit assignment (has = operator)
                    // Store the full precision value in our static dictionary
                    _realVariables[_variableName] = valueToAssign;
                    // Note: We don't call UpdateVariable because it expects an int
                    // The dictionary is our source of truth for real variables
                }
                else
                {
                    // This is trying to use an existing variable name as a command without assignment
                    throw new CommandException($"'{_variableName}' is a variable, not a command. Did you mean '{_variableName} = value'?");
                }
            }
            else
            {
                // Variable doesn't exist - this is a declaration
                // Check restrictions before creating a new variable
                Restrictions();

                var eval = new Evaluation();
                eval.VarName = _variableName;
                // Store the value as a string representation in Expression to preserve full precision
                // Don't cast to int - this loses the decimal part
                eval.Expression = valueToAssign.ToString();
                // For Value field, we need to provide something, but Expression should be primary
                eval.Value = 0;  // Placeholder - Expression is what matters
                
                _program.AddVariable(eval);
                
                // Also store in our static dictionary to preserve full precision
                _realVariables[_variableName] = valueToAssign;
                
                variablenum++;
            }
        }

        /// <summary>
        /// Sets up the Real command with the program context and parameters.
        /// Handles both simple declarations (real radius) and initializations (real radius = 50.5).
        /// Also handles assignments (width = 2.5*radius where width is the command name).
        /// </summary>
        /// <param name="program">The stored program context where variables will be registered.</param>
        /// <param name="Params">The parameter string containing the variable name and optional initialization value.</param>
        /// <exception cref="CommandException">Thrown when invalid parameters are provided.</exception>
        public void Set(StoredProgram program, string Params)
        {
            _program = program ?? throw new ArgumentNullException(nameof(program));
            _isAssignment = false;

            // Clean up the parameter string (remove BOM and trim)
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
            
            // Parse the parameter string into an array
            // Split on spaces, tabs, and commas, but handle = specially
            string[] rawParams = string.IsNullOrWhiteSpace(cleanParams)
                ? System.Array.Empty<string>()
                : cleanParams.Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);

            // Check if this contains an = operator
            bool hasAssignmentOperator = rawParams.Any(p => p == "=");

            if (hasAssignmentOperator)
            {
                _isAssignment = true;
                
                // Find the position of =
                int equalsIndex = System.Array.IndexOf(rawParams, "=");
                
                // Everything before = is the variable name(s) - should be just one
                if (equalsIndex > 0 && !string.IsNullOrEmpty(_variableName))
                {
                    // Variable name was already set via SetVariableName (this is an assignment)
                    // Parameters after = are the value expression
                    List<string> valueParams = new List<string>();
                    for (int i = equalsIndex + 1; i < rawParams.Length; i++)
                    {
                        valueParams.Add(rawParams[i]);
                    }
                    CheckParameters(valueParams.ToArray());
                }
                else if (equalsIndex > 0)
                {
                    // This is a declaration with initialization (real x = 0.5)
                    // Extract variable name and value expression
                    List<string> allParams = new List<string>();
                    
                    // Add the variable name (should be before =)
                    for (int i = 0; i < equalsIndex; i++)
                    {
                        allParams.Add(rawParams[i]);
                    }
                    
                    // Add the value expression (after =)
                    for (int i = equalsIndex + 1; i < rawParams.Length; i++)
                    {
                        allParams.Add(rawParams[i]);
                    }
                    
                    CheckParameters(allParams.ToArray());
                }
            }
            else
            {
                // No assignment operator - simple declaration
                CheckParameters(rawParams);
            }
        }

        /// <summary>
        /// Resets the variable counter. Useful for testing or restarting the program.
        /// </summary>
        public static void ResetVariableCount()
        {
            variablenum = 0;
            _realVariables.Clear();
        }

        /// <summary>
        /// Gets the value of a real variable if it exists in the dictionary.
        /// This allows other classes like AppWrite to access real variable values with full precision.
        /// </summary>
        /// <param name="variableName">The name of the variable to retrieve.</param>
        /// <param name="value">The double value of the variable (output parameter).</param>
        /// <returns>True if the variable exists and was retrieved, false otherwise.</returns>
        public static bool TryGetRealVariable(string variableName, out double value)
        {
            return _realVariables.TryGetValue(variableName, out value);
        }

        /// <summary>
        /// Sets the value of a real variable in the dictionary.
        /// This allows other commands like AppPeek to update real variable values with full precision.
        /// </summary>
        /// <param name="variableName">The name of the variable to set.</param>
        /// <param name="value">The double value to set.</param>
        public static void SetRealVariable(string variableName, double value)
        {
            _realVariables[variableName] = value;
        }
    }
}

