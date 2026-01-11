using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Booseapp
{
    /// <summary>
    /// Manages the execution state for conditional blocks (if/else/endif).
    /// Tracks whether we're inside an if block, what the condition result was, and whether we should skip execution.
    /// </summary>
    public static class ExecutionStateManager
    {
        /// <summary>
        /// Stack of conditional execution contexts. Each entry represents a nested if/else block.
        /// </summary>
        private static Stack<ConditionalContext> _contextStack = new Stack<ConditionalContext>();

        /// <summary>
        /// Represents a single if/else/endif conditional block context.
        /// </summary>
        public class ConditionalContext
        {
            /// <summary>
            /// Whether the if condition evaluated to true.
            /// </summary>
            public bool ConditionResult { get; set; }

            /// <summary>
            /// Whether we are currently in the else block.
            /// </summary>
            public bool InElseBlock { get; set; }

            /// <summary>
            /// Whether we should skip execution in the current block.
            /// </summary>
            public bool ShouldSkip { get; set; }
        }

        /// <summary>
        /// Pushes a new conditional context when an if statement is encountered.
        /// </summary>
        /// <param name="conditionResult">Whether the if condition evaluated to true.</param>
        public static void PushContext(bool conditionResult)
        {
            var context = new ConditionalContext
            {
                ConditionResult = conditionResult,
                InElseBlock = false,
                ShouldSkip = !conditionResult  // Skip if-block if condition is false
            };
            _contextStack.Push(context);
        }

        /// <summary>
        /// Handles the else keyword by updating the current context.
        /// Switches execution mode: skip else block if if-block was executed (condition true).
        /// </summary>
        public static void HandleElse()
        {
            if (_contextStack.Count > 0)
            {
                var context = _contextStack.Peek();
                context.InElseBlock = true;
                // After else, skip if the condition was true (because if block already executed)
                context.ShouldSkip = context.ConditionResult;
            }
        }

        /// <summary>
        /// Pops the conditional context when endif is encountered.
        /// </summary>
        public static void PopContext()
        {
            if (_contextStack.Count > 0)
            {
                _contextStack.Pop();
            }
        }

        /// <summary>
        /// Checks whether commands should be skipped based on current conditional state.
        /// </summary>
        /// <returns>True if commands should be skipped, false if they should execute.</returns>
        public static bool ShouldSkipExecution()
        {
            if (_contextStack.Count == 0)
                return false; // Not in a conditional block

            return _contextStack.Peek().ShouldSkip;
        }

        /// <summary>
        /// Resets the execution state (useful for testing or restarting programs).
        /// </summary>
        public static void Reset()
        {
            _contextStack.Clear();
        }

        /// <summary>
        /// Gets the current nesting depth of conditional blocks.
        /// </summary>
        /// <returns>The number of nested if blocks.</returns>
        public static int GetDepth()
        {
            return _contextStack.Count;
        }
    }
}




