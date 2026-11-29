bool darkWebEnabled = false;

// 1. Zmiana wyglądu okna i paska narzędzi Aether Browser
Api.Form.Text = "Aether Browser [PowerMod Active]";
Api.Toolbar.BackColor = Color.FromArgb(24, 24, 36);
Api.Toolbar.ForeColor = Color.White;

foreach (ToolStripItem item in Api.Toolbar.Items)
{
    item.ForeColor = Color.White;
    if (item is ToolStripTextBox box)
    {
        box.BackColor = Color.FromArgb(36, 36, 52);
        box.ForeColor = Color.White;
    }
}

// 2. Przycisk przełączania Dark Mode na aktualnej stronie WWW
Api.AddToolbarButton("Dark WWW", async () =>
{
    darkWebEnabled = !darkWebEnabled;
    if (darkWebEnabled)
    {
        await Api.InjectCssAsync(@"
            html {
                filter: invert(0.92) hue-rotate(180deg) !important;
                background: #121212 !important;
            }
            img, video, canvas, svg {
                filter: invert(1) hue-rotate(180deg) !important;
            }
        ");
    }
    else
    {
        await Api.RunJsAsync(@"
            document.querySelectorAll('style').forEach(s => {
                if (s.textContent && s.textContent.includes('hue-rotate(180deg)')) s.remove();
            });
            document.documentElement.style.filter = '';
        ");
    }
});

// 3. Przycisk otwierania narzędzi deweloperskich (jak F12 / Inspect w Chrome i Firefox)
Api.AddToolbarButton("Inspect", () =>
{
    Api.WebView.CoreWebView2?.OpenDevToolsWindow();
});

// 4. Przycisk szybkiego skoku na LeoSearch
Api.AddToolbarButton("LeoSearch", () =>
{
    Api.Navigate("https://prondshock.my.canva.site/leosearch");
});

// 5. Automatyczna reakcja po każdym załadowaniu strony
Api.OnPageLoaded(async url =>
{
    await Api.RunJsAsync(@"
        console.log('[Aether PowerMod] Strona załadowana:', window.location.href);
    ");
});
