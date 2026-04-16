using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Windows.Forms;

namespace LectorNFC
{
    public partial class Form1 : Form
    {
        // CADENA DE CONEXIÓN (Ajusta 'SistemaNFC' al nombre de tu BD)
        private const string CONN_STR = @"Data Source=.;Initial Catalog=SistemaNFC;Integrated Security=True;";
        private SerialPort _puerto;

        public Form1()
        {
            InitializeComponent();
            CargarPuertosSeriales();
        }

        private void CargarPuertosSeriales()
        {
            cboPuerto.Items.Clear();
            cboPuerto.Items.AddRange(SerialPort.GetPortNames());
            if (cboPuerto.Items.Count > 0) cboPuerto.SelectedIndex = 0;
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_puerto != null && _puerto.IsOpen)
                {
                    _puerto.Close();
                    btnConectar.Text = "Conectar";
                    btnConectar.BackColor = Color.LightGray;
                    return;
                }

                if (string.IsNullOrEmpty(cboPuerto.Text))
                {
                    MessageBox.Show("Por favor selecciona un puerto COM.");
                    return;
                }

                _puerto = new SerialPort(cboPuerto.Text, 115200);
                _puerto.DataReceived += Puerto_DataReceived;

                _puerto.Open();
                btnConectar.Text = "Desconectar";
                btnConectar.BackColor = Color.LightCoral;
            }
            catch (Exception ex) { MessageBox.Show("Error de puerto: " + ex.Message); }
        }

        private void Puerto_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = _puerto.ReadLine().Trim().ToUpper();
                if (data.Contains("HEXADECIMAL:"))
                {
                    string[] partes = data.Split(':');

                    if (partes.Length > 1)
                    {
                        // FIX: acceder a partes[1] (string), no a partes (string[])
                        string hex = partes[1].Trim().Replace(" ", "");

                        this.Invoke((MethodInvoker)(() => ProcesarLectura(hex)));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        private void ProcesarLectura(string hex)
        {
            txtHex.Text = hex;
            try
            {
                // Validación para evitar error de Substring si la cadena es impar
                if (hex.Length % 2 != 0) return;

                // Conversión técnica
                byte[] bytes = Enumerable.Range(0, hex.Length / 2)
                                         .Select(x => Convert.ToByte(hex.Substring(x * 2, 2), 16))
                                         .ToArray();

                txtDec.Text = string.Join(".", bytes);
                txtBin.Text = string.Join(" ", bytes.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));
                txtEntero.Text = Convert.ToUInt64(hex, 16).ToString();
            }
            catch { return; }

            using (SqlConnection con = new SqlConnection(CONN_STR))
            {
                string query = "SELECT * FROM Usuarios WHERE UID_HEX = @u";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", hex);
                try
                {
                    con.Open();
                    SqlDataReader r = cmd.ExecuteReader();
                    if (r.Read())
                    {
                        txtNombre.Text = r["Nombre"].ToString();
                        txtTelefono.Text = r["Telefono"].ToString();
                        txtCorreo.Text = r["Correo"].ToString();
                        txtCargo.Text = r["Cargo"].ToString();
                        cboGenero.Text = r["Genero"].ToString();
                        bool activo = Convert.ToBoolean(r["AccesoActivo"]);
                        chkActivo.Checked = activo;

                        if (r["Foto"] != DBNull.Value)
                            picUsuario.Image = BytesAImagen((byte[])r["Foto"]);
                        else
                            picUsuario.Image = null;

                        panelAcceso.BackColor = activo ? Color.DarkGreen : Color.DarkRed;
                        lblAcceso.Text = activo ? "ACCESO PERMITIDO" : "ACCESO DENEGADO";
                    }
                    else
                    {
                        LimpiarCampos();
                        lblAcceso.Text = "USUARIO NO REGISTRADO";
                        panelAcceso.BackColor = Color.Orange;

                        // Hardcode opcional para pruebas rápidas
                        if (hex == "3D3CFD06") txtNombre.Text = "Axel Rodriguez";
                        if (hex == "9D972407") txtNombre.Text = "Luis Arturo";
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error SQL: " + ex.Message); }
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtHex.Text))
            {
                MessageBox.Show("Primero escanea una tarjeta.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(CONN_STR))
                {
                    // Esta consulta busca si el UID ya existe. 
                    // Si existe, actualiza (UPDATE). Si no, inserta (INSERT).
                    string sql = @"
                IF EXISTS (SELECT 1 FROM Usuarios WHERE UID_HEX = @u)
                BEGIN
                    UPDATE Usuarios SET 
                        Nombre=@n, Telefono=@t, Correo=@c, Cargo=@car, 
                        Genero=@g, AccesoActivo=@a, Foto=@f 
                    WHERE UID_HEX = @u
                END
                ELSE
                BEGIN
                    INSERT INTO Usuarios (UID_HEX, UID_DEC, UID_BIN, UID_ENTERO, Nombre, Telefono, Correo, Cargo, Genero, AccesoActivo, Foto) 
                    VALUES (@u, @d, @b, @e, @n, @t, @c, @car, @g, @a, @f)
                END";

                    SqlCommand cmd = new SqlCommand(sql, con);

                    // Parámetros comunes
                    cmd.Parameters.AddWithValue("@u", txtHex.Text);
                    cmd.Parameters.AddWithValue("@n", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@t", txtTelefono.Text);
                    cmd.Parameters.AddWithValue("@c", txtCorreo.Text);
                    cmd.Parameters.AddWithValue("@car", txtCargo.Text);
                    cmd.Parameters.AddWithValue("@g", cboGenero.Text);
                    cmd.Parameters.AddWithValue("@a", chkActivo.Checked);

                    // Parámetros técnicos (solo se usan si es INSERT, pero SQL los ignora si es UPDATE)
                    cmd.Parameters.AddWithValue("@d", txtDec.Text);
                    cmd.Parameters.AddWithValue("@b", txtBin.Text);
                    cmd.Parameters.AddWithValue("@e", txtEntero.Text);

                    // Manejo de la foto
                    byte[] foto = ImagenABytes(picUsuario.Image);
                    if (foto != null)
                        cmd.Parameters.AddWithValue("@f", foto);
                    else
                        cmd.Parameters.AddWithValue("@f", System.Data.SqlTypes.SqlBinary.Null);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("¡Datos guardados/actualizados correctamente!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar: " + ex.Message);
            }
        }

        private void btnCargarFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog o = new OpenFileDialog())
            {
                // El error estaba en los puntos y comas y los asteriscos
                o.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";
                o.Title = "Seleccionar foto del usuario";

                if (o.ShowDialog() == DialogResult.OK)
                {
                    picUsuario.Image = Image.FromFile(o.FileName);
                }
            }
        }

        private byte[] ImagenABytes(Image img)
        {
            if (img == null) return null;
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        private Image BytesAImagen(byte[] b)
        {
            if (b == null) return null;
            return Image.FromStream(new MemoryStream(b));
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear(); txtTelefono.Clear(); txtCorreo.Clear();
            txtCargo.Clear(); picUsuario.Image = null; chkActivo.Checked = false;
        }
    }
}