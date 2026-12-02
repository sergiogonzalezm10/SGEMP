using System.ComponentModel;
using System.Runtime.CompilerServices;
using EjercicioMarcasModelos.Models.Data;
using EjercicioMarcasModelos.Models.Entities;

namespace EjercicioMarcasModelos.ViewModels;

public class MarcaModeloViewModel : INotifyPropertyChanged
{
    private MarcaCoche? marcaSeleccionada;
    private ModeloCoche? modeloSeleccionado;
    private ModeloCoche[] modelosPorMarca = Array.Empty<ModeloCoche>();

    public MarcaCoche[] listadoMarcas { get; } = RepositoryMarcaCoche.getListadoCompletoMarcaCoche();

    public MarcaModeloViewModel()
    {
        MarcaSeleccionada = listadoMarcas.FirstOrDefault();
        ModeloSeleccionado = listadoModelosPorMarca.FirstOrDefault();
    }

    public ModeloCoche[] listadoModelosPorMarca
    {
        get => modelosPorMarca;
        private set
        {
            modelosPorMarca = value;
            OnPropertyChanged();
        }
    }

    public MarcaCoche? MarcaSeleccionada
    {
        get => marcaSeleccionada;
        set
        {
            if (marcaSeleccionada == value)
            {
                return;
            }

            marcaSeleccionada = value;
            OnPropertyChanged();
            rellenarListadoModelo();
        }
    }

    public ModeloCoche? ModeloSeleccionado
    {
        get => modeloSeleccionado;
        set
        {
            if (modeloSeleccionado == value)
            {
                return;
            }

            modeloSeleccionado = value;
            OnPropertyChanged();
            rellenarModelo();
        }
    }

    private void rellenarListadoModelo()
    {
        ModeloSeleccionado = null;
        listadoModelosPorMarca = MarcaSeleccionada is null
            ? Array.Empty<ModeloCoche>()
            : RepositoryModeloCoche.getListadoModelosPorMarca(MarcaSeleccionada.IdMarca);
    }

    private void rellenarModelo()
    {
        if (ModeloSeleccionado is null)
        {
            return;
        }

        var modelo = RepositoryModeloCoche.getModelo(ModeloSeleccionado.IdModelo);
        if (modelo is not null && !ReferenceEquals(modeloSeleccionado, modelo))
        {
            modeloSeleccionado = modelo;
            OnPropertyChanged(nameof(ModeloSeleccionado));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
