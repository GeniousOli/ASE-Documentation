using BOOSE;
using System;
using System.Collections.Generic;

namespace Booseapp
{
    /// <summary>
    /// Implements support for boolean variables within the BOOSE environment.
    /// Allows declaration, assignment, and evaluation of boolean expressions.
    /// </summary>
    public class AppBoolean : Evaluation, ICommand
    {
        /// <summary>
        /// Stores all boolean variables by name.
        /// </summary>
        private static Dictionary<string, bool> _boolVars = new Dictionary<string, bool>();

        /// <summary>
        /// Reference to the stored program for expression evaluation.
        /// </summary>
        protected StoredProgram Program;

        private string _varName;
        private string _expression;

        /// <summary>
        /// Sets up the Boolean command with program context and parameters.
        /// </summary>
        public void Set(StoredProgram program, string Params)
        {
            Program = program ?? throw new ArgumentNullException(nameof(program));

            if (string.IsNullOrWhiteSpace(Params))
                throw new CommandException("Boolean declaration requires parameters.");

            var parts = Params.Split(new[] { '=' }, 2, StringSplitOptions.RemoveEmptyEntries);

            _varName = parts[0].Trim();

            if (string.IsNullOrEmpty(_varName))
                throw new CommandException("Boolean variable name is missing.");

            if (parts.Length > 1)
                _expression = parts[1].Trim();
        }

        /// <summary>
        /// Compiles the boolean command.
        /// </summary>
        public void Compile()
        {
            // No compile-time validation required
        }

        /// <summary>
        /// Executes the boolean declaration or assignment.
        /// </summary>
        public void Execute()
        {
            bool value = false;

            if (!string.IsNullOrEmpty(_expression))
            {
                value = EvaluateBooleanExpression(_expression);
            }

            _boolVars[_varName] = value;
            Program.AddVariable(this);
        }

        /// <summary>
        /// Evaluates a boolean expression.
        /// </summary>
        private bool EvaluateBooleanExpression(string expr)
        {
            expr = expr.Trim().ToLower();

            if (expr == "true")
                return true;

            if (expr == "false")
                return false;

            if (expr.Contains("&&"))
            {
                var parts = expr.Split(new[] { "&&" }, StringSplitOptions.None);
                return GetBoolValue(parts[0]) && GetBoolValue(parts[1]);
            }

            if (expr.Contains("||"))
            {
                var parts = expr.Split(new[] { "||" }, StringSplitOptions.None);
                return GetBoolValue(parts[0]) || GetBoolValue(parts[1]);
            }

            return GetBoolValue(expr);
        }

        /// <summary>
        /// Retrieves a boolean variable value.
        /// </summary>
        private bool GetBoolValue(string name)
        {
            name = name.Trim();

            if (_boolVars.ContainsKey(name))
                return _boolVars[name];

            throw new CommandException($"Boolean variable '{name}' not defined.");
        }

        /// <summary>
        /// Gets a boolean variable value by name.
        /// </summary>
        public static bool GetBoolean(string name)
        {
            if (_boolVars.ContainsKey(name))
                return _boolVars[name];

            throw new CommandException($"Boolean variable '{name}' not defined.");
        }

        /// <summary>
        /// Checks whether a boolean variable exists.
        /// </summary>
        public static bool Exists(string name)
        {
            return _boolVars.ContainsKey(name);
        }

        /// <summary>
        /// Checks the parameters for the boolean command.
        /// </summary>
        public void CheckParameters(string[] Parameters)
        {
            if (Parameters == null || Parameters.Length == 0 || string.IsNullOrWhiteSpace(Parameters[0]))
                throw new CommandException("Boolean variable name is required.");
        }
    }
}
