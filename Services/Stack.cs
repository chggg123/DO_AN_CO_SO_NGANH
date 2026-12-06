
using System;
using System.Collections.Generic;

namespace DACSN_Stack.Services
{
    // Lớp ngăn xếp tự xây dựng theo nguyên tắc vào sau, ra trước
    public class Stack<T>
    {
        // Danh sách lưu trữ các phần tử
        private List<T> danhSach = new List<T>();

        // Kiểm tra ngăn xếp có rỗng hay không
        public bool IsEmpty()
        {
            return danhSach.Count == 0;
        }

        // Trả về số lượng phần tử trong ngăn xếp
        public int Count()
        {
            return danhSach.Count;
        }

        // Thêm phần tử vào đỉnh ngăn xếp
        public void Push(T giaTri)
        {
            danhSach.Add(giaTri);
        }

        // Lấy và xóa phần tử ở đỉnh ngăn xếp
        public T Pop()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException(
                    "Ngăn xếp đang rỗng!"
                );
            }

            int viTri = danhSach.Count - 1;

            T giaTri = danhSach[viTri];

            danhSach.RemoveAt(viTri);

            return giaTri;
        }

        // Xem phần tử trên cùng mà không xóa
        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException(
                    "Ngăn xếp đang rỗng!"
                );
            }

            return danhSach[danhSach.Count - 1];
        }

        // Trả về danh sách phần tử từ đáy đến đỉnh ngăn xếp
        public List<T> ToList()
        {
            return new List<T>(danhSach);
        }

        // Xóa toàn bộ phần tử
        public void Clear()
        {
            danhSach.Clear();
        }
    }
}
