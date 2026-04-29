using System;
using Moq;
using NUnit.Framework;

namespace GestionMatriculas.Tests;

[TestFixture]
public class MatriculaTests
{
    [Test]
    public void Matricula_CursoRegular_CalculaCostoTotalYEstadoActivo()
    {
        // Arrange
        var estudiante = new Estudiante("Ana", "Torres", "E001", "ana@universidad.edu", "Ingenieria");
        var curso = new Curso("Programacion I", "PROG101", 4, 120);
        var periodo = new PeriodoAcademico(
            "2026-I",
            new DateTime(2026, 3, 1),
            new DateTime(2026, 7, 15));
        var notificador = new Mock<INotificadorMatricula>();

        // Act
        var matricula = new Matricula(
            estudiante,
            curso,
            periodo,
            notificador.Object,
            new DateTime(2026, 3, 1));

        // Assert
        Assert.That(matricula.CostoTotal, Is.EqualTo(480));
        Assert.That(matricula.Estado, Is.EqualTo("Activa"));
        notificador.Verify(n => n.NotificarRegistro(matricula), Times.Once);
    }

    [Test]
    public void Matricula_CursoConCincoCreditos_AplicaDescuentoCincoPorCiento()
    {
        // Arrange
        var estudiante = new Estudiante("Luis", "Ramos", "E002", "luis@universidad.edu", "Administracion");
        var curso = new Curso("Gestion Financiera", "FIN201", 5, 200);
        var periodo = new PeriodoAcademico(
            "2026-I",
            new DateTime(2026, 3, 1),
            new DateTime(2026, 7, 15));
        var notificador = new Mock<INotificadorMatricula>();

        // Act
        var matricula = new Matricula(
            estudiante,
            curso,
            periodo,
            notificador.Object,
            new DateTime(2026, 3, 2));

        // Assert
        Assert.That(matricula.CostoTotal, Is.EqualTo(950));
    }

    [Test]
    public void RetirarCurso_DentroDePrimerosSieteDias_CambiaEstadoYCalculaDevolucion()
    {
        // Arrange
        var estudiante = new Estudiante("Carlos", "Diaz", "E003", "carlos@universidad.edu", "Contabilidad");
        var curso = new Curso("Costos", "CON301", 3, 150);
        var periodo = new PeriodoAcademico(
            "2026-I",
            new DateTime(2026, 3, 1),
            new DateTime(2026, 7, 15));
        var notificador = new Mock<INotificadorMatricula>();
        var matricula = new Matricula(
            estudiante,
            curso,
            periodo,
            notificador.Object,
            new DateTime(2026, 3, 1));

        // Act
        var resultado = matricula.RetirarCurso(new DateTime(2026, 3, 7));

        // Assert
        Assert.That(resultado, Is.True);
        Assert.That(matricula.Estado, Is.EqualTo("Retirada"));
        Assert.That(matricula.FechaRetiro, Is.EqualTo(new DateTime(2026, 3, 7)));
        Assert.That(matricula.MontoDevolucion, Is.EqualTo(315));
        notificador.Verify(n => n.NotificarRetiro(matricula, 315), Times.Once);
    }

    [Test]
    public void PruebaIntegral_CrearMatriculaValidarCostoRetirarYComprobarEstadoFinal()
    {
        // Arrange
        var estudiante = new Estudiante("Maria", "Lopez", "E004", "maria@universidad.edu", "Sistemas");
        var curso = new Curso("Arquitectura de Software", "SIS401", 6, 100);
        var periodo = new PeriodoAcademico(
            "2026-II",
            new DateTime(2026, 8, 1),
            new DateTime(2026, 12, 15));
        var notificador = new Mock<INotificadorMatricula>();

        // Act
        var matricula = new Matricula(
            estudiante,
            curso,
            periodo,
            notificador.Object,
            new DateTime(2026, 8, 1));
        var retiroRealizado = matricula.RetirarCurso(new DateTime(2026, 8, 5));

        // Assert
        Assert.That(matricula.CostoTotal, Is.EqualTo(570));
        Assert.That(retiroRealizado, Is.True);
        Assert.That(matricula.MontoDevolucion, Is.EqualTo(399));
        Assert.That(matricula.Estado, Is.EqualTo("Retirada"));
        notificador.Verify(n => n.NotificarRegistro(matricula), Times.Once);
        notificador.Verify(n => n.NotificarRetiro(matricula, 399), Times.Once);
    }
}
