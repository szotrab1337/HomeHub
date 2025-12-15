using MudBlazor;

namespace HomeHub.Blazor.Theme
{
    public static class AppTheme
    {
        public static readonly PaletteLight LightPalette = new()
        {
            Black = "#110e2d",
            AppbarText = "#424242",
            AppbarBackground = "rgba(255,255,255,0.8)",
            DrawerBackground = "#ffffff",
            GrayLight = "#e8e8e8",
            GrayLighter = "#f9f9f9"
        };

        public static readonly PaletteDark DarkPalette = new()
        {
            Black = "#121312",
            White = "#ffffff",
            Primary = "#7e6fff",
            Secondary = "#8a8a8a",
            Tertiary = "#6b6b6b",
            Info = "#60a5fa",
            Success = "#22c55e",
            Warning = "#f59e0b",
            Error = "#ef4444",
            Dark = "#121312",
            Background = "#1d1e1d",
            BackgroundGray = "#171817",
            Surface = "#252525",
            DrawerBackground = "#252525",
            AppbarBackground = "rgba(37,37,37,0.9)",
            TextPrimary = "#f5f5f5",
            TextSecondary = "#b8b8b8",
            TextDisabled = "#6b6b6b",
            AppbarText = "#b8b8b8",
            DrawerText = "#b8b8b8",
            DrawerIcon = "#8a8a8a",
            ActionDefault = "#8a8a8a",
            ActionDisabled = "#4a4a4a",
            ActionDisabledBackground = "#2d2d2d",
            LinesDefault = "#444444",
            LinesInputs = "#595959",
            TableLines = "#444444",
            TableStriped = "#2c2d2c",
            Divider = "#b8b8b8",
            DividerLight = "#3c3c3c",
            GrayLight = "#353535",
            GrayLighter = "#252525",
            GrayDefault = "#4a4a4a",
            GrayDark = "#2d2d2d",
            GrayDarker = "#222322",
            OverlayLight = "#1d1e1d80",
            OverlayDark = "#121312b3",
            Skeleton = "#353535",
            HoverOpacity = 0.06,
            RippleOpacity = 0.1,
            RippleOpacitySecondary = 0.08
        };
    }
}