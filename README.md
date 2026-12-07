# Trabajo IPO — Gestión de complejo turístico rural «Valle Verde» (Curso 2026/2027)

Prototipo de aplicación interactiva de escritorio desarrollado con **C#**, **WPF** y **.NET Framework 4.7.2** para la asignatura **Interacción Persona-Ordenador I** (Grado en Ingeniería Informática — Escuela Superior de Informática, Universidad de Castilla-La Mancha).

**Autores:**
- **Javier Herreros Pinilla** (50 %)
- **Miguel Gómez-Carreño Rodríguez-Escalona** (50 %)

---

## Requisitos, compilación y ejecución

- **Sistema operativo:** Windows 10 / 11 con **.NET Framework 4.7.2** o superior.
- **IDE recomendado:** Visual Studio 2019 / 2022 con la carga de trabajo *Desarrollo de escritorio .NET*.
- **Solución principal:** [`Mezcla/Eventos.sln`](Mezcla/Eventos.sln) (proyecto `Eventos`).
- **Guía rápida de entrega:** [`Mezcla/leeme.txt`](Mezcla/leeme.txt).

### Cómo ejecutar

1. Abrir [`Mezcla/Eventos.sln`](Mezcla/Eventos.sln) en Visual Studio (o compilar por línea de comandos con MSBuild en `Debug` o `Release`):
   ```powershell
   MSBuild.exe "Mezcla\Eventos.sln" /p:Configuration=Debug /m
   ```
2. Pulsar `F5` / `Ctrl+F5` o ejecutar directamente `Mezcla/bin/Debug/Eventos.exe` (o `Mezcla/bin/Release/Eventos.exe`).
3. Iniciar sesión con las credenciales por defecto:
   - **Usuario:** `admin`
   - **Contraseña:** `ipo1`

> **Nota sobre credenciales y persistencia:** Desde el módulo **Configuración → Mi perfil / Seguridad** se pueden modificar el nombre visible, el nombre de usuario, la fotografía de perfil y la contraseña. Al pulsar **Guardar cambios**, tanto los datos de la cuenta como las preferencias visuales e idioma se guardan localmente en `%LocalAppData%\ValleVerde\configuracion.xml` y se cargan automáticamente en el siguiente arranque (`App.xaml.cs`). Los datos operativos de reservas, alojamientos, guías y actividades parten de un conjunto de demostración en memoria.

---

## Funcionalidades implementadas (`Mezcla/`)

### 1. Inicio de sesión ([`MainWindow.xaml`](Mezcla/MainWindow.xaml))
- Validación visual en tiempo real sobre usuario y contraseña con feedback mediante iconos, mensajes localizados y botón para **mostrar/ocultar contraseña**.
- Diálogo informativo de recuperación de contraseña.
- Marcado uniforme de campos obligatorios (`Usuario *`, `Contraseña *`) con asterisco rojo temático y leyenda explicativa.

### 2. Panel principal y navegación ([`ventana_principal.xaml`](Mezcla/ventana_principal.xaml))
- **Barra superior** con el título de la aplicación, acceso rápido para **plegar o desplegar el menú lateral izquierdo** (botón `☰` / atajo `Ctrl+M`) y ficha del usuario activo (nombre visible y foto de perfil en tiempo real).
- **Menú lateral izquierdo** organizado en *Menú principal* (`Inicio`, `Reservas`, `Alojamientos`, `Disponibilidad`, `Guías y monitores`, `Actividades`) y *Preferencias* (`Configuración`, `Ayuda`, `Cerrar sesión` con diálogo de confirmación).
- **Barra de estado inferior** con indicador visual y título localizado del módulo activo.
- **Página de Inicio** con tarjeta de bienvenida, resumen general y accesos rápidos a los módulos operativos.

### 3. Gestión de reservas ([`control_reservas.xaml`](Mezcla/control_reservas.xaml) · [`ventana_formulario_reserva.xaml`](Mezcla/ventana_formulario_reserva.xaml))
- Tabla de reservas (5 registros iniciales de ejemplo) con panel de detalle y filtros combinables por fechas (`Desde` / `Hasta`), alojamiento, texto libre (cliente/alojamiento) y botón **Limpiar filtros**.
- Alta, edición y cancelación con protección frente a la edición de reservas ya canceladas o finalizadas.
- Validaciones integradas en formulario: nombre y teléfono obligatorios, correo electrónico opcional con validación de formato, fechas coherentes (`Salida > Entrada`), capacidad máxima según alojamiento, estancia mínima en bungalows y detección de solapamientos con reservas activas.
- Horarios previstos de entrada/salida, solicitudes especiales (`Cerca de los aseos`, `Zona tranquila`, `Zona de sombra`, `Necesidades de accesibilidad`, `Cuna infantil`) y observaciones opcionales.

