using Microsoft.VisualStudio.TestTools.UnitTesting;
using Booseapp;
using BOOSE;

namespace BooseappTests
{
    [TestClass]
    public class AppRealTests
    {
        private StoredProgram program;
        private TestCanvas canvas;

        [TestInitialize]
        public void Setup()
        {
            canvas = new TestCanvas();
            program = new StoredProgram(canvas);
            AppReal.ResetVariableCount();
        }

        // -----------------------------
        // SUCCESS CASES
        // -----------------------------

        [TestMethod]
        public void Real_DeclarationWithoutValue_CreatesVariableWithZero()
        {
            var realCmd = new AppReal();
            realCmd.Set(program, "radius");
            realCmd.Execute();

            Assert.IsTrue(program.VariableExists("radius"));
            Assert.AreEqual("0", program.EvaluateExpression("radius"));
        }

        [TestMethod]
        public void Real_DeclarationWithLiteralValue_SetsValue()
        {
            var realCmd = new AppReal();
            realCmd.Set(program, "width = 12.5");
            realCmd.Execute();

            Assert.IsTrue(program.VariableExists("width"));
            Assert.AreEqual("12.5", program.EvaluateExpression("width"));
        }

        [TestMethod]
        public void Real_DeclarationWithExpression_EvaluatesCorrectly()
        {
            var r = new AppReal();
            r.Set(program, "r = 10.5");
            r.Execute();

            var w = new AppReal();
            w.Set(program, "w = 2 * r");
            w.Execute();

            Assert.IsTrue(program.VariableExists("w"));
            Assert.AreEqual("21", program.EvaluateExpression("w"));
        }

        [TestMethod]
        public void Real_AssignmentToExistingVariable_UpdatesValue()
        {
            var realCmd = new AppReal();
            realCmd.Set(program, "x = 5.5");
            realCmd.Execute();

            var assign = new AppReal();
            assign.SetVariableName("x");
            assign.Set(program, "= 7.25");
            assign.Execute();

            Assert.AreEqual("7.25", program.EvaluateExpression("x"));
        }

        // -----------------------------
        // ERROR HANDLING
        // -----------------------------

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Real_MissingVariableName_ThrowsException()
        {
            var realCmd = new AppReal();
            realCmd.Set(program, "");
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Real_RedeclareExistingVariable_ThrowsException()
        {
            var first = new AppReal();
            first.Set(program, "x");
            first.Execute();

            var second = new AppReal();
            second.Set(program, "x");
            second.Execute();
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Real_AssignToUnknownVariable_ThrowsException()
        {
            var assign = new AppReal();
            assign.SetVariableName("unknown");
            assign.Set(program, "= 10.5");
            assign.Execute();
        }

        [TestMethod]
        [ExpectedException(typeof(RestrictionException))]
        public void Real_MoreThan100Variables_ThrowsRestrictionException()
        {
            for (int i = 0; i < 100; i++)
            {
                var cmd = new AppReal();
                cmd.Set(program, $"v{i}");
                cmd.Execute();
            }

            var overflow = new AppReal();
            overflow.Set(program, "tooMany");
            overflow.Execute();
        }
    }
}
