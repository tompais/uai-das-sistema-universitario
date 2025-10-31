# Documentación del Sistema Universitario

## Índice
1. [Clases del Dominio](#clases-del-dominio)
2. [Tarjetas CRC](#tarjetas-crc)
3. [Relaciones de Generalización](#relaciones-de-generalización)
4. [Relaciones de Asociación, Agregación y Composición](#relaciones-de-asociación-agregación-y-composición)

---

## Clases del Dominio

### 1. Persona (Clase Abstracta)

**Símbolo:** Persona

**Atributos:**
- `Nombre: string` - Nombre de la persona
- `Apellido: string` - Apellido de la persona
- `Dni: string` - Documento Nacional de Identidad
- `Email: string` - Correo electrónico
- `Telefono: string` - Número de teléfono

**Intensión:** Clase base abstracta que representa a cualquier individuo dentro del sistema universitario (alumno, profesor o empleado). Encapsula los datos personales comunes a todas las personas del sistema.

**Extensión:** No tiene instancias directas por ser abstracta. Sus extensiones son: Alumno, Profesor, Empleado.

---

### 2. Alumno

**Símbolo:** Alumno

**Atributos:**
- Hereda de `Persona`: Nombre, Apellido, Dni, Email, Telefono
- `NumeroMatricula: string` - Identificador único del alumno
- `FechaIngreso: DateTime` - Fecha de ingreso a la universidad
- `Matriculas: List<Matricula>` - Lista de matrículas del alumno
- `Examenes: List<Examen>` - Lista de exámenes realizados

**Intensión:** Representa a un estudiante matriculado en la universidad que cursa materias en diferentes grupos y realiza exámenes.

**Extensión:** {alumno1, alumno2, alumno3, ..., alumnoN} - Todos los estudiantes matriculados en la universidad.

**Ejemplo:**
```csharp
var alumno1 = new Alumno("Laura", "Sánchez", "66778899H", 
    "laura.sanchez@estudiante.edu", "555-1001", "ALU-2024-001", DateTime.Now);
```

---

### 3. Profesor

**Símbolo:** Profesor

**Atributos:**
- Hereda de `Persona`: Nombre, Apellido, Dni, Email, Telefono
- `NumeroEmpleado: string` - Identificador único del profesor
- `Tipo: TipoProfesor` - Categoría del profesor (Titular, Adjunto, Ayudante)
- `Departamento: Departamento` - Departamento al que pertenece
- `MateriasImpartidas: List<ImparticionMateria>` - Materias que imparte

**Intensión:** Representa a un docente que pertenece a un único departamento y puede impartir una o más materias en diferentes grupos.

**Extensión:** {profesor1, profesor2, profesor3, ..., profesorN} - Todos los profesores de la universidad.

**Ejemplo:**
```csharp
var profesorTitular = new Profesor("Juan", "Pérez", "12345678A",
    "juan.perez@uni.edu", "555-0001", "PROF-001", TipoProfesor.Titular, deptInformatica);
```

---

### 4. Empleado

**Símbolo:** Empleado

**Atributos:**
- Hereda de `Persona`: Nombre, Apellido, Dni, Email, Telefono
- `NumeroEmpleado: string` - Identificador único del empleado
- `Categoria: CategoriaEmpleado` - Categoría jerárquica (Director, Supervisor, Administrativo, Auxiliar)
- `Superior: Empleado?` - Empleado superior en la jerarquía (puede ser null)
- `DepartamentosAsignados: List<Departamento>` - Departamentos donde trabaja
- `Subordinados: List<Empleado>` - Empleados a su cargo

**Intensión:** Representa al personal administrativo de la universidad que puede estar asignado a uno o más departamentos, o a ninguno. Mantiene una jerarquía de subordinación.

**Extensión:** {empleado1, empleado2, empleado3, ..., empleadoN} - Todo el personal administrativo.

**Ejemplo:**
```csharp
var director = new Empleado("Ana", "Martínez", "22334455D",
    "ana.martinez@uni.edu", "555-0010", "EMP-001", CategoriaEmpleado.Director);
```

---

### 5. Universidad

**Símbolo:** Universidad

**Atributos:**
- `Nombre: string` - Nombre de la universidad
- `Direccion: string` - Dirección física
- `Facultades: List<Facultad>` - Lista de facultades

**Intensión:** Representa la institución universitaria que agrupa múltiples facultades.

**Extensión:** {universidad1, universidad2, ..., universidadN} - Instancias de universidades del sistema.

**Ejemplo:**
```csharp
var universidad = new Universidad("Universidad Nacional", "Av. Principal 123");
```

---

### 6. Facultad

**Símbolo:** Facultad

**Atributos:**
- `Nombre: string` - Nombre de la facultad
- `Codigo: string` - Código identificador
- `Departamentos: List<Departamento>` - Departamentos de la facultad

**Intensión:** Representa una división académica dentro de la universidad que agrupa departamentos relacionados.

**Extensión:** {facultadIngenieria, facultadCiencias, facultadArtes, ..., facultadN}

**Ejemplo:**
```csharp
var facultadIngenieria = new Facultad("Facultad de Ingeniería", "FI-001");
```

---

### 7. Departamento

**Símbolo:** Departamento

**Atributos:**
- `Nombre: string` - Nombre del departamento
- `Codigo: string` - Código identificador
- `Profesores: List<Profesor>` - Profesores que pertenecen al departamento
- `Empleados: List<Empleado>` - Empleados asignados

**Intensión:** Representa una unidad organizativa dentro de una facultad que agrupa profesores y empleados de un área específica.

**Extensión:** {deptInformatica, deptMatematicas, deptFisica, ..., departamentoN}

**Ejemplo:**
```csharp
var deptInformatica = new Departamento("Departamento de Informática", "DI-001");
```

---

### 8. Materia

**Símbolo:** Materia

**Atributos:**
- `Nombre: string` - Nombre de la asignatura
- `Codigo: string` - Código identificador
- `CreditosAcademicos: int` - Cantidad de créditos

**Intensión:** Representa una asignatura o curso que puede ser impartida en uno o más grupos por uno o más profesores.

**Extensión:** {programacion, algoritmos, calculo, fisica, ..., materiaN}

**Ejemplo:**
```csharp
var programacion = new Materia("Programación I", "PROG-101", 6);
```

---

### 9. Grupo

**Símbolo:** Grupo

**Atributos:**
- `Codigo: string` - Código identificador del grupo
- `Materia: Materia` - Materia que se imparte
- `Cupo: int` - Capacidad máxima de alumnos
- `Horario: string` - Horario de clases
- `Aula: string` - Aula asignada
- `Profesores: List<Profesor>` - Profesores que imparten el grupo

**Intensión:** Representa una instancia específica de una materia con horario, aula y profesores asignados. Un grupo puede tener múltiples profesores.

**Extensión:** {grupoProg1, grupoProg2, grupoAlg1, ..., grupoN}

**Ejemplo:**
```csharp
var grupoProg1 = new Grupo("PROG-101-A", programacion, 30, 
    "Lunes y Miércoles 8-10", "Aula 101");
```

---

### 10. Matricula

**Símbolo:** Matricula

**Atributos:**
- `Alumno: Alumno` - Alumno matriculado
- `Materia: Materia` - Materia en la que se matricula
- `Grupo: Grupo` - Grupo específico asignado
- `FechaMatricula: DateTime` - Fecha de matriculación

**Intensión:** Representa la inscripción de un alumno en una materia específica dentro de un grupo determinado. Permite conocer qué materia cursa un alumno en cada grupo.

**Extensión:** {matricula1, matricula2, matricula3, ..., matriculaN}

**Ejemplo:**
```csharp
var matricula1 = new Matricula(alumno1, programacion, grupoProg1, DateTime.Now);
```

---

### 11. Examen

**Símbolo:** Examen

**Atributos:**
- `Alumno: Alumno` - Alumno que rinde el examen
- `Materia: Materia` - Materia evaluada
- `Nota: double` - Calificación obtenida
- `Fecha: DateTime` - Fecha del examen
- `Convocatoria: string` - Convocatoria (Primera, Segunda, etc.)

**Intensión:** Representa un examen rendido por un alumno en una materia específica. Permite guardar todas las notas de un alumno en todas las convocatorias.

**Extensión:** {examen1, examen2, examen3, ..., examenN}

**Ejemplo:**
```csharp
var examen1 = new Examen(alumno1, programacion, 8.5, 
    DateTime.Now.AddDays(-30), "Primera Convocatoria");
```

---

### 12. ImparticionMateria

**Símbolo:** ImparticionMateria

**Atributos:**
- `Profesor: Profesor` - Profesor que imparte
- `Materia: Materia` - Materia impartida
- `Grupo: Grupo` - Grupo específico
- `FechaAsignacion: DateTime` - Fecha de asignación

**Intensión:** Representa la relación de un profesor impartiendo una materia en un grupo específico. Registra qué profesor da qué materia en qué grupo.

**Extensión:** {imparticion1, imparticion2, imparticion3, ..., imparticionN}

**Ejemplo:**
```csharp
var imparticion1 = new ImparticionMateria(profesorTitular, programacion, 
    grupoProg1, DateTime.Now);
```

---

### 13. TipoProfesor (Enumeración)

**Símbolo:** TipoProfesor

**Valores:**
- `Titular` - Profesor titular
- `Adjunto` - Profesor adjunto
- `Ayudante` - Profesor ayudante

**Intensión:** Categoriza a los profesores según su rango académico.

**Extensión:** {Titular, Adjunto, Ayudante}

---

### 14. CategoriaEmpleado (Enumeración)

**Símbolo:** CategoriaEmpleado

**Valores:**
- `Director` - Director de área
- `Supervisor` - Supervisor
- `Administrativo` - Personal administrativo
- `Auxiliar` - Personal auxiliar

**Intensión:** Categoriza a los empleados según su jerarquía organizacional.

**Extensión:** {Director, Supervisor, Administrativo, Auxiliar}

---

## Tarjetas CRC

### Persona (Abstracta)

| **Persona**                                                                   |
|-------------------------------------------------------------------------------|
| **Responsabilidades:**                                                        | **Colaboradores:** |
| - Almacenar datos personales comunes (nombre, apellido, DNI, email, teléfono) | - Ninguno |
| - Proporcionar constructor base para clases derivadas                         | |

---

### Alumno

| **Alumno**                                         |
|----------------------------------------------------|
| **Responsabilidades:**                             | **Colaboradores:** |
| - Heredar datos personales de Persona              | - Persona (hereda) |
| - Mantener número de matrícula único               | - Matricula |
| - Registrar fecha de ingreso                       | - Examen |
| - Gestionar lista de matrículas en materias/grupos | - Materia |
| - Gestionar lista de exámenes realizados           | - Grupo |
| - Conocer en qué grupos está matriculado           | |

---

### Profesor

| **Profesor**                                             |
|----------------------------------------------------------|
| **Responsabilidades:**                                   | **Colaboradores:** |
| - Heredar datos personales de Persona                    | - Persona (hereda) |
| - Mantener número de empleado único                      | - Departamento |
| - Pertenecer a un único departamento                     | - ImparticionMateria |
| - Mantener tipo de profesor (Titular/Adjunto/Ayudante)   | - TipoProfesor |
| - Gestionar lista de materias que imparte                | - Materia |
| - Poder impartir múltiples materias en diferentes grupos | - Grupo |

---

### Empleado

| **Empleado**                                       |
|----------------------------------------------------|
| **Responsabilidades:**                             | **Colaboradores:** |
| - Heredar datos personales de Persona              | - Persona (hereda) |
| - Mantener número de empleado único                | - Departamento |
| - Mantener categoría jerárquica                    | - CategoriaEmpleado |
| - Gestionar asignaciones a múltiples departamentos | - Empleado (relación recursiva) |
| - Mantener referencia a empleado superior          | |
| - Gestionar lista de subordinados                  | |
| - Permitir empleados sin departamento asignado     | |

---

### Universidad

| **Universidad**                                          |
|----------------------------------------------------------|
| **Responsabilidades:**                                   | **Colaboradores:** |
| - Mantener información institucional (nombre, dirección) | - Facultad |
| - Gestionar colección de facultades                      | |
| - Agregar facultades al sistema                          | |

---

### Facultad

| **Facultad**                                       |
|----------------------------------------------------|
| **Responsabilidades:**                             | **Colaboradores:** |
| - Mantener nombre y código identificador           | - Departamento |
| - Gestionar colección de departamentos             | - Universidad |
| - Agregar departamentos a la facultad              | |
| - Representar división académica de la universidad | |

---

### Departamento

| **Departamento**                             |
|----------------------------------------------|
| **Responsabilidades:**                       | **Colaboradores:** |
| - Mantener nombre y código identificador     | - Facultad |
| - Gestionar colección de profesores          | - Profesor |
| - Gestionar colección de empleados asignados | - Empleado |
| - Permitir múltiples empleados asignados     | |
| - Agrupar profesores de un área específica   | |

---

### Materia

| **Materia**                                       |
|---------------------------------------------------|
| **Responsabilidades:**                            | **Colaboradores:** |
| - Mantener nombre y código identificador          | - Grupo |
| - Mantener cantidad de créditos académicos        | - Matricula |
| - Representar una asignatura del plan de estudios | - Examen |
| - Poder ser impartida en múltiples grupos         | - ImparticionMateria |

---

### Grupo

| **Grupo**                                       |
|-------------------------------------------------|
| **Responsabilidades:**                          | **Colaboradores:** |
| - Mantener código identificador único           | - Materia |
| - Asociarse a una materia específica            | - Profesor |
| - Definir cupo máximo de alumnos                | - Matricula |
| - Mantener horario y aula asignada              | |
| - Gestionar lista de profesores que lo imparten | |
| - Permitir múltiples profesores por grupo       | |

---

### Matricula

| **Matricula**                                       |
|-----------------------------------------------------|
| **Responsabilidades:**                              | **Colaboradores:** |
| - Relacionar alumno con materia y grupo             | - Alumno |
| - Registrar fecha de matriculación                  | - Materia |
| - Indicar qué materia cursa un alumno en cada grupo | - Grupo |
| - Permitir que un alumno esté en múltiples grupos   | |

---

### Examen

| **Examen**                                          |
|-----------------------------------------------------|
| **Responsabilidades:**                              | **Colaboradores:** |
| - Relacionar alumno con materia evaluada            | - Alumno |
| - Registrar nota obtenida                           | - Materia |
| - Registrar fecha del examen                        | |
| - Identificar convocatoria (Primera, Segunda, etc.) | |
| - Permitir múltiples exámenes por alumno/materia    | |
| - Guardar historial completo de notas               | |

---

### ImparticionMateria

| **ImparticionMateria**                                            |
|-------------------------------------------------------------------|
| **Responsabilidades:**                                            | **Colaboradores:** |
| - Relacionar profesor con materia y grupo                         | - Profesor |
| - Registrar fecha de asignación                                   | - Materia |
| - Indicar qué profesor imparte qué materia en qué grupo           | - Grupo |
| - Permitir que un profesor imparta múltiples materias             | |
| - Permitir que una materia sea impartida por múltiples profesores | |

---

## Relaciones de Generalización

### Jerarquía de Herencia

```
                    Persona (abstracta)
                         |
        +----------------+----------------+
        |                |                |
     Alumno          Profesor         Empleado
```

**Descripción:**

1. **Persona → Alumno**
   - Alumno **ES UN** Persona
   - Hereda: Nombre, Apellido, Dni, Email, Telefono
   - Especializa agregando: NumeroMatricula, FechaIngreso, Matriculas, Examenes

2. **Persona → Profesor**
   - Profesor **ES UN** Persona
   - Hereda: Nombre, Apellido, Dni, Email, Telefono
   - Especializa agregando: NumeroEmpleado, Tipo, Departamento, MateriasImpartidas

3. **Persona → Empleado**
   - Empleado **ES UN** Persona
   - Hereda: Nombre, Apellido, Dni, Email, Telefono
   - Especializa agregando: NumeroEmpleado, Categoria, Superior, DepartamentosAsignados, Subordinados

**Justificación:** La generalización permite aplicar el principio DRY (Don't Repeat Yourself) al extraer los atributos comunes de todas las personas del sistema en una clase base abstracta. Esto facilita el mantenimiento y respeta el principio de Sustitución de Liskov (SOLID).

---

## Relaciones de Asociación, Agregación y Composición

### 1. Composición: Universidad ◆—→ Facultad

- **Tipo:** Composición (1 a N)
- **Cardinalidad:** Una universidad contiene 1 o más facultades
- **Descripción:** Una facultad no puede existir sin una universidad. Si se elimina la universidad, se eliminan sus facultades.
- **Implementación:** `Universidad.Facultades: List<Facultad>`

---

### 2. Composición: Facultad ◆—→ Departamento

- **Tipo:** Composición (1 a N)
- **Cardinalidad:** Una facultad contiene 1 o más departamentos
- **Descripción:** Un departamento pertenece a una única facultad. Si se elimina la facultad, se eliminan sus departamentos.
- **Implementación:** `Facultad.Departamentos: List<Departamento>`

---

### 3. Asociación: Departamento ←→ Profesor

- **Tipo:** Asociación bidireccional (1 a N)
- **Cardinalidad:** Un departamento tiene 0 o más profesores; Un profesor pertenece a 1 departamento
- **Descripción:** Un profesor solo puede pertenecer a un departamento, pero un departamento puede tener múltiples profesores.
- **Implementación:** 
  - `Departamento.Profesores: List<Profesor>`
  - `Profesor.Departamento: Departamento`

---

### 4. Asociación: Departamento ←→ Empleado

- **Tipo:** Asociación bidireccional (N a M)
- **Cardinalidad:** Un departamento tiene 0 o más empleados; Un empleado puede estar en 0 o más departamentos
- **Descripción:** Relación muchos a muchos. Un empleado puede estar asignado a múltiples departamentos o a ninguno.
- **Implementación:**
  - `Departamento.Empleados: List<Empleado>`
  - `Empleado.DepartamentosAsignados: List<Departamento>`

---

### 5. Asociación Recursiva: Empleado ←→ Empleado (Jerarquía)

- **Tipo:** Asociación recursiva (1 a N)
- **Cardinalidad:** Un empleado tiene 0 o 1 superior; Un empleado puede tener 0 o más subordinados
- **Descripción:** Representa la jerarquía organizacional. Un empleado puede tener un superior y múltiples subordinados.
- **Implementación:**
  - `Empleado.Superior: Empleado?`
  - `Empleado.Subordinados: List<Empleado>`

---

### 6. Asociación: Grupo —→ Materia

- **Tipo:** Asociación (N a 1)
- **Cardinalidad:** Un grupo imparte 1 materia; Una materia puede tener múltiples grupos
- **Descripción:** Cada grupo está asociado a una única materia, pero una materia puede impartirse en varios grupos.
- **Implementación:** `Grupo.Materia: Materia`

---

### 7. Asociación: Grupo ←→ Profesor

- **Tipo:** Asociación (N a M)
- **Cardinalidad:** Un grupo tiene 1 o más profesores; Un profesor puede impartir en múltiples grupos
- **Descripción:** Relación muchos a muchos. Una materia puede ser impartida por múltiples profesores y un profesor puede impartir múltiples materias/grupos.
- **Implementación:** `Grupo.Profesores: List<Profesor>`

---

### 8. Clase Asociativa: ImparticionMateria

- **Tipo:** Clase asociativa entre Profesor, Materia y Grupo
- **Descripción:** Registra la relación específica de qué profesor imparte qué materia en qué grupo, incluyendo la fecha de asignación.
- **Implementación:**
  - `ImparticionMateria.Profesor: Profesor`
  - `ImparticionMateria.Materia: Materia`
  - `ImparticionMateria.Grupo: Grupo`
  - `ImparticionMateria.FechaAsignacion: DateTime`
  - `Profesor.MateriasImpartidas: List<ImparticionMateria>`

---

### 9. Clase Asociativa: Matricula

- **Tipo:** Clase asociativa entre Alumno, Materia y Grupo
- **Descripción:** Registra la matrícula de un alumno en una materia específica dentro de un grupo. Permite saber qué materia cursa un alumno en cada grupo particular.
- **Implementación:**
  - `Matricula.Alumno: Alumno`
  - `Matricula.Materia: Materia`
  - `Matricula.Grupo: Grupo`
  - `Matricula.FechaMatricula: DateTime`
  - `Alumno.Matriculas: List<Matricula>`

---

### 10. Clase Asociativa: Examen

- **Tipo:** Clase asociativa entre Alumno y Materia
- **Descripción:** Registra un examen rendido por un alumno en una materia, incluyendo nota, fecha y convocatoria. Permite guardar múltiples notas por alumno en todas las convocatorias.
- **Implementación:**
  - `Examen.Alumno: Alumno`
  - `Examen.Materia: Materia`
  - `Examen.Nota: double`
  - `Examen.Fecha: DateTime`
  - `Examen.Convocatoria: string`
  - `Alumno.Examenes: List<Examen>`

---

## Diagrama de Clases (Texto)

```
┌─────────────────────┐
│    Universidad      │
├─────────────────────┤
│ - Nombre: string    │
│ - Direccion: string │
└──────────┬──────────┘
           │ ◆ Composición 1:N
           │
┌──────────▼──────────┐
│      Facultad       │
├─────────────────────┤
│ - Nombre: string    │
│ - Codigo: string    │
└──────────┬──────────┘
           │ ◆ Composición 1:N
           │
┌──────────▼──────────┐
│    Departamento     │
├─────────────────────┤
│ - Nombre: string    │
│ - Codigo: string    │
└──────────┬──────────┘
           │
    ┌──────┴──────┐
    │             │
    │ 1:N         │ N:M
    │             │
┌───▼────────┐ ┌──▼─────────┐
│  Profesor  │ │  Empleado  │
├────────────┤ ├────────────┤
│ - NumEmp   │ │ - NumEmp   │
│ - Tipo     │ │ - Categoria│
└────────────┘ │ - Superior │◄──┐
               │            │   │ Recursiva
               └────────────┘   │ 1:N
                     ▲───────────┘
                     
┌─────────────────────────────┐
│        Persona              │
│      (abstracta)            │
├─────────────────────────────┤
│ - Nombre: string            │
│ - Apellido: string          │
│ - Dni: string               │
│ - Email: string             │
│ - Telefono: string          │
└──────────┬──────────────────┘
           │ △ Herencia
     ┌─────┼─────┐
     │     │     │
┌────▼──┐ │  ┌──▼────────┐
│ Alumno│ │  │ Profesor  │
└───────┘ │  └───────────┘
    ┌─────▼─────┐
    │  Empleado │
    └───────────┘

┌──────────────┐      ┌──────────────┐
│   Materia    │◄─────│    Grupo     │
└──────────────┘  1:N └──────────────┘
                           │ N:M
                           │
                      ┌────▼────────┐
                      │  Profesor   │
                      └─────────────┘

Clases Asociativas:
┌─────────────────────┐
│  ImparticionMateria │ ──► Profesor, Materia, Grupo
├─────────────────────┤
│ - FechaAsignacion   │
└─────────────────────┘

┌─────────────────────┐
│     Matricula       │ ──► Alumno, Materia, Grupo
├─────────────────────┤
│ - FechaMatricula    │
└─────────────────────┘

┌─────────────────────┐
│       Examen        │ ──► Alumno, Materia
├─────────────────────┤
│ - Nota: double      │
│ - Fecha: DateTime   │
│ - Convocatoria      │
└─────────────────────┘
```

---

## Cardinalidades Resumen

| Relación                       | Tipo        | Cardinalidad | Navegabilidad  |
|--------------------------------|-------------|--------------|----------------|
| Universidad - Facultad         | Composición | 1:N          | Unidireccional |
| Facultad - Departamento        | Composición | 1:N          | Unidireccional |
| Departamento - Profesor        | Asociación  | 1:N          | Bidireccional  |
| Departamento - Empleado        | Asociación  | N:M          | Bidireccional  |
| Empleado - Empleado (Superior) | Asociación  | 0..1:N       | Bidireccional  |
| Grupo - Materia                | Asociación  | N:1          | Unidireccional |
| Grupo - Profesor               | Asociación  | N:M          | Unidireccional |
| Alumno - Matricula             | Asociación  | 1:N          | Unidireccional |
| Alumno - Examen                | Asociación  | 1:N          | Unidireccional |
| Profesor - ImparticionMateria  | Asociación  | 1:N          | Unidireccional |

---

## Restricciones del Dominio

1. **Un alumno puede estar matriculado en múltiples grupos** (para distintas materias)
2. **Un profesor solo puede pertenecer a un departamento**
3. **Un profesor puede impartir múltiples materias en diferentes grupos**
4. **Una materia puede ser impartida por múltiples profesores**
5. **Puede haber profesores que no impartan ninguna materia**
6. **Un empleado puede estar asignado a múltiples departamentos**
7. **Puede haber empleados sin departamento asignado**
8. **Un empleado puede tener un superior y múltiples subordinados**
9. **Se guardan todas las notas de un alumno en todas las convocatorias**
10. **Cada grupo tiene un cupo máximo de alumnos**

---

## Conclusión

El diseño del sistema universitario cumple con todos los requisitos especificados y aplica las mejores prácticas de programación orientada a objetos. La arquitectura es escalable, mantenible y respeta los principios SOLID, DRY, KISS y YAGNI.

La generalización de `Persona` reduce duplicación de código, las clases asociativas (`Matricula`, `Examen`, `ImparticionMateria`) modelan correctamente las relaciones complejas del dominio, y las cardinalidades permiten representar todos los casos de uso requeridos.