### 4. Gestión de alojamientos — Parcelas y Bungalows ([`control_alojamiento.xaml`](Mezcla/control_alojamiento.xaml) · [`ventana_formulario_parcela.xaml`](Mezcla/ventana_formulario_parcela.xaml) · [`ventana_formulario_bungalow.xaml`](Mezcla/ventana_formulario_bungalow.xaml))
- Vista conmutada **Master/Detail** entre **Parcelas** (5 de ejemplo) y **Bungalows** (2 de ejemplo).
- **Parcelas:** filtro por categoría (*Pequeñas*, *Medianas*, *Deluxe*, *Autocaravana*), código único, superficie (`m²`), zona, tarifas por temporada (*baja*, *media*, *alta*), distancias a pie opcionales (aseos, piscina, bar, entrada) y conexiones/características (agua, luz, desagüe, setos, sombra).
- **Bungalows:** código único, nombre, superficie, capacidad máxima, tarifa por noche, estancia mínima opcional, descripción, equipamiento (menaje, microondas, ropa de cama, toallas, Wi-Fi, terraza, aire acondicionado) y **galería fotográfica** interactiva con flechas, miniaturas y vista ampliada.

### 5. Calendario de disponibilidad ([`control_disponibilidad.xaml`](Mezcla/control_disponibilidad.xaml))
- Rejilla semanal por bloques de 7 días con navegación (`❮ Anterior`, `Hoy`, `Siguiente ❯`), selector de fecha de inicio y filtros por tipo de alojamiento y categoría de parcela.
- Codificación accesible redundante (**color adaptado al tema + punto indicador + texto**) para los 5 estados: `Libre`, `Reservado`, `Ocupado`, `Limpieza` y `Reparación`.
- Barra de detalle al seleccionar cualquier casilla.
- **Flujo rápido a Reservas:** hacer clic sobre cualquier casilla en estado **Libre** redirige al módulo de **Reservas** y abre el alta precargando automáticamente el alojamiento y la fecha de entrada (calculando también la fecha de salida sugerida).

### 6. Gestión de guías y monitores ([`control_guias.xaml`](Mezcla/control_guias.xaml) · [`ventana_formulario_empleado.xaml`](Mezcla/ventana_formulario_empleado.xaml))
- Directorio **Master/Detail** (4 empleados iniciales de ejemplo) con filtros por función (*Guía*, *Monitor*), idioma hablado y disponibilidad (*Disponible*, *Disponibilidad parcial*, *No disponible*).
- Alta, edición y baja con fotografía personalizable desde disco, datos de contacto, idiomas predefinidos y adicionales, formación/titulación y restricciones horarias opcionales.

### 7. Actividades de verano ([`control_actividades.xaml`](Mezcla/control_actividades.xaml) · [`ventana_formulario_actividad.xaml`](Mezcla/ventana_formulario_actividad.xaml))
- Listado **Master/Detail** (5 actividades iniciales de ejemplo) filtrable por área del camping, destinatarios (*Niños*, *Adultos*, *Ambos*), monitor asignado y día de la semana.
- Formulario con validación de horario en formato `HH:mm`, coherencia de cupo mínimo/máximo, selección obligatoria de al menos un monitor y un día, destinatarios, materiales opcionales y exigencia de al menos una tarifa (precio por hora o precio por mes).

### 8. Configuración, perfil y personalización en tiempo real ([`control_configuracion.xaml`](Mezcla/control_configuracion.xaml))
- **Temas visuales (5 modos):** `Original`, `Oscuro`, `Alto contraste`, `Deuteranopía` y `Tritanopía` ([`GestorTemas.cs`](Mezcla/GestorTemas.cs)), incluyendo colores accesibles para estados de disponibilidad, guías y asteriscos obligatorios.
- **Idiomas (4 idiomas en vivo):** `Español`, `English`, `Italiano` y `Português` ([`GestorIdiomas.cs`](Mezcla/GestorIdiomas.cs)).
- **Tamaño del texto (3 escalas en vivo):** `Pequeño` (`0.85x`), `Mediano` (`1.00x`) y `Grande` (`1.20x`) ([`GestorTamanoTexto.cs`](Mezcla/GestorTamanoTexto.cs)).
- **Tipografía (5 fuentes en vivo):** `Segoe UI`, `Arial`, `Verdana`, `Tahoma` y `Times New Roman` ([`GestorFuente.cs`](Mezcla/GestorFuente.cs)).
- **Mi perfil y Seguridad:** diálogos dedicados para editar nombre visible y usuario ([`ventana_editar_perfil.xaml`](Mezcla/ventana_editar_perfil.xaml)), cambiar contraseña ([`ventana_cambiar_contrasena.xaml`](Mezcla/ventana_cambiar_contrasena.xaml)) y subir o quitar foto de perfil ([`GestorSesion.cs`](Mezcla/GestorSesion.cs)).
- **Guardar cambios y Restaurar valores:** **Guardar cambios** persiste toda la configuración y la cuenta en `%LocalAppData%\ValleVerde\configuracion.xml` ([`GestorConfiguracion.cs`](Mezcla/GestorConfiguracion.cs)); **Restaurar valores** restablece apariencia (tamaño, fuente, tema) e idioma a sus valores iniciales conservando intactos el perfil, la foto y la contraseña.

