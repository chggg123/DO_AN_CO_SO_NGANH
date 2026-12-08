
using System;
using System.Collections.Generic;
using System.Globalization;
using DACSN_Stack.Models;

namespace DACSN_Stack.Services
{
    // Lớp đại diện cho một nút trong cây nhị phân
    public class TreeNode
    {
        // Giá trị của nút: số hoặc toán tử
        public string Value { get; set; }

        // Nút con bên trái
        public TreeNode Left { get; set; }

        // Nút con bên phải
        public TreeNode Right { get; set; }

        // Kiểm tra nút có phải là lá hay không
        public bool IsLeaf
        {
            get
            {
                return Left == null && Right == null;
            }
        }

        public TreeNode(string giaTri)
        {
            Value = giaTri;
        }
    }

    public class ExpressionTree
    {
        // Tạo cây nhị phân từ biểu thức hậu tố
        public TreeNode BuildTree(string hauTo)
        {
            Stack<TreeNode> nganXep = new Stack<TreeNode>();

            string[] cacTuTo = hauTo.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries
            );

            foreach (string tuTo in cacTuTo)
            {
                // Nếu là số thì tạo nút lá
                if (double.TryParse(
                    tuTo,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out _))
                {
                    nganXep.Push(new TreeNode(tuTo));
                }

                // Xử lý toán tử một ngôi
                else if (tuTo == "u-" || tuTo == "u+")
                {
                    if (nganXep.Count() < 1)
                        throw new Exception("Biểu thức không hợp lệ!");

                    TreeNode node = new TreeNode(tuTo);

                    // Toán hạng của toán tử một ngôi nằm ở nhánh phải
                    node.Right = nganXep.Pop();

                    nganXep.Push(node);
                }

                // Xử lý toán tử hai ngôi
                else
                {
                    if (nganXep.Count() < 2)
                        throw new Exception("Biểu thức không hợp lệ!");

                    TreeNode node = new TreeNode(tuTo);

                    // Lấy nhánh phải trước
                    node.Right = nganXep.Pop();

                    // Lấy nhánh trái sau
                    node.Left = nganXep.Pop();

                    // Đưa nút mới vào ngăn xếp
                    nganXep.Push(node);
                }
            }

            // Cây hợp lệ chỉ còn một nút gốc
            if (nganXep.Count() != 1)
                throw new Exception("Không thể tạo cây biểu thức!");

            return nganXep.Pop();
        }
    }
}
