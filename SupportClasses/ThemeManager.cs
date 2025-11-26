public static class ThemeManager
{
    private static Random rnd = new Random();

    public static (Color Back, Color Fore) CurrentTheme { get; private set; } = (Color.WhiteSmoke, Color.Black);

    private static List<(Color Back, Color Fore)> ThemeColors = new List<(Color, Color)>
    {
        (Color.WhiteSmoke, Color.Black),
        (Color.LightBlue, Color.DarkBlue),
        (Color.LightGreen, Color.DarkGreen),
        (Color.LightCoral, Color.DarkRed),
        (Color.LightGoldenrodYellow, Color.Brown)
    };

    public static void SelectRandomTheme()
    {
        int index = rnd.Next(ThemeColors.Count);
        CurrentTheme = ThemeColors[index];
    }

    public static void ApplyTheme(Control parent)
    {
        var (back, fore) = CurrentTheme;
        parent.BackColor = back;
        parent.ForeColor = fore;

        foreach (Control c in parent.Controls)
        {
            ApplyTheme(c);

            if (c is DataGridView dgv)
            {
                dgv.BackgroundColor = back;
                dgv.DefaultCellStyle.BackColor = back;
                dgv.DefaultCellStyle.ForeColor = fore;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = back;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = fore;
            }
        }
    }
}
