using LifeCoachAI.Core;
using LifeCoachAI.Services;
using DevExpress.XtraEditors;

namespace LifeCoachAI.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");

        try
        {
            DatabaseStartup.Initialize();

            IAuthService auth = new AuthService();
            IHealthQueryService queries = new HealthQueryService();
            IGoalService goals = new GoalService();
            IProfileService profile = new ProfileService();
            ICoachContextBuilder contextBuilder = new CoachContextBuilder();
            IAICoachService coach = CoachServiceFactory.Create(
                Environment.GetEnvironmentVariable("LIFECOACH_AI_PROVIDER"), contextBuilder);
            var repositories = new HealthRepositories(
                new HealthRepository<NutritionRecord>(),
                new HealthRepository<WaterRecord>(),
                new HealthRepository<WeightRecord>(),
                new HealthRepository<SleepRecord>(),
                new HealthRepository<ExerciseRecord>());

            using var login = new LoginForm(auth);

            if (login.ShowDialog() == DialogResult.OK
                && login.CurrentUser != null)
            {
                Application.Run(
                    new DashboardForm(login.CurrentUser, queries, goals, profile, coach, repositories));
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Sistem Hatasi");
        }
    }
}

