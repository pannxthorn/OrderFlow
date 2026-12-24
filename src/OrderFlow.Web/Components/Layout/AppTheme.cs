using MudBlazor;

namespace OrderFlow.Web.Components.Layout;

// สี ฟอนต์ และความโค้งของทั้งเว็บอยู่ที่นี่ที่เดียว
public static class AppTheme
{
    public static readonly MudTheme Theme = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#5551C9",
            Error = "#B3261E",
            Success = "#1F7A3A",
            Warning = "#9A5B00",

            Background = "#F6F6FA",
            Surface = "#FFFFFF",
            TextPrimary = "#262D3B",
            TextSecondary = "#5F6777",
            LinesDefault = "#E8E9F0",
            TableLines = "#E8E9F0",
            TableHover = "#F6F6FD",

            AppbarBackground = "#FFFFFF",
            AppbarText = "#262D3B",

            DrawerBackground = "#28303E",
            DrawerText = "#E4E7EE",
            DrawerIcon = "#E4E7EE"
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "6px",
            DrawerWidthLeft = "228px",
            AppbarHeight = "72px"
        },
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = ["IBM Plex Sans Thai", "Leelawadee UI", "sans-serif"],
                LetterSpacing = "normal"
            },
            H5 = new H5Typography { FontSize = "1.375rem", FontWeight = "600", LetterSpacing = "normal" },
            H6 = new H6Typography { FontSize = "1.0625rem", FontWeight = "600", LetterSpacing = "normal" },
            Body1 = new Body1Typography { LetterSpacing = "normal" },
            Body2 = new Body2Typography { LetterSpacing = "normal" },
            Button = new ButtonTypography { FontWeight = "500", LetterSpacing = "normal", TextTransform = "none" }
        }
    };
}