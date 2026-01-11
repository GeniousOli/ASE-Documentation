using BOOSE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Implements the BOOSE Int command to declare integer variables.
    /// Adds custom restrictions to limit the total number of variables to no more than 100.
    /// Throws a RestrictionException if the limit is exceeded.
    /// </summary>
    public class AppInt : ICommand
    {
        /// <summary>
        /// A static variable to track the number of declared integer variables.
        /// </summary>
        private static int variablenum = 0;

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
        /// Initializes a new instance of the <see cref="AppInt"/> class.
        /// </summary>
        public AppInt()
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
        /// Validates that an integer variable name is provided and checks restrictions.
        /// Also handles optional initialization values (e.g., "radius" or "width = 2*radius").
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
                    throw new CommandException("Int command requires at least one parameter: the variable name.");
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
                    // Join remaining parameters as the initial value expression (supports expressions like "2*radius")
                    _initialValue = string.Join(" ", parameters.Skip(1));
                }
                else
                {
                    _initialValue = "0";
                }
            }
            else
            {
                // Variable name was already set via SetVariableName (this is an assignment)
                // All parameters should be part of the value expression
                // NOTE: This case is for when we have a variable assignment like "varname = value"
                // where varname is passed as the command type and Set() extracted the value portion
                if (parameters != null && parameters.Length > 0)
                {
                    _initialValue = string.Join(" ", parameters);
                }
                else
                {
                    _initialValue = "0";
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
        /// <param name="expression">The expression to evaluate (e.g., "2*radius", "10 + x", "height - 5").</param>
        /// <returns>The integer result of the expression.</returns>
        /// <exception cref="CommandException">Thrown when the expression cannot be evaluated.</exception>
        private int EvaluateArithmeticExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                return 0;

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
                        string varValue = _program.GetVarValue(varName);
                        if (!string.IsNullOrEmpty(varValue) && int.TryParse(varValue, out int varIntValue))
                        {
                            evaluableExpression = evaluableExpression.Replace(varName, varIntValue.ToString());
                        }
                    }
                }
                
                // Now evaluate the expression with variable values replaced
                var result = dataTable.Compute(evaluableExpression, null);
                
                if (result != null && int.TryParse(result.ToString(), out int intResult))
                {
                    return intResult;
                }
            }
            catch (Exception ex)
            {
                throw new CommandException($"Cannot evaluate expression '{expression}': {ex.Message}");
            }

            throw new CommandException($"Cannot evaluate expression '{expression}' as an integer.");
        }

        /// <summary>
        /// Restricts the number of integer variables to be no more than 100.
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
        /// Compiles the Int command. No compilation is needed for variable declaration.
        /// </summary>
        public void Compile()
        {
            // Nothing to compile for a simple variable declaration
        }

        /// <summary>
        /// Executes the Int command by registering the variable in the stored program or updating it if it already exists.
        /// If an initial value was provided, it will be evaluated and assigned.
        /// This supports both declarations (int radius) and assignments (radius = 50).
        /// </summary>
        public void Execute()
        {
            if (_program == null)
                return;

            // Evaluate the value to be assigned
            int valueToAssign = 0;
            if (!string.IsNullOrEmpty(_initialValue) && _initialValue != "0")
            {
                // Try to parse as a literal integer first
                if (int.TryParse(_initialValue, out int literalValue))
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
                    _program.UpdateVariable(_variableName, valueToAssign);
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
                eval.Value = valueToAssign;
                _program.AddVariable(eval);
                variablenum++;
            }
        }

        /// <summary>
        /// Sets up the Int command with the program context and parameters.
        /// Handles both simple declarations (int radius) and initializations (int radius = 50).
        /// Also handles assignments (width = 2*radius where width is the command name).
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
                
                // Case 1: Variable name was already set via SetVariableName (this is an assignment like "varname = value")
                if (!string.IsNullOrEmpty(_variableName))
                {
                    // Parameters after = are the value expression
                    List<string> valueParams = new List<string>();
                    for (int i = equalsIndex + 1; i < rawParams.Length; i++)
                    {
                        valueParams.Add(rawParams[i]);
                    }
                    CheckParameters(valueParams.ToArray());
                }
                // Case 2: This is a declaration with initialization (int x = 0)
                else if (equalsIndex > 0)
                {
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
        }
    }
}
