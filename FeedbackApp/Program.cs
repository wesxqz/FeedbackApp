using FeedbackApp.Forms;

namespace FeedbackApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new HomeForm());
    }
}
