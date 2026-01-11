using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Booseapp
{
    /// <summary>
    /// Extended StoredProgram that integrates with ExecutionStateManager for proper if/else/endif handling.
    /// This class wraps the execution of commands to respect conditional execution flow.
    /// </summary>
    public class AppStoredProgram : StoredProgram
    {
        /// <summary>
        /// Initializes a new instance of the AppStoredProgram class.
        /// </summary>
        /// <param name="canvas">The canvas instance for drawing operations.</param>
        public AppStoredProgram(ICanvas canvas) : base(canvas)
        {
        }

        /// <summary>
        /// Runs the program, executing commands in sequence while respecting conditional execution state.
        /// Commands are skipped if they are within a conditional block that should not execute.
        /// </summary>
        public override void Run()
        {
            // Reset execution state before running
            ExecutionStateManager.Reset();

            try
            {
                // Get the commands list using reflection
                var commandsField = typeof(StoredProgram).GetField("commands", 
                    BindingFlags.NonPublic | BindingFlags.Instance);
                
                if (commandsField != null)
                {
                    object commandsObj = commandsField.GetValue(this);
                    if (commandsObj is List<ICommand> commandsList)
                    {
                        ExecuteCommandsWithConditionals(commandsList);
                        return;
                    }
                }
                
                // Fallback to base implementation
                base.Run();
            }
            finally
            {
                // Always clean up execution state
                ExecutionStateManager.Reset();
            }
        }

        /// <summary>
        /// Executes commands while respecting conditional execution state.
        /// </summary>
        /// <param name="commands">The commands to execute.</param>
        private void ExecuteCommandsWithConditionals(List<ICommand> commands)
        {
            foreach (var command in commands)
            {
                try
                {
                    // Check if this command should be skipped based on conditional execution state
                    // Special commands (if, else, endif) always execute to manage the state
                    if (IsControlFlowCommand(command))
                    {
                        // Control flow commands always execute
                        command.Execute();
                    }
                    else if (ExecutionStateManager.ShouldSkipExecution())
                    {
                        // Skip this command - we're in a false conditional block
                        continue;
                    }
                    else
                    {
                        // Execute the command normally
                        command.Execute();
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        /// <summary>
        /// Determines if a command is a control flow command (if, else, endif).
        /// These commands should always execute to properly manage execution state.
        /// </summary>
        /// <param name="command">The command to check.</param>
        /// <returns>True if the command is a control flow command, false otherwise.</returns>
        private bool IsControlFlowCommand(ICommand command)
        {
            return command is AppIf || command is AppElse || command is AppEndIF;
        }
    }
}




