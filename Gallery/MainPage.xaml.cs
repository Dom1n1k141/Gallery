namespace Gallery;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    
    private async void OnFadeTapped(object sender, EventArgs e)
    {
        await ImgFade.FadeTo(0.2, 500); 
        await ImgFade.FadeTo(1.0, 500); 
    }

    
    private async void OnRotateTapped(object sender, EventArgs e)
    {
        await ImgRotate.RotateTo(360, 1000, Easing.CubicInOut);
        ImgRotate.Rotation = 0;
    }

    
    private async void OnScaleTapped(object sender, EventArgs e)
    {
        await ImgScale.ScaleTo(1.3, 250, Easing.CubicOut);
        await ImgScale.ScaleTo(1.0, 500, Easing.BounceOut);
    }

    
    private async void OnTranslateTapped(object sender, EventArgs e)
    {
        uint timeout = 50;
        await ImgTranslate.TranslateTo(-15, 0, timeout);
        await ImgTranslate.TranslateTo(15, 0, timeout);
        await ImgTranslate.TranslateTo(-10, 0, timeout);
        await ImgTranslate.TranslateTo(10, 0, timeout);
        await ImgTranslate.TranslateTo(0, 0, timeout);
    }

    
    private async void OnComboTapped(object sender, EventArgs e)
    {
        
        ImgCombo.RotateTo(360, 800);
        await ImgCombo.TranslateTo(0, -50, 400, Easing.CubicOut); 
        await ImgCombo.TranslateTo(0, 0, 400, Easing.BounceOut);  
        ImgCombo.Rotation = 0;
    }
}
