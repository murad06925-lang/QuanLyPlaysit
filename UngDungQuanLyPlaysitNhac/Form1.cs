using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace UngDungQuanLyPlaysitNhac
{
    public partial class Form1 : Form
    {
        private Node head = null;
        private Node tail = null;

        public Form1()
        {
            InitializeComponent();
        }

        // Thêm bài hát
        private void btnThem_Click(object sender, EventArgs e)
        {
            string ten = txtTBH.Text.Trim();
            string casi = txtTCS.Text.Trim();
            string tl = txtTL.Text.Trim();

            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(casi) || string.IsNullOrEmpty(tl))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên bài hát, Tên ca sĩ và Thời lượng!");
                return;
            }

            if (!TryParseTime(tl, out int totalSeconds))
            {
                MessageBox.Show("Thời lượng không hợp lệ! VD: 2:45 hoặc 165");
                return;
            }

            BaiHat bh = new BaiHat
            {
                TenBaiHat = ten,
                TenCaSi = casi,
                ThoiLuong = totalSeconds,
                DuongDan = ""
            };

            ThemBaiHat(bh);
            AddBaiHatToListView(bh);

            MessageBox.Show("Đã thêm bài hát: " + ten);

            txtTBH.Clear();
            txtTCS.Clear();
            txtTL.Clear();
        }

        private bool TryParseTime(string tl, out int totalSeconds)
        {
            totalSeconds = 0;
            try
            {
                if (tl.Contains(":"))
                {
                    string[] parts = tl.Split(':');
                    int m = int.Parse(parts[0]);
                    int s = int.Parse(parts[1]);
                    totalSeconds = m * 60 + s;
                }
                else
                {
                    totalSeconds = int.Parse(tl);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void ThemBaiHat(BaiHat bh)
        {
            Node newNode = new Node(bh);
            if (head == null)
                head = tail = newNode;
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
        }

        private void AddBaiHatToListView(BaiHat bh)
        {
            TimeSpan ts = TimeSpan.FromSeconds(bh.ThoiLuong);
            string thoiLuongHienThi = $"{ts.Minutes:D2}:{ts.Seconds:D2}";

            ListViewItem item = new ListViewItem(bh.TenBaiHat);
            item.SubItems.Add(bh.TenCaSi);
            item.SubItems.Add(thoiLuongHienThi);
            lvBaiHat.Items.Add(item);
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            HienThiLaiListView();
        }

        private void HienThiLaiListView()
        {
            lvBaiHat.Items.Clear();
            Node p = head;
            while (p != null)
            {
                AddBaiHatToListView(p.Data);
                p = p.Next;
            }

            if (head == null)
                MessageBox.Show("Danh sách rỗng!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvBaiHat.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn bài hát cần xóa!");
                return;
            }

            string tenCanXoa = lvBaiHat.SelectedItems[0].Text;
            Node p = head;
            while (p != null)
            {
                if (p.Data.TenBaiHat == tenCanXoa)
                {
                    if (p.Prev != null) p.Prev.Next = p.Next;
                    else head = p.Next;

                    if (p.Next != null) p.Next.Prev = p.Prev;
                    else tail = p.Prev;

                    MessageBox.Show("Đã xóa bài hát: " + tenCanXoa);
                    HienThiLaiListView();
                    return;
                }
                p = p.Next;
            }

            MessageBox.Show("Không tìm thấy bài hát để xóa!");
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTBH.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Nhập tên bài hát cần tìm vào ô Tên bài hát!");
                return;
            }

            lvBaiHat.Items.Clear();
            Node p = head;
            bool timThay = false;
            while (p != null)
            {
                if (p.Data.TenBaiHat.ToLower().Contains(tuKhoa))
                {
                    AddBaiHatToListView(p.Data);
                    timThay = true;
                }
                p = p.Next;
            }

            if (!timThay)
                MessageBox.Show("Không tìm thấy bài hát phù hợp!");
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (lvBaiHat.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn bài hát cần cập nhật!");
                return;
            }

            string tenCu = lvBaiHat.SelectedItems[0].Text;
            Node p = head;
            while (p != null)
            {
                if (p.Data.TenBaiHat == tenCu)
                {
                    p.Data.TenBaiHat = txtTBH.Text.Trim();
                    p.Data.TenCaSi = txtTCS.Text.Trim();

                    if (!TryParseTime(txtTL.Text.Trim(), out int totalSeconds))
                    {
                        MessageBox.Show("Thời lượng không hợp lệ!");
                        return;
                    }

                    p.Data.ThoiLuong = totalSeconds;
                    MessageBox.Show("Cập nhật thành công!");
                    HienThiLaiListView();
                    return;
                }
                p = p.Next;
            }

            MessageBox.Show("Không tìm thấy bài hát để cập nhật!");
        }

        private List<BaiHat> ChuyenDanhSachThanhList()
        {
            List<BaiHat> ds = new List<BaiHat>();
            Node p = head;
            while (p != null)
            {
                ds.Add(p.Data);
                p = p.Next;
            }
            return ds;
        }

        public bool LuuFile(string tenFile)
        {
            try
            {
                List<BaiHat> ds = ChuyenDanhSachThanhList();
                using (FileStream fs = new FileStream(tenFile, FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(fs, ds);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DocFile(string tenFile)
        {
            try
            {
                if (!File.Exists(tenFile)) return false;
                using (FileStream fs = new FileStream(tenFile, FileMode.Open))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    List<BaiHat> ds = (List<BaiHat>)bf.Deserialize(fs);
                    head = tail = null;
                    lvBaiHat.Items.Clear();
                    foreach (var bh in ds)
                        ThemBaiHat(bh);
                }
                HienThiLaiListView();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void btnDocFile_Click(object sender, EventArgs e)
        {
            if (DocFile("danhsach.dat"))
                MessageBox.Show("Đọc file thành công!");
            else
                MessageBox.Show("Đọc file thất bại!");
        }

        private void btnLuuFile_Click(object sender, EventArgs e)
        {
            if (LuuFile("danhsach.dat"))
                MessageBox.Show("Lưu file thành công");
            else
                MessageBox.Show("Lưu file thất bại");
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Hiển thị thông báo xác nhận trước khi thoát (tùy chọn)
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit(); // Đóng toàn bộ ứng dụng
            }
        }
        
    }
}

    [Serializable]
    public class BaiHat
    {
        public string Tenbaihat;
        public string Tencasi;
        public int thoiluong;
        public string DuongDan;

        public string TenBaiHat
        {
            get { return Tenbaihat; }
            set { Tenbaihat = value; }
        }

        public string TenCaSi
        {
            get { return Tencasi; }
            set { Tencasi = value; }
        }

        public int ThoiLuong
        {
            get { return thoiluong; }
            set { thoiluong = value; }
        }
    }

    public class Node
    {
        public BaiHat Data;
        public Node Prev;
        public Node Next;

        public Node(BaiHat bh)
        {
            Data = bh;
            Prev = null;
            Next = null;
        }
    }
