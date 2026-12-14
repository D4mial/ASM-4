namespace ASM4._2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            lblKetQua = new ToolStripStatusLabel();
            timerToMau = new System.Windows.Forms.Timer(components);
            mnuFile = new ToolStripMenuItem();
            mnuNew = new ToolStripMenuItem();
            sepFile = new ToolStripSeparator();
            mnuOpen = new ToolStripMenuItem();
            mnuCompile = new ToolStripMenuItem();
            mnuSave = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            mnuBuild = new ToolStripMenuItem();
            mnuRun = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            btnNew = new ToolStripButton();
            btnOpen = new ToolStripButton();
            sepRun = new ToolStripSeparator();
            btnRun = new ToolStripButton();
            txtCode = new RichTextBox();
            pnlLines = new Panel();
            statusStrip1 = new StatusStrip();
            SuspendLayout();
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuFile, mnuBuild });
            mnuFile.Name = "mnuFile";
            mnuFile.Text = "File";
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuNew, sepFile, mnuOpen, mnuSave, mnuExit });
            mnuNew.Name = "mnuNew";
            mnuNew.Image = (Image?)resources.GetObject("mnuNew.Image");
            mnuNew.Text = "Tạo mới";
            mnuNew.ShortcutKeys = Keys.Control | Keys.N;
            mnuNew.Click += New_Click;
            mnuOpen.Name = "mnuOpen";
            mnuOpen.Image = (Image?)resources.GetObject("mnuOpen.Image");
            mnuOpen.Text = "Mở File";
            mnuOpen.ShortcutKeys = Keys.Control | Keys.O;
            mnuOpen.Click += Open_Click;
            mnuSave.Name = "mnuSave";
            mnuSave.Image = (Image?)resources.GetObject("mnuSave.Image");
            mnuSave.Text = "Lưu File";
            mnuSave.ShortcutKeys = Keys.Control | Keys.S;
            mnuSave.Click += Save_Click;
            mnuExit.Name = "mnuExit";
            mnuExit.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuExit.Text = "Thoát";
            mnuExit.Click += Exit_Click;
            mnuBuild.Name = "mnuBuild";
            mnuBuild.Text = "Biên dịch và thực thi";
            mnuBuild.DropDownItems.AddRange(new ToolStripItem[] { mnuCompile, mnuRun });
            mnuCompile.Name = "mnuCompile";
            mnuCompile.Image = (Image?)resources.GetObject("mnuCompile.Image");
            mnuCompile.Text = "Biên dịch";
            mnuCompile.ShortcutKeys = Keys.F6;
            mnuCompile.Click += Compile_Click;
            sepFile.Name = "sepFile";
            mnuRun.Name = "mnuRun";
            mnuRun.Image = (Image?)resources.GetObject("mnuRun.Image");
            mnuRun.Text = "Thực thi";
            mnuRun.ShortcutKeys = Keys.F5;
            mnuRun.Click += Run_Click;
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnNew, btnOpen, sepRun, btnRun });
            btnNew.Name = "btnNew";
            btnNew.Image = (Image?)resources.GetObject("btnNew.Image");
            btnNew.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnNew.Text = "Mới";
            btnNew.Click += New_Click;
            btnOpen.Name = "btnOpen";
            btnOpen.Image = (Image?)resources.GetObject("btnOpen.Image");
            btnOpen.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnOpen.Text = "Mở";
            btnOpen.Click += Open_Click;
            sepRun.Name = "sepRun";
            btnRun.Name = "btnRun";
            btnRun.Image = (Image?)resources.GetObject("btnRun.Image");
            btnRun.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            btnRun.Text = "Thực Thi";
            btnRun.Click += Run_Click;
            txtCode.Name = "txtCode";
            txtCode.Dock = DockStyle.Fill;
            txtCode.Font = new Font("Cascadia Mono", 14F);
            txtCode.AcceptsTab = true;
            txtCode.WordWrap = true;
            txtCode.TextChanged += txtCode_TextChanged;
            txtCode.VScroll += txtCode_Scrolled;
            txtCode.Resize += txtCode_Scrolled;
            pnlLines.Name = "pnlLines";
            pnlLines.Dock = DockStyle.Left;
            pnlLines.Width = 50;
            pnlLines.BackColor = Color.Gainsboro;
            pnlLines.Paint += pnlLines_Paint;
            statusStrip1.Name = "statusStrip1";
            statusStrip1.AutoSize = false;
            statusStrip1.Height = 24;
            statusStrip1.SizingGrip = true;
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblKetQua });
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Text = "Ready";
            lblKetQua.ForeColor = Color.Green;
            lblKetQua.AutoSize = false;
            lblKetQua.Size = new Size(820, 20);
            lblKetQua.TextAlign = ContentAlignment.TopLeft;
            timerToMau.Interval = 300;
            timerToMau.Tick += timerToMau_Tick;
            Controls.Add(txtCode);
            Controls.Add(pnlLines);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 600);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài tập LT Windows";
            FormClosing += Form1_FormClosing;
            Resize += Form1_Resize;
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip1;
        private ToolStripStatusLabel lblKetQua;
        private System.Windows.Forms.Timer timerToMau;
        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mnuNew;
        private ToolStripSeparator sepFile;
        private ToolStripMenuItem mnuOpen;
        private ToolStripMenuItem mnuCompile;
        private ToolStripMenuItem mnuSave;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuBuild;
        private ToolStripMenuItem mnuRun;
        private ToolStrip toolStrip1;
        private ToolStripButton btnNew;
        private ToolStripButton btnOpen;
        private ToolStripSeparator sepRun;
        private ToolStripButton btnRun;
        private RichTextBox txtCode;
        private Panel pnlLines;
        private StatusStrip statusStrip1;
    }
}
