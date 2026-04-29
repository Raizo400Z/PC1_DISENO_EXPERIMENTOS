using System;

namespace GestionMatriculas;

public class Estudiante
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Codigo { get; set; }
    public string Email { get; set; }
    public string Carrera { get; set; }

    public Estudiante(string nombre, string apellido, string codigo, string email, string carrera)
    {
        Nombre = nombre;
        Apellido = apellido;
        Codigo = codigo;
        Email = email;
        Carrera = carrera;
    }
}

public class Curso
{
    public string Nombre { get; set; }
    public string Codigo { get; set; }
    public int Creditos { get; set; }
    public double CostoPorCredito { get; set; }

    public Curso(string nombre, string codigo, int creditos, double costoPorCredito)
    {
        Nombre = nombre;
        Codigo = codigo;
        Creditos = creditos;
        CostoPorCredito = costoPorCredito;
    }
}

public class PeriodoAcademico
{
    public string Nombre { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }

    public PeriodoAcademico(string nombre, DateTime fechaInicio, DateTime fechaFin)
    {
        Nombre = nombre;
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
    }
}

public interface INotificadorMatricula
{
    void NotificarRegistro(Matricula matricula);
    void NotificarRetiro(Matricula matricula, double montoDevolucion);
    void NotificarFinalizacion(Matricula matricula);
}

public class NotificadorConsola : INotificadorMatricula
{
    public void NotificarRegistro(Matricula matricula)
    {
        Console.WriteLine(
            $"Matricula registrada para {matricula.Estudiante.Nombre} " +
            $"en el curso {matricula.Curso.Nombre} " +
            $"del periodo {matricula.Periodo.Nombre}. " +
            $"Creditos: {matricula.Curso.Creditos}. " +
            $"Costo total: S/{matricula.CostoTotal}");
    }

    public void NotificarRetiro(Matricula matricula, double montoDevolucion)
    {
        Console.WriteLine(
            $"Retiro realizado correctamente. Se aplicara devolucion del 70%: S/{montoDevolucion}");
    }

    public void NotificarFinalizacion(Matricula matricula)
    {
        Console.WriteLine($"Curso finalizado para el estudiante {matricula.Estudiante.Nombre}");
    }
}

public class Matricula
{
    private const double DescuentoCursoMayorCreditos = 0.95;
    private const double PorcentajeDevolucionRetiro = 0.70;

    private readonly INotificadorMatricula notificador;

    public Estudiante Estudiante { get; }
    public Curso Curso { get; }
    public PeriodoAcademico Periodo { get; }
    public DateTime FechaMatricula { get; }
    public string Estado { get; private set; }
    public DateTime? FechaRetiro { get; private set; }
    public double CostoTotal { get; private set; }
    public double MontoDevolucion { get; private set; }

    public Matricula(
        Estudiante estudiante,
        Curso curso,
        PeriodoAcademico periodo,
        INotificadorMatricula? notificador = null,
        DateTime? fechaMatricula = null)
    {
        Estudiante = estudiante;
        Curso = curso;
        Periodo = periodo;
        FechaMatricula = fechaMatricula?.Date ?? DateTime.Now.Date;
        Estado = "Activa";

        this.notificador = notificador ?? new NotificadorConsola();

        CostoTotal = curso.Creditos * curso.CostoPorCredito;

        if (curso.Creditos >= 5)
        {
            CostoTotal *= DescuentoCursoMayorCreditos;
        }

        this.notificador.NotificarRegistro(this);
    }

    public bool RetirarCurso(DateTime fechaRetiro)
    {
        var diasTranscurridos = (fechaRetiro.Date - FechaMatricula.Date).TotalDays;

        if (diasTranscurridos > 7)
        {
            return false;
        }

        Estado = "Retirada";
        FechaRetiro = fechaRetiro.Date;
        MontoDevolucion = CostoTotal * PorcentajeDevolucionRetiro;
        notificador.NotificarRetiro(this, MontoDevolucion);

        return true;
    }

    public void FinalizarCurso()
    {
        Estado = "Finalizada";
        notificador.NotificarFinalizacion(this);
    }
}
