
using System.Threading.Tasks;
using System.Windows.Forms;
using System;

 using System;
     using System.Diagnostics;
    using System.Linq;
     using System.Runtime.InteropServices;
     using System.Threading.Tasks;
     using System.Windows.Forms;

namespace _2 // 這裡的 GuiApp 可能是您專案的名稱，請保持一致
{
        public partial class Form1 : Form
        
           
{
            // --- 引用 Windows 底層 API ---
   
            // 用於尋找指定類別名稱或視窗標題的視窗句柄
            [DllImport("user32.dll", SetLastError = true)]
            private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
   
            // 用於將指定視窗帶到前景
            [DllImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.Bool)]
            private static extern bool SetForegroundWindow(IntPtr hWnd);
   
            // 用於設定滑鼠游標的位置
            [DllImport("user32.dll")]
            private static extern bool SetCursorPos(int X, int Y);
   
            // 用於模擬滑鼠事件 (點擊、移動等)
            [DllImport("user32.dll")]
            private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);
   
            // 定義滑鼠事件的常數 (左鍵按下與放開)
            private const uint MOUSEEVENTF_LEFTDOWN = 0x02;
            private const uint MOUSEEVENTF_LEFTUP = 0x04;
   
            public Form1()
            {
                InitializeComponent();
                // 你可以設定按鈕的文字
                button1.Text = "切換到檔案總管並點擊 100 次";
                button1.AutoSize = true; // 讓按鈕大小自動符合文字
        }
  
            // 按鈕點擊後要執行的非同步事件
           
             private async void button1_Click(object sender, EventArgs e)
             {
                // 1. 尋找檔案總管視窗 (使用兩種方法)
                IntPtr explorerHandle = FindWindow("CabinetWClass", null); // 主要方法
    
                 // 如果用主要方法找不到，嘗試用備用方法 "ExploreWClass" 再次尋找
                 if (explorerHandle == IntPtr.Zero)
                 {
                     explorerHandle = FindWindow("ExploreWClass", null);
                }
   
                // 如果兩種方法都找不到，才顯示錯誤
                if (explorerHandle == IntPtr.Zero)
                {
                    MessageBox.Show("找不到檔案總管視窗。請確認您已經手動開啟了一個資料夾。", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. 將檔案總管視窗帶到前景，並檢查是否成功
                bool switchSuccess = SetForegroundWindow(explorerHandle);

                // 如果切換失敗
                if (!switchSuccess)
                 {
                     MessageBox.Show("無法切換視窗！這可能是權限問題。\n\n請嘗試用「以系統管理員身分執行」來啟動您的程式。", "切換失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                     return;
                 }

                // 等待 0.5 秒，確保系統有足夠時間完成視窗切換
                await Task.Delay(500);

                // 3. 計算螢幕正中央的座標
                int screenWidth = Screen.PrimaryScreen.Bounds.Width;
             int screenHeight = Screen.PrimaryScreen.Bounds.Height;
             int centerX = screenWidth / 2;
             int centerY = screenHeight / 2;

                // 4. 迴圈執行滑鼠點擊
                button1.Enabled = false; // 點擊期間禁用按鈕
             for (int i = 0; i < 100; i++)
                 {
                     // 將滑鼠移動到螢幕中心
                    SetCursorPos(centerX, centerY);
    
                     // 模擬滑鼠左鍵「按下」與「放開」
                    mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                     mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
    
                     // 每次點擊之間延遲 20 毫秒
                    await Task.Delay(20);
                 }

                button1.Enabled = true; // 恢復按鈕
             MessageBox.Show("已完成 100 次點擊！");
        }
        private void Form1_Load(object sender, EventArgs e)
            {
                // 這個方法會在表單載入時執行
// 目前這個功能用不到，所以您可以讓它保持空白
           }
    }
    }
