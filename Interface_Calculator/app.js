// Lấy các thành phần giao diện
const oNhap = document.getElementById("expression");
const nutTinh = document.getElementById("calculateBtn");
const cay = document.getElementById("treeContainer");
let lichSuNhap = [];
let lichSuTinh = JSON.parse(localStorage.getItem("lichSuTinh") || "[]");
let ketQuaCuoi = 0;
let cacBuoc = [];
// Lưu trạng thái trước khi nhập
function luuTrangThai() {
    lichSuNhap.push(oNhap.value);
}
// Xử lý các phím của máy tính
document.querySelectorAll(".key").forEach(function (nut) {
    nut.addEventListener("click", function () {
        const giaTri = nut.dataset.value;
        const hanhDong = nut.dataset.action;
        if (giaTri !== undefined) {
            luuTrangThai();
            oNhap.value += giaTri;
        }
        if (hanhDong === "AC") {
            luuTrangThai();
            oNhap.value = "";
            document.getElementById("screenResult").textContent = "0";
        }
        if (hanhDong === "DEL") {
            luuTrangThai();
            oNhap.value = oNhap.value.slice(0, -1);
        }
        if (hanhDong === "UNDO") {
            if (lichSuNhap.length > 0) {
                oNhap.value = lichSuNhap.pop();
            }
        }
        if (hanhDong === "ANS") {
            luuTrangThai();
            oNhap.value += String(ketQuaCuoi);
        }
        if (hanhDong === "CALCULATE") {
            tinhToan();
        }
        oNhap.focus();
    });
});
// Hỗ trợ phím Enter và phím xóa lùi
oNhap.addEventListener("keydown", function (e) {
    if (e.key === "Enter") tinhToan();
    if (e.key === "Backspace") luuTrangThai();
});
// Gửi yêu cầu đến máy chủ C#
async function tinhToan() {
    const bieuThuc = oNhap.value.trim();
    if (!bieuThuc) return;
    nutTinh.disabled = true;
    try {
        const phanHoi = await fetch("/api/calculator/calculate", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                expression: bieuThuc
            })
        });
        const duLieu = await phanHoi.json();
        if (!phanHoi.ok) {
            throw new Error(dichThongBao(duLieu.message || duLieu.error || "Biểu thức không hợp lệ!"));
        }
        // Hiển thị kết quả
        document.getElementById("infixResult").textContent =
            duLieu.originalExpression || bieuThuc;
        document.getElementById("postfixResult").textContent =
            duLieu.postfix;
        document.getElementById("finalResult").textContent =
            duLieu.result;
        document.getElementById("screenResult").textContent =
            duLieu.result;
        ketQuaCuoi = duLieu.result;
        // Hiển thị cây nhị phân
        cay.innerHTML = "";
        if (duLieu.tree) {
            cay.appendChild(taoCay(duLieu.tree));
        } else {
            cay.textContent = "Máy chủ chưa trả về cây biểu thức.";
        }
        // Mô phỏng hai giai đoạn ngay trên giao diện
        cacBuoc = (duLieu.steps || []).filter(function (buoc) {
            return buoc.phase === "Chuyen doi" ||
                buoc.phase === "Chuyển đổi";
        }).concat(taoBuocTinhToan(duLieu.postfix));
        hienThiBuoc();
        // Lưu lịch sử
        lichSuTinh.unshift({
            bieuThuc: bieuThuc,
            hauTo: duLieu.postfix,
            ketQua: duLieu.result
        });
        lichSuTinh = lichSuTinh.slice(0, 20);
        localStorage.setItem("lichSuTinh", JSON.stringify(lichSuTinh));
        hienThiLichSu();
    } catch (error) {
        document.getElementById("screenResult").textContent = "Lỗi";
        alert(dichThongBao(error.message));
    } finally {
        nutTinh.disabled = false;
    }
}
// Tạo cây nhị phân bằng đệ quy
function taoCay(node) {
    const khung = document.createElement("div");
    khung.className = "tree-node";
    const giaTri = document.createElement("div");
    giaTri.className = "node-value";
    giaTri.textContent = node.value;
    if (node.isLeaf) {
        giaTri.classList.add("leaf");
    }
    khung.appendChild(giaTri);
    const cacNutCon = [];
    if (node.left) cacNutCon.push(node.left);
    if (node.right) cacNutCon.push(node.right);
    if (cacNutCon.length > 0) {
        const nhomCon = document.createElement("div");
        nhomCon.className = "tree-children";
        cacNutCon.forEach(function (nutCon) {
            nhomCon.appendChild(taoCay(nutCon));
        });
        khung.appendChild(nhomCon);
    }

    return khung;
}
// Tính biểu thức hậu tố và lưu trạng thái ngăn xếp từng bước
function taoBuocTinhToan(hauTo) {
    const nganXep = [];

    return hauTo.split(/\s+/).map(function (token) {
        let moTa;
        let ketQua;

        if (!Number.isNaN(Number(token))) {
            ketQua = Number(token);
            nganXep.push(ketQua);
            moTa = "Đưa " + token + " vào ngăn xếp";
        } else {
            const phai = nganXep.pop();
            if (token === "u-" || token === "u+") {
                ketQua = token === "u-" ? -phai : phai;
                moTa = token + " " + phai + " = " + ketQua;
            } else {
                const trai = nganXep.pop();
                switch (token) {
                    case "+": ketQua = trai + phai; break;
                    case "-": ketQua = trai - phai; break;
                    case "*": ketQua = trai * phai; break;
                    case "/": ketQua = trai / phai; break;
                    case "^": ketQua = Math.pow(trai, phai); break;
                    default: throw new Error("Toán tử không hợp lệ: " + token);
                }
                moTa = trai + " " + token + " " + phai + " = " + ketQua;
            }
            nganXep.push(ketQua);
        }
        return {
            phase: "Tính toán",
            description: moTa,
            stack: nganXep.map(String),
            output: ketQua === undefined ? [] : [String(ketQua)]
        };
    });
}
// Đưa mỗi bước thuật toán vào một dòng của bảng mô phỏng
function hienThiBuoc() {
    hienThiBang("conversionStepBody", cacBuoc.filter(function (buoc) {
        return buoc.phase !== "Tính toán";
    }));
    hienThiBang("calculationStepBody", cacBuoc.filter(function (buoc) {
        return buoc.phase === "Tính toán";
    }));
}
function hienThiBang(id, cacBuocBang) {
    const thanBang = document.getElementById(id);
    thanBang.innerHTML = "";
    if (cacBuocBang.length === 0) {
        const oTrong = thanBang.insertRow().insertCell();
        oTrong.colSpan = 5;
        oTrong.textContent = "Chưa có dữ liệu mô phỏng.";
        return;
    }
    cacBuocBang.forEach(function (buoc, index) {
        const dong = thanBang.insertRow();
        const giaTri = [
            index + 1,
            buoc.phase,
            hienThiMoTa(buoc.description || ""),
            hienThiMang(buoc.stack),
            hienThiMang(buoc.output)
        ];

        giaTri.forEach(function (noiDung) {
            dong.insertCell().textContent = noiDung;
        });
    });
}
// Hiển thị mô tả có dấu khi máy chủ cũ trả về nội dung không dấu
function hienThiMoTa(moTa) {
    return moTa
        .replace("Xu ly tu to:", "Xử lý từ tố:")
        .replace(
            "Hoan thanh chuyen doi trung to sang hau to",
            "Hoàn thành chuyển đổi trung tố sang hậu tố"
        );
}
// Chuyển thông báo từ phiên bản máy chủ cũ sang tiếng Việt có dấu
function dichThongBao(thongBao) {
    const banDich = {
        "Vui long nhap bieu thuc!": "Vui lòng nhập biểu thức!",
        "So khong hop le!": "Số không hợp lệ!",
        "Bieu thuc khong hop le!": "Biểu thức không hợp lệ!",
        "Ngoac khong hop le!": "Ngoặc không hợp lệ!",
        "Node khong hop le!": "Nút không hợp lệ!",
        "Khong the chia cho 0!": "Không thể chia cho 0!",
        "Toan tu khong hop le!": "Toán tử không hợp lệ!",
        "Khong the tao cay bieu thuc!": "Không thể tạo cây biểu thức!",
        "Stack dang rong!": "Ngăn xếp đang rỗng!"
    };

    if (banDich[thongBao]) return banDich[thongBao];
    return thongBao.replace("Ky tu khong hop le:", "Ký tự không hợp lệ:");
}

