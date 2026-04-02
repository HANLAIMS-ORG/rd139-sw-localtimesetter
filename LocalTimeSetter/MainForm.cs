using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LocalTimeSetter
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadCurrentTimeToInputs();
            UpdateCurrentTimeLabel();
            clockTimer.Start();
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            UpdateCurrentTimeLabel();
        }

        private void btnLoadCurrent_Click(object sender, EventArgs e)
        {
            LoadCurrentTimeToInputs();
            lblStatusValue.Text = "Current time loaded.";
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            try
            {
                // 사용자가 입력한 년/월/일/시/분/초를 DateTime으로 조합
                DateTime targetLocalTime = BuildTargetLocalTime();

                // 실제 로컬 시간 변경 수행
                bool success = SetSystemLocalTime(targetLocalTime, out string message);

                lblStatusValue.Text = message;

                if (success)
                {
                    // 적용 후 현재 표시값 갱신
                    UpdateCurrentTimeLabel();
                    LoadCurrentTimeToInputs();

                    MessageBox.Show(
                        "Local time has been updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        message,
                        "Time Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (ArgumentOutOfRangeException)
            {
                lblStatusValue.Text = "Invalid date or time.";
                MessageBox.Show(
                    "The entered date/time is invalid.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                lblStatusValue.Text = "Unexpected error.";
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private DateTime BuildTargetLocalTime()
        {
            int year = (int)nudYear.Value;
            int month = (int)nudMonth.Value;
            int day = (int)nudDay.Value;
            int hour = (int)nudHour.Value;
            int minute = (int)nudMinute.Value;
            int second = (int)nudSecond.Value;

            // 잘못된 날짜(예: 2월 31일)면 여기서 예외 발생
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Local);
        }

        private void LoadCurrentTimeToInputs()
        {
            DateTime now = DateTime.Now;

            nudYear.Value = now.Year;
            nudMonth.Value = now.Month;
            nudDay.Value = now.Day;
            nudHour.Value = now.Hour;
            nudMinute.Value = now.Minute;
            nudSecond.Value = now.Second;
        }

        private void UpdateCurrentTimeLabel()
        {
            lblCurrentTimeValue.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private bool SetSystemLocalTime(DateTime targetLocalTime, out string message)
        {
            // Windows / Linux(Mono) 분기
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return SetSystemLocalTimeWindows(targetLocalTime, out message);
            }

            return SetSystemLocalTimeLinux(targetLocalTime, out message);
        }

        private bool SetSystemLocalTimeWindows(DateTime targetLocalTime, out string message)
        {
            SYSTEMTIME systemTime = new SYSTEMTIME
            {
                Year = (short)targetLocalTime.Year,
                Month = (short)targetLocalTime.Month,
                Day = (short)targetLocalTime.Day,
                Hour = (short)targetLocalTime.Hour,
                Minute = (short)targetLocalTime.Minute,
                Second = (short)targetLocalTime.Second,
                Milliseconds = 0
            };

            bool result = SetLocalTime(ref systemTime);

            if (!result)
            {
                int errorCode = Marshal.GetLastWin32Error();
                message = "Failed to set local time on Windows. Please run as administrator. Win32Error=" + errorCode;
                return false;
            }

            message = "Local time updated successfully.";
            return true;
        }

        private bool SetSystemLocalTimeLinux(DateTime targetLocalTime, out string message)
        {
            // Linux에서 GUI 앱 내부에서 sudo 비밀번호를 대화형으로 처리하지 않음
            // 따라서 아래 명령이 성공하려면:
            // 1) 앱 자체를 root로 실행하거나
            // 2) sudoers에 NOPASSWD 설정이 필요함

            string formatted = targetLocalTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            // 1순위: timedatectl 사용
            // - 먼저 NTP를 끄고
            // - 시간을 설정하고
            // - 가능하면 RTC에 반영
            string timedatectlCommand =
                "timedatectl set-ntp false && " +
                "timedatectl set-time \"" + formatted + "\" && " +
                "(hwclock --systohc || true)";

            int exitCode1 = RunBashCommand(timedatectlCommand, out string output1, out string error1);

            if (exitCode1 == 0)
            {
                message = "Local time updated successfully.";
                return true;
            }

            // 2순위: date -s 사용
            string dateCommand =
                "date -s \"" + formatted + "\" && " +
                "(hwclock --systohc || true)";

            int exitCode2 = RunBashCommand(dateCommand, out string output2, out string error2);

            if (exitCode2 == 0)
            {
                message = "Local time updated successfully.";
                return true;
            }

            // 실패 원인 안내
            message =
                "Failed to set local time on Linux. " +
                "Run this application as root or allow the required commands via sudoers. " +
                Environment.NewLine +
                "timedatectl error: " + SafeTrim(error1) +
                Environment.NewLine +
                "date error: " + SafeTrim(error2);

            return false;
        }

        private int RunBashCommand(string command, out string standardOutput, out string standardError)
        {
            using (Process process = new Process())
            {
                process.StartInfo.FileName = "/bin/bash";
                process.StartInfo.Arguments = "-c \"" + EscapeForBashArgument(command) + "\"";
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;

                process.Start();

                standardOutput = process.StandardOutput.ReadToEnd();
                standardError = process.StandardError.ReadToEnd();

                process.WaitForExit();
                return process.ExitCode;
            }
        }

        private string EscapeForBashArgument(string value)
        {
            // bash -c " ... " 내부에 들어갈 큰따옴표 이스케이프
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private string SafeTrim(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "(no error text)" : value.Trim();
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetLocalTime(ref SYSTEMTIME systemTime);

        [StructLayout(LayoutKind.Sequential)]
        private struct SYSTEMTIME
        {
            public short Year;
            public short Month;
            public short DayOfWeek;
            public short Day;
            public short Hour;
            public short Minute;
            public short Second;
            public short Milliseconds;
        }
    }
}