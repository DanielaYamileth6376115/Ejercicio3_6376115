namespace Ejercicio3_6376115;

public partial class Suma : ContentPage
{
    public Suma()
    {
        InitializeComponent();
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(entry1.Text) &&
            !string.IsNullOrEmpty(entry2.Text) &&
            !string.IsNullOrEmpty(entry3.Text) &&
            !string.IsNullOrEmpty(entry4.Text) &&
            !string.IsNullOrEmpty(entry5.Text))
        {
            double c1, c2, c3, c4, c5, promedio;

            c1 = Convert.ToDouble(entry1.Text);
            c2 = Convert.ToDouble(entry2.Text);
            c3 = Convert.ToDouble(entry3.Text);
            c4 = Convert.ToDouble(entry4.Text);
            c5 = Convert.ToDouble(entry5.Text);

            promedio = (c1 + c2 + c3 + c4 + c5) / 5;

            entryr.Text = promedio.ToString();
        }
        else
        {
            DisplayAlert("Error", "Introduce todas las calificaciones", "ok");
        }
    }
}