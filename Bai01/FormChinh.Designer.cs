#nullable disable
namespace Bai01
{
    partial class FormChinh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStripChinh = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuMoSinhVien = new ToolStripMenuItem();
            mnuMoKhoaHoc = new ToolStripMenuItem();
            sepHeThong = new ToolStripSeparator();
            mnuThoat = new ToolStripMenuItem();
            mnuCuaSo = new ToolStripMenuItem();
            mnuSapXepTang = new ToolStripMenuItem();
            mnuSapXepNgang = new ToolStripMenuItem();
            mnuSapXepDoc = new ToolStripMenuItem();
            sepCuaSo = new ToolStripSeparator();
            mnuDongTatCa = new ToolStripMenuItem();
            menuStripChinh.SuspendLayout();
            SuspendLayout();
            //
            // menuStripChinh
            //
            menuStripChinh.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuCuaSo });
            menuStripChinh.Location = new Point(0, 0);
            menuStripChinh.MdiWindowListItem = mnuCuaSo;
            menuStripChinh.Name = "menuStripChinh";
            menuStripChinh.Size = new Size(1000, 24);
            menuStripChinh.TabIndex = 0;
            //
            // mnuHeThong
            //
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuMoSinhVien, mnuMoKhoaHoc, sepHeThong, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Text = "Hệ thống";
            //
            // mnuMoSinhVien
            //
            mnuMoSinhVien.Name = "mnuMoSinhVien";
            mnuMoSinhVien.Text = "Quản lý Sinh viên";
            mnuMoSinhVien.Click += mnuMoSinhVien_Click;
            //
            // mnuMoKhoaHoc
            //
            mnuMoKhoaHoc.Name = "mnuMoKhoaHoc";
            mnuMoKhoaHoc.Text = "Quản lý Khóa học";
            mnuMoKhoaHoc.Click += mnuMoKhoaHoc_Click;
            //
            // sepHeThong
            //
            sepHeThong.Name = "sepHeThong";
            //
            // mnuThoat
            //
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            //
            // mnuCuaSo
            //
            mnuCuaSo.DropDownItems.AddRange(new ToolStripItem[] { mnuSapXepTang, mnuSapXepNgang, mnuSapXepDoc, sepCuaSo, mnuDongTatCa });
            mnuCuaSo.Name = "mnuCuaSo";
            mnuCuaSo.Text = "Cửa sổ";
            //
            // mnuSapXepTang
            //
            mnuSapXepTang.Name = "mnuSapXepTang";
            mnuSapXepTang.Text = "Sắp xếp tầng";
            mnuSapXepTang.Click += mnuSapXepTang_Click;
            //
            // mnuSapXepNgang
            //
            mnuSapXepNgang.Name = "mnuSapXepNgang";
            mnuSapXepNgang.Text = "Sắp xếp ngang";
            mnuSapXepNgang.Click += mnuSapXepNgang_Click;
            //
            // mnuSapXepDoc
            //
            mnuSapXepDoc.Name = "mnuSapXepDoc";
            mnuSapXepDoc.Text = "Sắp xếp dọc";
            mnuSapXepDoc.Click += mnuSapXepDoc_Click;
            //
            // sepCuaSo
            //
            sepCuaSo.Name = "sepCuaSo";
            //
            // mnuDongTatCa
            //
            mnuDongTatCa.Name = "mnuDongTatCa";
            mnuDongTatCa.Text = "Đóng tất cả";
            mnuDongTatCa.Click += mnuDongTatCa_Click;
            //
            // FormChinh
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(menuStripChinh);
            IsMdiContainer = true;
            MainMenuStrip = menuStripChinh;
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý — HUTECH";
            WindowState = FormWindowState.Maximized;
            menuStripChinh.ResumeLayout(false);
            menuStripChinh.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStripChinh;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuMoSinhVien;
        private ToolStripMenuItem mnuMoKhoaHoc;
        private ToolStripSeparator sepHeThong;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuCuaSo;
        private ToolStripMenuItem mnuSapXepTang;
        private ToolStripMenuItem mnuSapXepNgang;
        private ToolStripMenuItem mnuSapXepDoc;
        private ToolStripSeparator sepCuaSo;
        private ToolStripMenuItem mnuDongTatCa;
    }
}
