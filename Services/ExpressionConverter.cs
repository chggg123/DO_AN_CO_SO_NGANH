using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DACSN_Stack.Models;
namespace DACSN_Stack.Services
{
    public class ExpressionConverter
    {
        private enum TokenType
        {
            Number,
            LeftParenthesis,
            RightParenthesis,
            Operator
        }

        // Gói giá trị và loại từ tố để bộ chuyển đổi nhận diện số, ngoặc,
        // toán tử trực tiếp thay vì phải phân tích lại chuỗi.
        private readonly struct ExpressionToken
        {
            public string Value { get; }
            public TokenType Type { get; }
            public ExpressionToken(string value, TokenType type)
            {
                Value = value;
                Type = type;
            }
        }

        // Kiểm tra một ký tự có phải toán tử hay không
        private bool LaToanTu(char kyTu)
        {
            return kyTu == '+' || kyTu == '-' ||
                   kyTu == '*' || kyTu == '/' ||
                   kyTu == '^';
        }

        // Xác định độ ưu tiên của toán tử
        private int DoUuTien(string toanTu)
        {
            switch (toanTu)
            {
                case "+":
                case "-":
                    return 1;
                case "*":
                case "/":
                    return 2;
                case "u+":
                case "u-":
                    return 3;
                case "^":
                    return 4;
                default:
                    return 0;
            }
        }
        // Kiểm tra toán tử có tính kết hợp phải hay không
        private bool KetHopPhai(string toanTu)
        {
            return toanTu == "^" ||
                   toanTu == "u+" ||
                   toanTu == "u-";
        }
        // Tách biểu thức thành các từ tố
        private List<ExpressionToken> TachTuTo(string bieuThuc)
        {
            List<ExpressionToken> ketQua = new List<ExpressionToken>();
            int i = 0;
            string truocDo = "";
            while (i < bieuThuc.Length)
            {
                char kyTu = bieuThuc[i];
                // Bỏ qua khoảng trắng
                if (char.IsWhiteSpace(kyTu))
                {
                    i++;
                    continue;
                }
                // Đọc số nguyên hoặc số thập phân
                if (char.IsDigit(kyTu) || kyTu == '.')
                {
                    int batDau = i;
                    bool coDauCham = false;
                    while (i < bieuThuc.Length &&
                          (char.IsDigit(bieuThuc[i]) ||
                           bieuThuc[i] == '.'))
                    {
                        if (bieuThuc[i] == '.')
                        {
                            if (coDauCham)
                                throw new Exception("Số không hợp lệ!");
                            coDauCham = true;
                        }
                        i++;
                    }
                    string so = bieuThuc.Substring(
                        batDau, i - batDau
                    );
                    if (!double.TryParse(
                        so,
                        NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture,
                        out _))
                    {
                        throw new Exception("Số không hợp lệ!");
                    }
                    ketQua.Add(new ExpressionToken(so, TokenType.Number));
                    truocDo = "so";
                    continue;
                }
                // Xử lý dấu ngoặc mở
                if (kyTu == '(')
                {
                    ketQua.Add(new ExpressionToken(
                        "(", TokenType.LeftParenthesis
                    ));
                    truocDo = "(";
                    i++;
                    continue;
                }
                // Xử lý dấu ngoặc đóng
                if (kyTu == ')')
                {
                    ketQua.Add(new ExpressionToken(
                        ")", TokenType.RightParenthesis
                    ));
                    truocDo = ")";
                    i++;
                    continue;
                }
                // Xử lý các toán tử
                if (LaToanTu(kyTu))
                {
                    string toanTu = kyTu.ToString();
                    // Nhận diện dấu âm và dấu dương một ngôi
                    if ((kyTu == '-' || kyTu == '+') &&
                        (truocDo == "" ||
                         truocDo == "(" ||
                         LaToanTuTruoc(truocDo)))
                    {
                        toanTu = kyTu == '-' ? "u-" : "u+";
                    }
                    else if (truocDo == "" ||
                             truocDo == "(" ||
                             LaToanTuTruoc(truocDo))
                    {
                        throw new Exception("Biểu thức không hợp lệ!");
                    }
                    ketQua.Add(new ExpressionToken(
                        toanTu, TokenType.Operator
                    ));
                    truocDo = toanTu;
                    i++;
                    continue;
                }
                throw new Exception(
                    "Ký tự không hợp lệ: " + kyTu
                );
            }
            if (ketQua.Count == 0)
                throw new Exception("Vui lòng nhập biểu thức!");
            return ketQua;
        }
        // Kiểm tra từ tố trước đó có phải toán tử hay không
        private bool LaToanTuTruoc(string token)
        {
            return token == "+" || token == "-" ||
                   token == "*" || token == "/" ||
                   token == "^" || token == "u+" ||
                   token == "u-";
        }
        // Chuyển biểu thức trung tố sang hậu tố
        public string ConvertToPostfix(
            string bieuThuc,
            List<SimulationStep> cacBuoc)
        {
            List<ExpressionToken> danhSachTuTo = TachTuTo(bieuThuc);
            Stack<string> nganXep = new Stack<string>();
            List<string> dauRa = new List<string>();
            int dem = 1;
            foreach (ExpressionToken token in danhSachTuTo)
            {
                string tuTo = token.Value;
                // Nếu là số thì đưa thẳng vào đầu ra
                if (token.Type == TokenType.Number)
                {
                    dauRa.Add(tuTo);
                }
                // Nếu là dấu ngoặc mở thì đưa vào ngăn xếp
                else if (token.Type == TokenType.LeftParenthesis)
                {
                    nganXep.Push(tuTo);
                }
                // Nếu là dấu ngoặc đóng thì lấy toán tử ra
                else if (token.Type == TokenType.RightParenthesis)
                {
                    while (!nganXep.IsEmpty() &&
                           nganXep.Peek() != "(")
                    {
                        dauRa.Add(nganXep.Pop());
                    }
                    if (nganXep.IsEmpty())
                        throw new Exception("Ngoặc không hợp lệ!");
                    nganXep.Pop();
                }
                // Nếu là toán tử thì so sánh độ ưu tiên
                else
                {
                    while (!nganXep.IsEmpty() &&
                           nganXep.Peek() != "(" &&
                           (
                               DoUuTien(nganXep.Peek()) >
                               DoUuTien(tuTo)
                               ||
                               (
                                   DoUuTien(nganXep.Peek()) ==
                                   DoUuTien(tuTo)
                                   &&
                                   !KetHopPhai(tuTo)
                               )
                           ))
                    {
                        dauRa.Add(nganXep.Pop());
                    }
                    nganXep.Push(tuTo);
                }
                // Lưu trạng thái để mô phỏng từng bước
                cacBuoc.Add(new SimulationStep
                {
                    StepNumber = dem++,
                    Phase = "Chuyển đổi",
                    Description = "Xử lý từ tố: " + tuTo,
                    Stack = nganXep.ToList(),
                    Output = dauRa.ToList()
                });
            }
            // Đưa các toán tử còn lại ra đầu ra
            while (!nganXep.IsEmpty())
            {
                if (nganXep.Peek() == "(")
                    throw new Exception("Ngoặc không hợp lệ!");
                dauRa.Add(nganXep.Pop());
            }
            // Kiểm tra biểu thức hậu tố có thể tính được hay không
            KiemTraHauTo(dauRa);
            cacBuoc.Add(new SimulationStep
            {
                StepNumber = dem,
                Phase = "Chuyển đổi",
                Description = "Hoàn thành chuyển đổi trung tố sang hậu tố",
                Stack = new List<string>(),
                Output = dauRa.ToList()
            });
            return string.Join(" ", dauRa);
        }
        // Kiểm tra số lượng toán hạng và toán tử trong hậu tố
        private void KiemTraHauTo(List<string> hauTo)
        {
            Stack<int> nganXep = new Stack<int>();
            foreach (string token in hauTo)
            {
                if (double.TryParse(
                    token,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out _))
                {
                    nganXep.Push(1);
                }
                else if (token == "u+" || token == "u-")
                {
                    if (nganXep.Count() < 1)
                        throw new Exception("Biểu thức không hợp lệ!");
                }
                else
                {
                    if (nganXep.Count() < 2)
                        throw new Exception("Biểu thức không hợp lệ!");
                    nganXep.Pop();
                    nganXep.Pop();
                    nganXep.Push(1);
                }
            }
            if (nganXep.Count() != 1)
                throw new Exception("Biểu thức không hợp lệ!");
        }
    }
}
