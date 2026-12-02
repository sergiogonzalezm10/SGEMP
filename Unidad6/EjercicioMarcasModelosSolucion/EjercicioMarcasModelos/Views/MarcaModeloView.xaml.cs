using EjercicioMarcasModelos.ViewModels;

namespace EjercicioMarcasModelos;

public partial class MarcaModeloView : ContentPage
{
    public MarcaModeloView()
    {
        InitializeComponent();
        BindingContext = new MarcaModeloViewModel();
    }
}
