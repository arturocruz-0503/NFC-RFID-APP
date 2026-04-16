Práctica: NFC/RFID COM + APP

Luis Arturo Cruz Coria
Axel Johab Rodríguez Ortiz

Video demostrativo
https://youtu.be/bbRElOuyr0A

Github
https://github.com/arturocruz-0503/NFC-RFID-APP 

Objetivo del proyecto

Establecer una comunicación serial entre un módulo PN532 y una aplicación de escritorio desarrollada en algún lenguaje de programación, utilizando un ESP32 como intermediario para leer el UID de tarjetas NFC y procesar la información en una base de datos local.

Descripción del proyecto

El sistema detecta una tarjeta NFC mediante el protocolo I2C. El ESP32 formatea el UID en formato hexadecimal y lo envía por el puerto COM. La aplicación en C# recibe la cadena, la descompone en formatos binario y decimal, y realiza una consulta a una base de datos SQL Server (SistemaNFC) para mostrar la información del usuario (nombre, teléfono, cargo y fotografía).

Componentes utilizados

•	Placa ESP32.
•	Placa NP532.
•	Jumpers.
•	Equipo con Arduino IDE.

Diagrama de conexión ESP32 – Módulo PN532 (I2C)

Pin PN532	Pin ESP32	Descripción
VCC	3.3V	Alimentación
GND	GND	Tierra
SDA	GPIO 21	Datos I2C
SCL	GPIO 22	Reloj I2C


Nota: Antes de conectar por I2C, asegurarse de que los jumpers/switches del módulo PN532 estén configurados para I2C. El diagrama de conexión física se muestra a continuación. Además, asegurarse de conectarlo siempre a 3.3V y no 5V

Esta es la lógica de funcionamiento ajustada estrictamente al código que proporcionaste (Arduino en modo I2C y aplicación C# Windows Forms con base de datos SQL Server):

Lógica de funcionamiento del programa
1. Configuración inicial (Firmware ESP32)
Al energizar la ESP32, se inicia la comunicación serial a 115200 baudios. Esta velocidad es crítica para la sincronización con el evento DataReceived de la aplicación C#.

Protocolo I2C: Se inicializa el módulo PN532 mediante nfc.begin(). A diferencia del modo SPI, aquí se utiliza el bus I2C (pines SDA/SCL por defecto del ESP32) junto con los pines de control IRQ (19) y RESET (18) definidos en el constructor.

Validación de Hardware: El sistema utiliza nfc.getFirmwareVersion() para asegurar que el módulo responda. Si no se detecta, el programa entra en un bucle infinito de seguridad. Si tiene éxito, se habilita el modo de lectura con nfc.SAMConfig().

2. Funcionamiento del lector
El código de Arduino ejecuta un bucle continuo (loop) sondeando el campo electromagnético. Cuando una tarjeta ISO14443A es detectada:

El sensor obtiene el UID y su longitud.

Transmisión de Trama: Arduino envía por el puerto serial el prefijo HEXADECIMAL: seguido de los bytes de la tarjeta. Este prefijo es el "token" que permite a la aplicación C# filtrar el ruido de otros mensajes.

Nota: A diferencia de versiones anteriores, el ESP32 solo envía el dato en Hexadecimal; el procesamiento complejo (Binario/Decimal) se delega a la potencia de cómputo de la PC.

3. Salida en Base 16 (Hexadecimal) - Arduino
Es el formato nativo del envío. El código utiliza un bucle for y una validación condicional (uid[i] < 0x10 ? " 0" : " ") para asegurar que cada byte tenga siempre dos dígitos.

Ejemplo enviado por Serial: HEXADECIMAL: 3D 3C FD 06

4. Procesamiento en Base 10 (Decimal) - C#
Una vez que C# recibe la cadena, utiliza el método ProcesarLectura. Convierte la cadena hexadecimal completa a un número largo (long) y luego a texto decimal para su visualización.

Conversión: long.Parse(hex, System.Globalization.NumberStyles.HexNumber).

5. Procesamiento en Base 2 (Binario) - C#
La aplicación de escritorio calcula la representación binaria a partir del valor decimal obtenido. Se utiliza Convert.ToString(decimalValue, 2) y se aplica un PadLeft para asegurar que se muestren todos los bits correspondientes al tamaño de la tarjeta (8 bits por byte).

6. Verificación de acceso y Conexión SQL
A diferencia de una lista estática en Arduino, la verificación se realiza en el servidor SQL:

La aplicación C# limpia el UID recibido y lanza una consulta SELECT * FROM Usuarios WHERE UID_HEX = @UID.

Respuesta Dinámica: Si el UID existe en la base de datos SistemaNFC, la aplicación recupera el Nombre, Cargo y Fotografía del usuario.

Feedback Visual: El panelAcceso cambia de color en la interfaz de Windows Forms para indicar si el usuario está activo o no.

7. Interfaz de Escritorio (Windows Forms)
La aplicación actúa como un centro de gestión de identidad:

Gestión de Puertos: Permite seleccionar dinámicamente el puerto COM mediante un ComboBox.

Manejo de Imágenes: Convierte arreglos de bytes (byte[]) almacenados en SQL en objetos Image para el PictureBox.

Multihilo: Utiliza this.Invoke para permitir que el hilo del puerto serial actualice la interfaz gráfica sin bloquear el programa.

8. Para ejecutar
Hardware: Configurar los DIP switches del PN532 en modo I2C. Conectar SDA al pin 21 y SCL al pin 22 del ESP32 (más IRQ al 19 y RST al 18).

Base de Datos: Asegurarse de que SQL Server esté corriendo y que la tabla Usuarios contenga la columna UID_HEX con los códigos de las tarjetas.

Carga de Código: Subir el sketch de Arduino e iniciar la aplicación en Visual Studio. Seleccionar el puerto COM y dar clic en Conectar.

9. Comprobar posibles errores
Error de Base de Datos: Verificar la cadena CONN_STR en Form1.cs para asegurar que apunte a tu instancia local de SQL.

No se detecta placa: Revisar que el módulo PN532 esté alimentado a 3.3V (no 5V) para no dañar los pines de datos del ESP32.

C# no lee datos: Asegurarse de que el Monitor Serial de Arduino esté cerrado, ya que solo una aplicación a la vez puede controlar el puerto COM.
