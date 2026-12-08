
using System;
using System.Collections.Generic;
using System.Globalization;
using DACSN_Stack.Models;

namespace DACSN_Stack.Services
{
    public class RecursiveCalculator
    {
        private int demBuoc = 1;

        // Tính giá trị cây nhị phân bằng đệ quy
        public double Calculate(
            TreeNode node,
            List<SimulationStep> cacBuoc)
        {
            // Kiểm tra nút có tồn tại hay không
            if (node == null)
                throw new Exception("Nút không hợp lệ!");

            // Nếu nút là số thì trả về giá trị
            if (node.IsLeaf)
            {
                double giaTri = double.Parse(
                    node.Value,
                    CultureInfo.InvariantCulture
                );

                cacBuoc.Add(new SimulationStep
                {
                    StepNumber = demBuoc++,
                    Phase = "Đệ quy",
                    Description = "Gặp nút lá: " +
                                  node.Value +
                                  " => Trả về " +
                                  giaTri
                });

                return giaTri;
            }

            // Xử lý toán tử một ngôi
            if (node.Value == "u-" || node.Value == "u+")
            {
                double giaTriPhai = Calculate(
                    node.Right,
                    cacBuoc
                );

                double ketQuaDon = node.Value == "u-"
                    ? -giaTriPhai
                    : giaTriPhai;

                cacBuoc.Add(new SimulationStep
                {
                    StepNumber = demBuoc++,
                    Phase = "Đệ quy",
                    Description = "Tính " + node.Value +
                                  ": " + ketQuaDon
                });

                return ketQuaDon;
            }

            // Gọi đệ quy để tính nhánh trái
            double giaTriTrai = Calculate(
                node.Left,
                cacBuoc
            );

            // Gọi đệ quy để tính nhánh phải
            double giaTriPhai2 = Calculate(
                node.Right,
                cacBuoc
            );

            double ketQua = 0;

            // Thực hiện phép tính tại nút hiện tại
            switch (node.Value)
            {
                case "+":
                    ketQua = giaTriTrai + giaTriPhai2;
                    break;

                case "-":
                    ketQua = giaTriTrai - giaTriPhai2;
                    break;

                case "*":
                    ketQua = giaTriTrai * giaTriPhai2;
                    break;

                case "/":

                    // Không cho phép chia cho 0
                    if (giaTriPhai2 == 0)
                        throw new DivideByZeroException(
                            "Không thể chia cho 0!"
                        );

                    ketQua = giaTriTrai / giaTriPhai2;
                    break;

                case "^":
                    ketQua = Math.Pow(
                        giaTriTrai,
                        giaTriPhai2
                    );
                    break;

                default:
                    throw new Exception("Toán tử không hợp lệ!");
            }

            // Ghi lại quá trình tính toán
            cacBuoc.Add(new SimulationStep
            {
                StepNumber = demBuoc++,
                Phase = "Đệ quy",
                Description =
                    giaTriTrai + " " +
                    node.Value + " " +
                    giaTriPhai2 + " = " +
                    ketQua
            });

            return ketQua;
        }
    }
}
