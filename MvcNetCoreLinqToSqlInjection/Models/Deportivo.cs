namespace MvcNetCoreLinqToSqlInjection.Models
{
    public class Deportivo: ICoche
    {
        public Deportivo()
        {
            this.Marca = "Supra";
            this.Modelo = "Mola";
            this.Imagen = "deportivo.jpg";
            this.Velocidad = 0;
            this.VelocidadMaxima = 320;
        }

        public string Marca { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string Modelo { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string Imagen { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int Velocidad { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int VelocidadMaxima { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public void Acelerar()
        {
            throw new NotImplementedException();
        }

        public void Frenar()
        {
            throw new NotImplementedException();
        }
    }
}