// Phân biệt ngăn xếp rỗng với dữ liệu không áp dụng ở bước đệ quy
function hienThiMang(mang) {
    if (mang === null || mang === undefined) return "Không áp dụng";

    if (Array.isArray(mang)) {
        return mang.length ? mang.join(", ") : "Trống";
    }

    return String(mang);
}

// Hiển thị lịch sử tính toán
function hienThiLichSu() {
    const danhSach = document.getElementById("historyList");
    danhSach.innerHTML = "";

    if (lichSuTinh.length === 0) {
        danhSach.innerHTML = '<p class="empty">Chưa có lịch sử tính toán.</p>';
        return;
    }

    lichSuTinh.forEach(function (item) {
        const dong = document.createElement("div");
        dong.className = "history-item";

        const bieuThuc = document.createElement("p");
        bieuThuc.textContent = item.bieuThuc;

        const ketQua = document.createElement("strong");
        ketQua.textContent = "= " + item.ketQua;

        dong.appendChild(bieuThuc);
        dong.appendChild(ketQua);

        dong.onclick = function () {
            oNhap.value = item.bieuThuc;
            oNhap.focus();
        };

        danhSach.appendChild(dong);
    });
}

// Xóa lịch sử
document.getElementById("clearHistory").onclick = function () {
    if (confirm("Bạn có muốn xóa toàn bộ lịch sử?")) {
        lichSuTinh = [];
        localStorage.removeItem("lichSuTinh");
        hienThiLichSu();
    }
};

// Tải lịch sử khi mở trang
hienThiLichSu();
