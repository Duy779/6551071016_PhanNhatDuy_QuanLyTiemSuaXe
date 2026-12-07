using QuanLyTiemSuaXe.Forms;

namespace QuanLyTiemSuaXe;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
