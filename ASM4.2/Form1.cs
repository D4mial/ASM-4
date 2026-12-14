using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace ASM4._2
{
    public partial class Form1 : Form
    {
        private string filePath = "";
        private bool daSua, dangToMau, dangChay;
        private string noiDungStatus = "Ready";
        private Color mauStatus = Color.Green;
        private string duLieuNhap = "";

        public Form1()
        {
            InitializeComponent();
        }

        // ===================== File =====================
        private void New_Click(object? sender, EventArgs e)
        {
            if (!ChoPhepBoNoiDung()) return;
            txtCode.Clear();
            filePath = "";
            daSua = false;
            HienThi("Ready", Color.Green);
            txtCode.Focus();
        }

        private void Open_Click(object? sender, EventArgs e)
        {
            if (!ChoPhepBoNoiDung()) return;
            using OpenFileDialog dlg = new() { Filter = "CPP Files (*.cpp)|*.cpp" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                txtCode.Text = File.ReadAllText(dlg.FileName);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show("Không mở được file: " + ex.Message);
                return;
            }
            filePath = dlg.FileName;
            daSua = false;
            HienThi("Ready", Color.Green);
        }

        private void Save_Click(object? sender, EventArgs e) => LuuFile();
        private void Exit_Click(object? sender, EventArgs e) => Close();
        private void Form1_FormClosing(object? sender, FormClosingEventArgs e) => e.Cancel = !ChoPhepBoNoiDung();

        // Chưa có tên thì mở hộp thoại, có rồi thì ghi đè (giống Dev-C)
        private bool LuuFile()
        {
            string duongDan = filePath;
            if (duongDan == "")
            {
                using SaveFileDialog dlg = new() { Filter = "CPP Files (*.cpp)|*.cpp", DefaultExt = "cpp" };
                if (dlg.ShowDialog() != DialogResult.OK) return false;
                duongDan = dlg.FileName;
            }
            try
            {
                File.WriteAllText(duongDan, txtCode.Text.ReplaceLineEndings(), new UTF8Encoding(false));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show("Không lưu được file: " + ex.Message);
                return false;
            }
            filePath = duongDan;
            daSua = false;
            return true;
        }

        private bool ChoPhepBoNoiDung()
        {
            if (!daSua || (filePath == "" && txtCode.TextLength == 0)) return true;
            var chon = MessageBox.Show("Lưu thay đổi?", "Xác nhận", MessageBoxButtons.YesNoCancel);
            return chon == DialogResult.No || (chon == DialogResult.Yes && LuuFile());
        }

        // ===================== Biên dịch và thực thi =====================
        private async void Compile_Click(object? sender, EventArgs e) => await BienDichAsync(false);
        private async void Run_Click(object? sender, EventArgs e) => await BienDichAsync(true);

        private async Task BienDichAsync(bool thucThi)
        {
            if (dangChay || !LuuFile()) return;
            dangChay = true;
            HienThi("Đang biên dịch...", Color.Black);
            try
            {
                string exe = Path.ChangeExtension(filePath, ".exe");
                var dich = await ChayAsync("gcc", 60, filePath, "-o", exe, "-lstdc++", "-lm");
                if (dich.MaThoat != 0)
                {
                    HienThi("Kết quả lỗi biên dịch\n" + dich.Loi, Color.Red);
                }
                else if (!thucThi)
                {
                    HienThi("Compilation succeeded.", Color.Green);
                }
                else
                {
                    // Code có lệnh nhập thì hỏi dữ liệu trước khi chạy
                    if (Regex.IsMatch(txtCode.Text, @"\b(scanf|scanf_s|gets|fgets|getchar|getline|cin)\b"))
                    {
                        using var form = new FormNhapDuLieu(duLieuNhap);
                        if (form.ShowDialog(this) != DialogResult.OK)
                        {
                            HienThi("Đã hủy thực thi.", Color.Black);
                            return;
                        }
                        duLieuNhap = form.DuLieu;
                    }

                    var chay = await ChayAsync(exe, 10);
                    string ketQua = chay.Ra + chay.Loi;
                    HienThi(ketQua == "" ? "Kết quả thực thi." : ketQua, Color.Green);
                }
            }
            catch (Win32Exception ex)
            {
                HienThi("Kiểm tra gcc.exe đã cài và có trong PATH: " + ex.Message, Color.Red);
            }
            catch (TimeoutException ex)
            {
                HienThi(ex.Message, Color.Red);
            }
            finally
            {
                dangChay = false;
            }
        }

        // ===================== StatusStrip =====================
        private void HienThi(string noiDung, Color mau)
        {
            noiDungStatus = noiDung;
            mauStatus = mau;
            int rong = Math.Max(40, (statusStrip1.Width - 30) / 7);
            var dong = noiDung.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n')
                .SelectMany(d => d.Length == 0 ? new[] { "" } : d.Chunk(rong).Select(c => new string(c)))
                .ToList();
            if (dong.Count > 14) dong = dong.Take(14).Append("...").ToList();

            lblKetQua.ForeColor = mau;
            lblKetQua.Text = string.Join(Environment.NewLine, dong);
            int cao = Math.Max(24, TextRenderer.MeasureText(lblKetQua.Text, lblKetQua.Font).Height + 8);
            statusStrip1.Height = cao;
            lblKetQua.Size = new Size(Math.Max(100, statusStrip1.Width - 25), cao - 4);
        }

        private void Form1_Resize(object? sender, EventArgs e)
        {
            HienThi(noiDungStatus, mauStatus);
            pnlLines.Invalidate();
        }

        private async Task<(int MaThoat, string Ra, string Loi)> ChayAsync(string lenh, int giay, params string[] thamSo)
        {
            var info = new ProcessStartInfo(lenh)
            {
                UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = Path.GetDirectoryName(filePath)
            };
            foreach (string t in thamSo) info.ArgumentList.Add(t);

            using Process p = Process.Start(info)!;
            Task<string> ra = p.StandardOutput.ReadToEndAsync();
            Task<string> loi = p.StandardError.ReadToEndAsync();
            try
            {
                if (thamSo.Length == 0) // chỉ gửi cho chương trình C, không gửi cho gcc
                    await p.StandardInput.WriteLineAsync(duLieuNhap);
                p.StandardInput.Close();
            }
            catch (IOException) { } // chương trình kết thúc trước khi đọc
            using var hetGio = new CancellationTokenSource(TimeSpan.FromSeconds(giay));
            try
            {
                await p.WaitForExitAsync(hetGio.Token);
            }
            catch (OperationCanceledException)
            {
                p.Kill(true);
                throw new TimeoutException($"Chạy quá {giay} giây nên đã dừng (có thể lặp vô hạn).");
            }
            return (p.ExitCode, await ra, await loi);
        }

        private void txtCode_TextChanged(object? sender, EventArgs e)
        {
            if (dangToMau) return;
            daSua = true;
            pnlLines.Invalidate();
            timerToMau.Stop();
            timerToMau.Start();
        }

        private void txtCode_Scrolled(object? sender, EventArgs e) => pnlLines.Invalidate();

        // ===================== Tô màu cú pháp =====================
        private static readonly Regex CuPhap = new(
            @"(?<chuThich>//[^\n]*|/\*[\s\S]*?(\*/|$))|(?<chuoi>""(\\.|[^""\\\n])*""|'(\\.|[^'\\\n])*')" +
            @"|(?<tuKhoa>\b(include|define|main|int|char|float|double|void|long|short|unsigned|signed|const|static|struct|enum|typedef|if|else|for|while|do|switch|case|default|break|continue|return|sizeof|bool|true|false|class|public|private|using|namespace)\b)");

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref Point lParam);

        private void timerToMau_Tick(object? sender, EventArgs e)
        {
            timerToMau.Stop();
            const int WM_SETREDRAW = 0x0B, EM_GETSCROLLPOS = 0x4DD, EM_SETSCROLLPOS = 0x4DE;
            Point cuon = Point.Empty, khong = Point.Empty;
            int dau = txtCode.SelectionStart, dai = txtCode.SelectionLength;

            dangToMau = true;
            SendMessage(txtCode.Handle, EM_GETSCROLLPOS, IntPtr.Zero, ref cuon);
            SendMessage(txtCode.Handle, WM_SETREDRAW, IntPtr.Zero, ref khong);
            txtCode.SelectAll();
            txtCode.SelectionColor = Color.Black;
            foreach (Match m in CuPhap.Matches(txtCode.Text))
            {
                txtCode.Select(m.Index, m.Length);
                txtCode.SelectionColor = m.Groups["chuThich"].Success ? Color.Green
                    : m.Groups["chuoi"].Success ? Color.Brown : Color.Blue;
            }
            txtCode.Select(dau, dai);
            SendMessage(txtCode.Handle, EM_SETSCROLLPOS, IntPtr.Zero, ref cuon);
            SendMessage(txtCode.Handle, WM_SETREDRAW, (IntPtr)1, ref khong);
            txtCode.Invalidate();
            dangToMau = false;
        }

        // Số dòng (tính cả dòng tự xuống hàng, giống hình trong slide)
        private void pnlLines_Paint(object? sender, PaintEventArgs e)
        {
            int dau = txtCode.GetLineFromCharIndex(txtCode.GetCharIndexFromPosition(new Point(0, 0)));
            int cuoi = txtCode.GetLineFromCharIndex(txtCode.TextLength);
            for (int i = dau; i <= cuoi; i++)
            {
                int viTri = txtCode.GetFirstCharIndexFromLine(i);
                if (viTri < 0) break;
                int y = txtCode.GetPositionFromCharIndex(viTri).Y + txtCode.Top - pnlLines.Top;
                if (y > pnlLines.Height) break;
                TextRenderer.DrawText(e.Graphics, (i + 1).ToString(), txtCode.Font, new Point(4, y), Color.Black);
            }
        }
    }
}
