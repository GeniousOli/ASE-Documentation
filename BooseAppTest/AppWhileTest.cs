using Microsoft.VisualStudio.TestTools.UnitTesting;
using Booseapp;
using BOOSE;

namespace BooseappTests
{
    [TestClass]
    public class AppWhileTests
    {
        private StoredProgram program;
        private TestCanvas canvas;

        [TestInitialize]
        public void Setup()
        {
            canvas = new TestCanvas();
            program = new StoredProgram(canvas);
            AppReal.ResetVariableCount();
            AppInt.ResetVariableCount();
        }

        // -----------------------------
        // SUCCESS CASES
        // -----------------------------

        [TestMethod]
        public void While_WithLiteralTrueCondition_IsStoredCorrectly()
        {
            var whileCmd = new AppWhile();
            whileCmd.Set(program, "5 > 2");

            Assert.AreEqual("5 > 2", whileCmd.GetCondition());
        }

        [TestMethod]
        public void While_WithLiteralFalseCondition_IsStoredCorrectly()
        {
            var whileCmd = new AppWhile();
            whileCmd.Set(program, "2 > 5");

            Assert.AreEqual("2 > 5", whileCmd.GetCondition());
        }

        [TestMethod]
        public void While_WithIntegerVariableCondition_EvaluatesCorrectly()
        {
            var intCmd = new AppInt();
            intCmd.Set(program, "x = 10");
            intCmd.Execute();

            var whileCmd = new AppWhile();
            whileCmd.Set(program, "x > 5");

            // No exception means condition was evaluated successfully
            whileCmd.Execute();
        }

        [TestMethod]
        public void While_WithRealVariableCondition_EvaluatesCorrectly()
        {
            var realCmd = new AppReal();
            realCmd.Set(program, "r = 2.5");
            realCmd.Execute();

            var whileCmd = new AppWhile();
            whileCmd.Set(program, "r <= 3.0");

            // Should evaluate without throwing
            whileCmd.Execute();
        }

        [TestMethod]
        public void While_WithExpressionOnBothSides_EvaluatesCorrectly()
        {
            var intCmd = new AppInt();
            intCmd.Set(program, "x = 4");
            intCmd.Execute();

            var whileCmd = new AppWhile();
            whileCmd.Set(program, "x * 2 == 8");

            whileCmd.Execute();
        }

        // -----------------------------
        // ERROR HANDLING
        // -----------------------------

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void While_MissingCondition_ThrowsException()
        {
            var whileCmd = new AppWhile();
            whileCmd.Set(program, "");
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void While_InvalidCondition_ThrowsException()
        {
            var whileCmd = new AppWhile();
            whileCmd.Set(program, "x ??? 5");
            whileCmd.Execute();
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void While_UnknownVariable_ThrowsException()
        {
            var whileCmd = new AppWhile();
            whileCmd.Set(program, "unknownVar > 5");
            whileCmd.Execute();
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void While_MissingComparisonOperator_ThrowsException()
        {
            var whileCmd = new AppWhile();
            whileCmd.Set(program, "x 5");
            whileCmd.Execute();
        }
    }
}
