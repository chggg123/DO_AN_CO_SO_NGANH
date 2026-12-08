
using System.Collections.Generic;
using DACSN_Stack.Services;

namespace DACSN_Stack.Models
{
    // Dữ liệu giao diện gửi lên máy chủ
    public class ExpressionRequest
    {
        public string Expression { get; set; } = "";
    }
    // Lưu thông tin từng bước mô phỏng
    public class SimulationStep
    {
        public int StepNumber { get; set; }
        public string Phase { get; set; } = "";
        public string Description { get; set; } = "";
        public List<string> Stack { get; set; } = new();
        public List<string> Output { get; set; } = new();
    }
    // Dữ liệu máy chủ trả về giao diện
    public class CalculationResponse
    {
        public string OriginalExpression { get; set; } = "";
        public string Postfix { get; set; } = "";
        public double Result { get; set; }
        public TreeNode Tree { get; set; }
        public List<SimulationStep> Steps { get; set; } = new();
    }
}
