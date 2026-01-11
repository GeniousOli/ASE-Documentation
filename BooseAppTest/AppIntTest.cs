using Microsoft.VisualStudio.TestTools.UnitTesting;
using Booseapp;
using BOOSE;

namespace BooseappTests
{
    [TestClass]
    public class AppIntTests
    {
        private StoredProgram program;
        private TestCanvas canvas;

        [TestInitialize]
        public void Setup()
        {
            canvas = new TestCanvas();
            program = new StoredProgram(canvas);
            AppInt.ResetVariableCount();
        }

        // -----------------------------
        // SUCCESS CASES
        // -----------------------------

        [TestMethod]
        public void Int_DeclarationWithoutValue_CreatesVariableWithZero()
        {
            var intCmd = new AppInt();
            intCmd.Set(program, "radius");
            intCmd.Execute();

            Assert.IsTrue(program.VariableExists("radius"));
            Assert.AreEqual("0", program.GetVarValue("radius"));
        }

        [TestMethod]
        public void Int_DeclarationWithLiteralValue_SetsValue()
        {
            var intCmd = new AppInt();
            intCmd.Set(program, "width = 50");
            intCmd.Execute();

            Assert.IsTrue(program.VariableExists("width"));
            Assert.AreEqual("50", program.GetVarValue("width"));
        }

        [TestMethod]
        public void Int_DeclarationWithExpression_EvaluatesCorrectly()
        {
            var r = new AppInt();
            r.Set(program, "r = 10");
            r.Execute();

            var w = new AppInt();
            w.Set(program, "w = 2 * r");
            w.Execute();

            Assert.IsTrue(program.VariableExists("w"));
            Assert.AreEqual("20", program.GetVarValue("w"));
        }

        [TestMethod]
        public void Int_AssignmentToExistingVariable_UpdatesValue()
        {
            var x = new AppInt();
            x.Set(program, "x = 5");
            x.Execute();

            var assign = new AppInt();
            assign.SetVariableName("x");
            assign.Set(program, "= 15");
            assign.Execute();

            Assert.AreEqual("15", program.GetVarValue("x"));
        }

        // -----------------------------
        // ERROR HANDLING
        // -----------------------------

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Int_MissingVariableName_ThrowsException()
        {
            var intCmd = new AppInt();
            intCmd.Set(program, "");
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Int_RedeclareExistingVariable_ThrowsException()
        {
            var first = new AppInt();
            first.Set(program, "x");
            first.Execute();

            var second = new AppInt();
            second.Set(program, "x");
            second.Execute();
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Int_AssignToUnknownVariable_ThrowsException()
        {
            var assign = new AppInt();
            assign.SetVariableName("unknown");
            assign.Set(program, "= 10");
            assign.Execute();
        }

        [TestMethod]
        [ExpectedException(typeof(RestrictionException))]
        public void Int_MoreThan100Variables_ThrowsRestrictionException()
        {
            for (int i = 0; i < 100; i++)
            {
                var cmd = new AppInt();
                cmd.Set(program, $"v{i}");
                cmd.Execute();
            }

            var overflow = new AppInt();
            overflow.Set(program, "tooMany");
            overflow.Execute();
        }
    }
}
