using System.Collections.ObjectModel;

namespace tipodedato
{
    public partial class MainPage : ContentPage
    {

        public ObservableCollection<DatoRegistro> registro{ get; set; } = new();
        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }


        private void OnRegistrarDato(object? sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string dato = txtDato.Text;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(dato))
                return;
            
            string tipo = "string";
            string Descripcion = "Almacena una cadena de texto como ,palabra,frase ect....";


            if (int.TryParse(dato, out _))
            {
                tipo = "int";
                Descripcion = "se utiliza en operaciones con numeros entero";

            }
            else if (double.TryParse(dato, out _)) {
                tipo = "double";
                Descripcion = " se utiliza para numero con punto(.)";


            }
            else if (decimal.TryParse(dato, out _))
            {
                tipo = "decimal";
                Descripcion = "dato numerico de alta precision utilizado en operaciones finnciera";

            }
            else if (bool.TryParse(dato, out _))
            {
                tipo = "bool";
                Descripcion = "solo puede alamcenar dos valores ej (true o false)";

            }

            else if (dato.Length == 1)
            {
                tipo = "char";
                Descripcion = "solo puede tener un caracter ej(A,B,C,D ect...";

            }


            registro.Add(new DatoRegistro
            {
                Nombre = nombre,
                Valor = dato,
                TipoDato = tipo,
                Descripcion = Descripcion,
                FechaHora = DateTime.Now,
                Resumen = $"{nombre} Ingreso el Valor '{dato}', el cual es de tipo {tipo}. {Descripcion}"
            });
           


        }

        public class DatoRegistro
        {
            public string Nombre { get; set; }
            public string Valor { get; set; }
            public string TipoDato{ get; set; }
            public string Descripcion { get; set; }
            public string Resumen { get; set; }
            public DateTime FechaHora { get; set; }

        }
    }
}
