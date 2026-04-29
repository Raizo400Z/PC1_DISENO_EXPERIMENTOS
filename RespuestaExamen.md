# Examen - Gestion de Matriculas Academicas

## Pregunta 1

Se implementaron 3 pruebas unitarias y 1 prueba integral con NUnit y `Mock<T>` de Moq, usando el patron AAA: Arrange, Act y Assert.

Archivos:

- Codigo principal: `Matricula.cs`
- Pruebas: `MatriculaTests.cs`
- Proyecto: `GestionMatriculas.csproj`
- Solucion: `GestionMatriculas.slnx`

## Evidencia general de ejecucion

Comando ejecutado:

```bash
dotnet test GestionMatriculas.slnx --no-restore --verbosity minimal
```

Resultado:

```text
Correctas! - Con error: 0, Superado: 4, Omitido: 0, Total: 4, Duracion: 125 ms - GestionMatriculas.dll (net10.0)
```

## Pregunta 2

### 1. Prueba unitaria: costo total y estado inicial activo

**Codigo de la prueba:**

```csharp
[Test]
public void Matricula_CursoRegular_CalculaCostoTotalYEstadoActivo()
{
    // Arrange
    var estudiante = new Estudiante("Ana", "Torres", "E001", "ana@universidad.edu", "Ingenieria");
    var curso = new Curso("Programacion I", "PROG101", 4, 120);
    var periodo = new PeriodoAcademico("2026-I", new DateTime(2026, 3, 1), new DateTime(2026, 7, 15));
    var notificador = new Mock<INotificadorMatricula>();

    // Act
    var matricula = new Matricula(estudiante, curso, periodo, notificador.Object, new DateTime(2026, 3, 1));

    // Assert
    Assert.That(matricula.CostoTotal, Is.EqualTo(480));
    Assert.That(matricula.Estado, Is.EqualTo("Activa"));
    notificador.Verify(n => n.NotificarRegistro(matricula), Times.Once);
}
```

**Evidencia de ejecucion:** prueba superada en la corrida general: `Superado: 4, Total: 4`.

**Explicacion resumen:** se crea una matricula para un curso de 4 creditos con costo de S/120 por credito. El costo esperado es S/480 y el estado inicial debe ser `Activa`.

**Sustento:** valida las reglas de negocio 1 y 2: la matricula inicia activa y el costo se calcula multiplicando creditos por costo por credito.

### 2. Prueba unitaria: descuento para curso de 5 creditos o mas

**Codigo de la prueba:**

```csharp
[Test]
public void Matricula_CursoConCincoCreditos_AplicaDescuentoCincoPorCiento()
{
    // Arrange
    var estudiante = new Estudiante("Luis", "Ramos", "E002", "luis@universidad.edu", "Administracion");
    var curso = new Curso("Gestion Financiera", "FIN201", 5, 200);
    var periodo = new PeriodoAcademico("2026-I", new DateTime(2026, 3, 1), new DateTime(2026, 7, 15));
    var notificador = new Mock<INotificadorMatricula>();

    // Act
    var matricula = new Matricula(estudiante, curso, periodo, notificador.Object, new DateTime(2026, 3, 2));

    // Assert
    Assert.That(matricula.CostoTotal, Is.EqualTo(950));
}
```

**Evidencia de ejecucion:** prueba superada en la corrida general: `Superado: 4, Total: 4`.

**Explicacion resumen:** el curso tiene 5 creditos y cuesta S/200 por credito. El costo base es S/1000 y, al aplicar el 5% de descuento, el costo final esperado es S/950.

**Sustento:** valida la regla de negocio 3: si el curso tiene 5 creditos o mas, se aplica un descuento del 5%.

### 3. Prueba unitaria: retiro dentro de los primeros 7 dias

**Codigo de la prueba:**

```csharp
[Test]
public void RetirarCurso_DentroDePrimerosSieteDias_CambiaEstadoYCalculaDevolucion()
{
    // Arrange
    var estudiante = new Estudiante("Carlos", "Diaz", "E003", "carlos@universidad.edu", "Contabilidad");
    var curso = new Curso("Costos", "CON301", 3, 150);
    var periodo = new PeriodoAcademico("2026-I", new DateTime(2026, 3, 1), new DateTime(2026, 7, 15));
    var notificador = new Mock<INotificadorMatricula>();
    var matricula = new Matricula(estudiante, curso, periodo, notificador.Object, new DateTime(2026, 3, 1));

    // Act
    var resultado = matricula.RetirarCurso(new DateTime(2026, 3, 7));

    // Assert
    Assert.That(resultado, Is.True);
    Assert.That(matricula.Estado, Is.EqualTo("Retirada"));
    Assert.That(matricula.FechaRetiro, Is.EqualTo(new DateTime(2026, 3, 7)));
    Assert.That(matricula.MontoDevolucion, Is.EqualTo(315));
    notificador.Verify(n => n.NotificarRetiro(matricula, 315), Times.Once);
}
```

**Evidencia de ejecucion:** prueba superada en la corrida general: `Superado: 4, Total: 4`.

**Explicacion resumen:** la matricula se registra el 1 de marzo de 2026 y el retiro se solicita el 7 de marzo de 2026. Como esta dentro de los primeros 7 dias, el retiro procede, el estado pasa a `Retirada` y la devolucion es S/315.

**Sustento:** valida las reglas de negocio 4 y 5: el estudiante puede retirarse dentro de los primeros 7 dias y, si procede el retiro, se devuelve el 70% del costo total.

### 4. Prueba integral: crear, validar costo, retirar y comprobar estado final

**Codigo de la prueba:**

```csharp
[Test]
public void PruebaIntegral_CrearMatriculaValidarCostoRetirarYComprobarEstadoFinal()
{
    // Arrange
    var estudiante = new Estudiante("Maria", "Lopez", "E004", "maria@universidad.edu", "Sistemas");
    var curso = new Curso("Arquitectura de Software", "SIS401", 6, 100);
    var periodo = new PeriodoAcademico("2026-II", new DateTime(2026, 8, 1), new DateTime(2026, 12, 15));
    var notificador = new Mock<INotificadorMatricula>();

    // Act
    var matricula = new Matricula(estudiante, curso, periodo, notificador.Object, new DateTime(2026, 8, 1));
    var retiroRealizado = matricula.RetirarCurso(new DateTime(2026, 8, 5));

    // Assert
    Assert.That(matricula.CostoTotal, Is.EqualTo(570));
    Assert.That(retiroRealizado, Is.True);
    Assert.That(matricula.MontoDevolucion, Is.EqualTo(399));
    Assert.That(matricula.Estado, Is.EqualTo("Retirada"));
    notificador.Verify(n => n.NotificarRegistro(matricula), Times.Once);
    notificador.Verify(n => n.NotificarRetiro(matricula, 399), Times.Once);
}
```

**Evidencia de ejecucion:** prueba superada en la corrida general: `Superado: 4, Total: 4`.

**Explicacion resumen:** se ejecuta el flujo completo de una matricula: crear estudiante, curso y periodo; registrar la matricula; validar costo con descuento; retirar el curso; comprobar devolucion y estado final.

**Sustento:** se realiza porque representa un escenario real de uso del sistema, integrando la creacion de la matricula con el calculo de costo, el retiro y la verificacion de notificaciones mediante mock.