### 9. Ayuda integrada, tooltips y marcado de campos obligatorios ([`control_ayuda.xaml`](Mezcla/control_ayuda.xaml) · [`FormatoObligatorio.cs`](Mezcla/FormatoObligatorio.cs))
- **Centro de ayuda (`F1`):** buscador interactivo, 8 temas guiados con consejos destacados e información del sistema y autoría.
- **Tooltips completos:** ayuda contextual localizada en todos los botones, campos, filtros, pestañas y selectores de las 17 vistas XAML.
- **Asterisco rojo (`*`) en campos obligatorios:** resaltado automático mediante [`FormatoObligatorio.cs`](Mezcla/FormatoObligatorio.cs) y el pincel temático `ThemeRequiredMark` en todas las etiquetas obligatorias y leyendas de los 8 formularios/diálogos, con explicación explícita integrada en la pestaña de **Ayuda** (*Primeros pasos*, *Preguntas frecuentes* y tarjeta permanente inferior).

---

## Atajos de teclado

| Atajo | Acción |
|---|---|
| `F1` | Abrir la pestaña de **Ayuda** desde cualquier módulo de la ventana principal |
| `Ctrl + M` | Ocultar o mostrar el **menú lateral izquierdo** |
| `Tab` / `Mayús + Tab` | Desplazar el foco de teclado entre controles y filtros |
| `Enter` | Confirmar el botón principal en el inicio de sesión y en los formularios |
| `Esc` | Cerrar ventanas modales, formularios y vista ampliada de fotos |

---

## Estructura del repositorio

```text
Trabajo_IPO/
├── README.md                                  # Documentación general del proyecto
├── EnunciadoPractica2627.pdf                  # Enunciado oficial de prácticas (IPO I 2026/2027)
├── Hito1_IPO_Gestion_Complejo_final_Entrega.pdf # Memoria y bocetos del Hito 1
├── Teoría/                                    # Material teórico de referencia de la asignatura
└── Mezcla/                                    # Proyecto WPF unificado («Valle Verde»)
    ├── Eventos.sln / Eventos.csproj           # Solución y proyecto Visual Studio (.NET 4.7.2)
    ├── leeme.txt                              # Instrucciones y credenciales de entrega
    ├── App.xaml / App.xaml.cs                 # Diccionarios dinámicos, estilos globales y arranque
    ├── MainWindow.xaml / .cs                  # Pantalla de inicio de sesión
    ├── ventana_principal.xaml / .cs           # Marco principal, barra superior, menú lateral plegable y estado
    ├── control_reservas.xaml / .cs            # Módulo de reservas
    ├── control_alojamiento.xaml / .cs         # Módulo de parcelas y bungalows (incl. galería ampliada)
    ├── control_disponibilidad.xaml / .cs      # Calendario semanal interactivo de disponibilidad
    ├── control_guias.xaml / .cs               # Módulo de guías y monitores
    ├── control_actividades.xaml / .cs         # Módulo de actividades de verano
    ├── control_configuracion.xaml / .cs       # Módulo de configuración, apariencia, idioma y cuenta
    ├── control_ayuda.xaml / .cs               # Centro de ayuda buscable e información de autoría
    ├── ventana_formulario_reserva.xaml / .cs  # Modal de alta/edición de reservas
    ├── ventana_formulario_parcela.xaml / .cs  # Modal de alta/edición de parcelas
    ├── ventana_formulario_bungalow.xaml / .cs # Modal de alta/edición de bungalows
    ├── ventana_formulario_empleado.xaml / .cs # Modal de alta/edición de guías y monitores
    ├── ventana_formulario_actividad.xaml / .cs# Modal de alta/edición de actividades
    ├── ventana_editar_perfil.xaml / .cs       # Modal de edición de nombre visible y usuario
    ├── ventana_cambiar_contrasena.xaml / .cs  # Modal de cambio de contraseña
    ├── Actividad.cs, Bungalow.cs, Empleado.cs, Parcela.cs, Reserva.cs
    ├── FormatoObligatorio.cs                  # Propiedad adjunta para resaltar '*' con ThemeRequiredMark
    ├── GestorTemas.cs                         # Motor de 5 temas en tiempo real
    ├── GestorIdiomas.cs                       # Motor de traducción en vivo (ES/EN/IT/PT)
    ├── GestorTamanoTexto.cs                   # Escalado dinámico de tipografía (0.85x / 1.0x / 1.2x)
    ├── GestorFuente.cs                        # Selector dinámico de familia tipográfica (5 fuentes)
    ├── GestorSesion.cs                        # Gestión en vivo de perfil, foto, contraseña y último acceso
    ├── GestorConfiguracion.cs                 # Persistencia XML en %LocalAppData%\ValleVerde\configuracion.xml
    └── imagenes/                              # Recursos gráficos y fotografías de alojamientos
```
