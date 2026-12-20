[English](README.md) · [Português (Brasil)](README.pt-BR.md) · [Español](README.es.md)

# VeeDuplex

[Apoyar en GitHub Sponsors](https://github.com/sponsors/thiagoazevedo86) · Las aportaciones únicas o mensuales son opcionales. Todas las funciones siguen siendo gratuitas.

Tras configurar el perfil 3, vuelve a usar **Añadir perfil**.

[Sitio y demo](https://veeduplex.veelix.com.br/?lang=es) · [Privacy](PRIVACY.md) · [Code signing policy](SECURITY.md)

[MIT](LICENSE)

Si una apertura sigue pendiente después de dos minutos, selecciona **Recuperar** en ese perfil. Revisa el aviso antes de archivar. La recuperación conserva tus datos y no repite la apertura.

**0.2.7** · Abre hasta cuatro ventanas de ChatGPT en Windows con una sola instalación. La ventana original permanece abierta y las otras tres usan perfiles locales separados.

Si Windows tarda en identificar las ventanas, el panel visible repite la consulta automáticamente. Pulsa **Actualizar lista** para comprobarlas antes. La consulta no abre perfiles.

**Beta** · Windows 11 x64 · ChatGPT de Microsoft Store · Proyecto independiente, sin afiliación ni respaldo de OpenAI.

> [!IMPORTANT]
> **Beta 0.2.7 sin firma digital**
>
> Microsoft está verificando la cuenta de desarrollador de Veelix. VeeDuplex aún no está en Microsoft Store. La solicitud a SignPath Foundation está en revisión. Si Windows muestra una alerta, detente y mantén activas las protecciones.

**[Descargar y verificar](https://veeduplex.veelix.com.br/?lang=es#download)** · [GitHub Releases](https://github.com/thiagoazevedo86/veeduplex/releases)

**Acerca de → Buscar actualizaciones → Instalar actualización** descarga y verifica el instalador nuevo y pide a Windows que lo abra. Confirma la instalación y vuelve a abrir VeeDuplex desde Inicio. La edición portátil ofrece el ZIP. Si usas la 0.2.4 o anterior, cierra solo el panel antiguo desde la bandeja y ejecuta el instalador manualmente. Mantén ChatGPT abierto.

<details>
<summary>Cómo verificar el instalador</summary>

Selecciona el EXE o ZIP en el verificador. El archivo permanece en tu dispositivo. Un SHA-256 idéntico confirma que el contenido coincide con la versión publicada. No identifica al editor ni garantiza la ausencia de malware.

![Ejemplo de verificación del instalador original](https://raw.githubusercontent.com/thiagoazevedo86/veeduplex/main/docs/checksum-es.png)

</details>

![Ejemplo del panel de perfiles](docs/painel-es.png)

## Elige el idioma

Selecciona **Português**, **English** o **Español** en la parte superior del panel. Al iniciar por primera vez, se usa el idioma de Windows o el inglés si ese idioma no está disponible. Tu elección se guarda en este equipo. Se conservan los nombres de los perfiles y el idioma de ChatGPT.

## Primeros pasos

1. Abre ChatGPT desde el menú Inicio y deja abierta la ventana original.
2. Ejecuta **VeeDuplex-Setup.exe** y abre **VeeDuplex Desktop** desde Inicio, o extrae **VeeDuplex-Portable.zip** y abre **VeeDuplex.exe**. Ambas opciones funcionan sin permisos de administrador.
3. Selecciona **+ Añadir perfil**. Lee el aviso sobre almacenamiento local. Confirma solo si estás de acuerdo y tu organización lo permite.
4. Inicia sesión con otra cuenta **solo en la ventana nueva de la aplicación oficial de ChatGPT**. Comprueba la cuenta y el plan en ambas ventanas.
5. Si quieres una tercera o cuarta ventana, selecciona **+ Añadir perfil** de nuevo. El botón desaparece cuando todos los espacios están ocupados.

## Personaliza tus perfiles

Pulsa el lápiz junto al nombre del perfil, escribe un nombre corto y elige un color. Marca **Crear acceso directo en el menú Inicio** y pulsa **Guardar**. Busca VeeDuplex en Inicio y elige el acceso numerado. Mantén abierta la ventana original de ChatGPT.

![Ejemplo del editor de perfiles](docs/personalizar-es.png)

Los nombres y colores aparecen en el gestor y en los accesos directos. La ventana de ChatGPT conserva su aspecto. VeeDuplex no verifica tu identidad. Una ventana abierta puede estar esperando que inicies sesión.

## Volver a una ventana

Haz clic en el icono morado con la V junto al reloj para abrir el panel, o haz clic derecho para elegir un perfil. Si no lo ves, abre la flecha de iconos ocultos. También puedes abrir VeeDuplex.exe de nuevo.

| Estado | Acción |
|---|---|
| En segundo plano | **Restaurar** recupera la ventana existente. |
| Perfil guardado | **Abrir** vuelve a iniciar el perfil. Si la sesión caducó, ChatGPT puede pedirte que inicies sesión. |
| Abierta | **Mostrar** trae la ventana al frente. Si Windows mantiene la anterior, usa Alt + Tab. |
| Estado desactualizado | Pulsa **Actualizar lista** y espera la verificación. |

La X oculta el panel. Para cerrar el gestor, haz clic derecho en el icono y elige **Salir de VeeDuplex**. Las ventanas de ChatGPT seguirán abiertas. Para quitar un acceso directo, elimina solo el acceso en el menú Inicio. Quitar el gestor conserva los datos de los perfiles.

## Antes de usarlo

- Versión probada de OpenAI.Codex **26.1209.5187.0**. Las versiones anteriores se bloquean. Las versiones más recientes de la Store deben superar las comprobaciones y requieren confirmación para iniciar perfiles adicionales. Puedes recordar la decisión para este paquete y versiones posteriores que pasen las comprobaciones. Revoca en Acerca de. Si tienes dudas, cancela. Comprueba tu cuenta antes de trabajar. Esta beta no tiene firma digital. Mantén las protecciones de Windows y usa una cuenta sin elevar privilegios.
- La aplicación en C# usa las bibliotecas Appx y Windows PowerShell de Windows sin ejecutar scripts. Sal desde la bandeja antes de cambiar de copia. Para desinstalar usa Configuración → Aplicaciones instaladas o elimina la carpeta extraída de la versión portátil. Los perfiles permanecen en el equipo.
- Las credenciales pueden guardarse en archivos bajo %LOCALAPPDATA%\VeeDuplex\profiles. No compartas esa carpeta. Los perfiles usan el mismo usuario de Windows. Usa carpetas de proyecto separadas para tareas simultáneas.
- Si aparece una cuenta inesperada o no está claro a qué ventana volverá el navegador, detente. No cierres la sesión original ni borres archivos de bloqueo.
- Probamos tareas simultáneas con dos cuentas y la apertura y restauración de la cuarta ventana sin iniciar sesión. Falta comprobar tres cuentas conectadas, tres tareas simultáneas, el aislamiento completo de escrituras, el reinicio de Windows y dos espacios de trabajo en una sola cuenta.

## Compilar el código fuente

Cierra solo VeeDuplex y ejecuta estos comandos en PowerShell desde la raíz del proyecto. La compilación usa el compilador de .NET Framework de Windows y WPF.

~~~powershell
powershell.exe -NoProfile -File .\scripts\Build.ps1
powershell.exe -NoProfile -File .\scripts\Test-Native.ps1
~~~

[Distribución y diagnóstico en portugués](docs/distribution.md)
