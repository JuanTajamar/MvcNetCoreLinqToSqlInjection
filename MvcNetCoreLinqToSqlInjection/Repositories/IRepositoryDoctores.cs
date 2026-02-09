using MvcNetCoreLinqToSqlInjection.Models;

namespace MvcNetCoreLinqToSqlInjection.Repositories
{
    public interface IRepositoryDoctores
    {
        List<Doctor> GetDoctores();
        Doctor GetDoctor(int idDoctor);
        List<Doctor> GetDoctoresEspecialidad(string especialidad);
        Task CreateDoctorAsync(int idDoctor, string apellido, string especialidad, int salario, int idHospital);
        Task UpdateDoctorAsync(int idHospital, int idDoctor, string apellido, string especialidad, int salario);
        Task DeleteDoctorAsync(int idDoctor);
    }
}
