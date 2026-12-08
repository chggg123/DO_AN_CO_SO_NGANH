
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using DACSN_Stack.Models;
using DACSN_Stack.Services;

namespace DACSN_Stack.Controllers
{
    [ApiController]

    // Địa chỉ API: /api/calculator
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        // API tiếp nhận biểu thức và thực hiện tính toán
        [HttpPost("calculate")]
        public IActionResult Calculate(
            [FromBody] ExpressionRequest request)
        {
            try
            {
                // Kiểm tra dữ liệu đầu vào
                if (request == null ||
                    string.IsNullOrWhiteSpace(request.Expression))
                {
                    return BadRequest(new
                    {
                        message = "Vui lòng nhập biểu thức!"
                    });
                }

                // Danh sách lưu các bước mô phỏng
                List<SimulationStep> cacBuoc =
                    new List<SimulationStep>();

                // Bước 1: Chuyển trung tố sang hậu tố
                ExpressionConverter converter =
                    new ExpressionConverter();

                string hauTo = converter.ConvertToPostfix(
                    request.Expression,
                    cacBuoc
                );

                // Bước 2: Xây dựng cây nhị phân
                ExpressionTree expressionTree =
                    new ExpressionTree();

                TreeNode cay = expressionTree.BuildTree(hauTo);

                // Bước 3: Tính giá trị bằng đệ quy
                RecursiveCalculator calculator =
                    new RecursiveCalculator();

                double ketQua = calculator.Calculate(
                    cay,
                    cacBuoc
                );

                // Bước 4: Trả kết quả về giao diện
                CalculationResponse response =
                    new CalculationResponse
                    {
                        OriginalExpression = request.Expression,
                        Postfix = hauTo,
                        Result = ketQua,
                        Tree = cay,
                        Steps = cacBuoc
                    };

                return Ok(response);
            }
            catch (Exception ex)
            {
                // Trả thông báo nếu biểu thức có lỗi
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
