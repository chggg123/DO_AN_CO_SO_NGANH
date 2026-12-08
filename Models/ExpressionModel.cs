using System.Collections.Generic;
using DACSN_Stack.Services;

namespace DACSN_Stack.Models
{
    public abstract class ExpressionModel
    {
        public abstract bool IsValid();
    }
    // Dữ liệu giao diện gửi lên máy chủ
    public class ExpressionRequest : ExpressionModel
    {
        private string _expression = "";
        public string Expression
        {
            get => _expression;
            set => _expression = value ?? "";
        }

        public override bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Expression);
        }
    }
    // Lưu thông tin từng bước mô phỏng
    public class SimulationStep : ExpressionModel
    {
        private int _stepNumber;
        private string _phase = "";
        private string _description = "";
        private List<string> _stack = new();
        private List<string> _output = new();
        public int StepNumber
        {
            get => _stepNumber;
            set => _stepNumber = value;
        }
        public string Phase
        {
            get => _phase;
            set => _phase = value ?? "";
        }
        public string Description
        {
            get => _description;
            set => _description = value ?? "";
        }
        public List<string> Stack
        {
            get => _stack;
            set => _stack = value ?? new List<string>();
        }
        public List<string> Output
        {
            get => _output;
            set => _output = value ?? new List<string>();
        }
        public override bool IsValid()
        {
            return StepNumber > 0
                && !string.IsNullOrWhiteSpace(Phase)
                && !string.IsNullOrWhiteSpace(Description);
        }
    }

    // Dữ liệu máy chủ trả về giao diện
    public class CalculationResponse : ExpressionModel
    {
        private string _originalExpression = "";
        private string _postfix = "";
        private double _result;
        private TreeNode _tree;
        private List<SimulationStep> _steps = new();
        public string OriginalExpression
        {
            get => _originalExpression;
            set => _originalExpression = value ?? "";
        }
        public string Postfix
        {
            get => _postfix;
            set => _postfix = value ?? "";
        }
        public double Result
        {
            get => _result;
            set => _result = value;
        }
        public TreeNode Tree
        {
            get => _tree;
            set => _tree = value;
        }
        public List<SimulationStep> Steps
        {
            get => _steps;
            set => _steps = value ?? new List<SimulationStep>();
        }
        public override bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(OriginalExpression)
                && !string.IsNullOrWhiteSpace(Postfix)
                && Tree != null;
        }
    }
}
